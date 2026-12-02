using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField]
    private float speed = 2f;

    [SerializeField]
    private Transform pointA;

    [SerializeField]
    private Transform pointB;
    private Transform target;
    private void Start()
    {
        target = pointB;
    }

    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            target = target == pointA ? pointB : pointA;
        }
    }
}
