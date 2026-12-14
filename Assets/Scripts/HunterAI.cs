using UnityEngine;

public class HunterAI : MonoBehaviour
{
    [SerializeField] private Transform guardian;
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private float chaseRange = 4f;
    [SerializeField] private float attackRange = 0.35f;
    [SerializeField] private float patrolRadius = 2f;

    private enum State { Patrol, Chase, Attack }

    private State state = State.Patrol;
    private Vector2 home;
    private Vector2 patrolPoint;

    private void Start()
    {
        home = transform.position;
        ChoosePatrolPoint();
    }

    private void Update()
    {
        if (guardian != null)
        {
            float distance = Vector2.Distance((Vector2)transform.position, (Vector2)guardian.position);

            if (state == State.Patrol && distance <= chaseRange) state = State.Chase;

            if (state == State.Chase)
            {
                if (distance > chaseRange)
                {
                    state = State.Patrol;
                    ChoosePatrolPoint();
                }
                else if (distance <= attackRange)
                {
                    state = State.Attack;
                }
            }
        }
        else if (state != State.Patrol)
        {
            state = State.Patrol;
            ChoosePatrolPoint();
        }

        if (state == State.Patrol)
        {
            if (Vector2.Distance((Vector2)transform.position, patrolPoint) < 0.1f) ChoosePatrolPoint();

            MoveTo(patrolPoint);
        }
        else if (state == State.Chase)
        {
            MoveTo(guardian.position);
        }
        else if (state == State.Attack)
        {
            Destroy(guardian.gameObject);
            guardian = null;
            state = State.Patrol;
            ChoosePatrolPoint();
        }
    }

    private void MoveTo(Vector2 point)
    {
        Vector2 next = Vector2.MoveTowards((Vector2)transform.position, point, speed * Time.deltaTime);

        transform.position = new Vector3(next.x, next.y, transform.position.z);
    }

    private void ChoosePatrolPoint()
    {
        patrolPoint = home + Random.insideUnitCircle * patrolRadius;
    }
}