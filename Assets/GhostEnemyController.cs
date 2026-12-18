using UnityEngine;

public class GhostEnemyController : MonoBehaviour
{
    [Header("Appear / Disappear Timing")]
    public float visibleDuration = 2.0f;
    public float hiddenDuration = 2.5f;

    [Header("Spawn Area (Around Player)")]
    public Transform playerTransform;
    public float minSpawnRadius = 4f;
    public float maxSpawnRadius = 10f;
    public float yOffsetFromPlayer = 0f;

    [Header("Chase Settings")]
    public bool chasePlayer = true;
    public float moveSpeed = 5.5f;
    public bool facePlayer = true;

    [Header("Optional Sound")]
    public AudioSource audioSource;
    public AudioClip appearClip;

    private Renderer[] renderers;
    private Collider[] colliders;
    private EscapeGameManager gameManager;
    private bool isVisibleState = false;
    private float stateTimer = 0f;
    private bool hasTriggeredGameOver = false;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        colliders = GetComponentsInChildren<Collider>(true);
        gameManager = FindFirstObjectByType<EscapeGameManager>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (playerTransform == null && gameManager != null)
            playerTransform = gameManager.transform;

        hasTriggeredGameOver = false;
        SetGhostVisible(false);
        stateTimer = 1.0f;
    }

    void Update()
    {
        if (Time.timeScale == 0f || hasTriggeredGameOver) return;

        stateTimer -= Time.deltaTime;

        if (isVisibleState)
        {
            if (chasePlayer)
                MoveTowardsPlayer();

            if (stateTimer <= 0f)
            {
                SetGhostVisible(false);
                stateTimer = hiddenDuration;
            }
        }
        else
        {
            if (stateTimer <= 0f)
            {
                SpawnAtRandomPosition();
                SetGhostVisible(true);
                stateTimer = Mathf.Max(0.5f, visibleDuration);
            }
        }
    }

    private void SpawnAtRandomPosition()
    {
        Vector3 center = playerTransform != null ? playerTransform.position : transform.position;
        Vector2 randomDir = Random.insideUnitCircle;
        if (randomDir.sqrMagnitude < 0.001f)
            randomDir = Vector2.right;
        randomDir.Normalize();

        float radius = Random.Range(minSpawnRadius, maxSpawnRadius);
        float newX = center.x + randomDir.x * radius;
        float newZ = center.z + randomDir.y * radius;
        float newY = (playerTransform != null ? playerTransform.position.y : transform.position.y) + yOffsetFromPlayer;

        transform.position = new Vector3(newX, newY, newZ);

        if (facePlayer && playerTransform != null)
        {
            Vector3 lookPos = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
            transform.LookAt(lookPos);
        }

        if (audioSource != null && appearClip != null)
            audioSource.PlayOneShot(appearClip);
    }

    private void MoveTowardsPlayer()
    {
        if (playerTransform == null) return;

        Vector3 targetPos = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (facePlayer)
            transform.LookAt(targetPos);
    }

    private void SetGhostVisible(bool visible)
    {
        isVisibleState = visible;

        if (renderers != null)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                    renderers[i].enabled = visible;
            }
        }

        if (colliders != null)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != null)
                    colliders[i].enabled = visible;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isVisibleState || hasTriggeredGameOver || other == null) return;

        bool isPlayer =
            other.CompareTag("Player") ||
            other.GetComponentInParent<EscapeGameManager>() != null ||
            other.transform.root.name.ToLower().Contains("robert") ||
            other.transform.root.name.ToLower().Contains("player");

        if (!isPlayer) return;

        hasTriggeredGameOver = true;

        EscapeGameManager gm = other.GetComponentInParent<EscapeGameManager>();
        if (gm == null)
            gm = gameManager;

        if (gm != null)
        {
            gm.TriggerInstantGameOver();
        }
    }
}