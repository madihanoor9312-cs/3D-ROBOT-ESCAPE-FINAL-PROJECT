using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GhostChaser : MonoBehaviour
{
    [Header("Chase Settings")]
    public Transform playerTransform;
    public float chaseSpeed = 3.2f;
    public float catchDistance = 1.6f;
    public float restartDelay = 1.2f;

    [Header("UI Feedback")]
    public TextMeshProUGUI promptText;
    public string caughtMessage = "The Ghost caught you! Don't stop!";

    private bool hasCaughtPlayer = false;

    void Start()
    {
        if (playerTransform == null)
        {
            GameObject p = GameObject.Find("FirstPersonPlayer");
            if (p == null) p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }

        if (promptText == null)
        {
            GameObject pt = GameObject.Find("PromptText");
            if (pt != null) promptText = pt.GetComponent<TextMeshProUGUI>();
        }
    }

    void Update()
    {
        if (hasCaughtPlayer || playerTransform == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            playerTransform.position,
            chaseSpeed * Time.deltaTime
        );

        Vector3 lookDir = playerTransform.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 8f);
        }

        if (Vector3.Distance(transform.position, playerTransform.position) <= catchDistance)
        {
            CatchPlayer();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hasCaughtPlayer && IsPlayer(other.gameObject))
        {
            CatchPlayer();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!hasCaughtPlayer && IsPlayer(collision.gameObject))
        {
            CatchPlayer();
        }
    }

    private bool IsPlayer(GameObject obj)
    {
        if (playerTransform != null && (obj.transform == playerTransform || obj.transform.IsChildOf(playerTransform)))
            return true;

        return obj.CompareTag("Player") || obj.transform.root.CompareTag("Player") || obj.name.ToLower().Contains("player");
    }

    private void CatchPlayer()
    {
        hasCaughtPlayer = true;

        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
            promptText.text = caughtMessage;
            promptText.color = Color.red;
        }

        Invoke(nameof(RestartLevel), restartDelay);
    }

    private void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}