using UnityEngine;

public class MovingPlatform3D : MonoBehaviour
{
    [Header("Movement Points")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2.5f;
    public float waitAtEnds = 0.3f;

    private Vector3 targetPosition;
    private float waitTimer = 0f;

    void Start()
    {
        if (pointA != null && pointB != null)
        {
            transform.position = pointA.position;
            targetPosition = pointB.position;
        }
        else
        {
            targetPosition = transform.position;
        }
    }

    void Update()
    {
        if (pointA == null || pointB == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitAtEnds)
            {
                waitTimer = 0f;
                targetPosition = (Vector3.Distance(targetPosition, pointB.position) < 0.05f)
                    ? pointA.position
                    : pointB.position;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Transform root = GetPlayerRoot(other.gameObject);
        if (root != null)
        {
            root.SetParent(transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Transform root = GetPlayerRoot(other.gameObject);
        if (root != null && root.parent == transform)
        {
            root.SetParent(null);
        }
    }

    private Transform GetPlayerRoot(GameObject obj)
    {
        if (obj.CompareTag("Player") || obj.name.ToLower().Contains("firstpersonplayer"))
            return obj.transform;

        if (obj.transform.root.CompareTag("Player") || obj.transform.root.name.ToLower().Contains("firstpersonplayer"))
            return obj.transform.root;

        return null;
    }
}