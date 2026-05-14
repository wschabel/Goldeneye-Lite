using UnityEngine;
/// <summary>
/// Simple 3D patrol: enemy moves between two points.
/// Setup:
/// 1. Add to Enemy object.
/// 2. Assign pointA and pointB in Inspector.
/// 3. Optionally rotate to face direction of movement.
/// </summary>
public class EnemyPatrol3D : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;
    private Transform target;
    void Start()
    {
        target = pointB;
    }
    void Update()
    {
        if (pointA == null || pointB == null) return;
        // Move towards current target
        transform.position = Vector3.MoveTowards(
        transform.position,
        target.position,
        moveSpeed * Time.deltaTime
        );
        // Look at movement direction (optional)
        Vector3 direction = target.position - transform.position;
        direction.y = 0f; // keep upright
        if (direction.magnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
        // Switch target when close
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            target = (target == pointA) ? pointB : pointA;
        }
    }
}
