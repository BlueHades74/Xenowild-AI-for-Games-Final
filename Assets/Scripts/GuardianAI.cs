using UnityEngine;

public class GuardianAI : MonoBehaviour
{
    [SerializeField] private Transform parasite;
    [SerializeField] private Transform colonyBase;
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private float detectionRange = 4f;
    [SerializeField] private float attackRange = 0.35f;
    [SerializeField] private float patrolRadius = 2f;

    private enum State { Patrol, Chase, Attack, ReturnToBase }

    private State state = State.Patrol;
    private Vector2 home;
    private Vector2 patrolPoint;

    private void Start()
    {
        home = colonyBase != null ? (Vector2)colonyBase.position : (Vector2)transform.position;

        ChoosePatrolPoint();
    }

    private void Update()
    {
        switch (state)
        {
            case State.Patrol:
                if (parasite != null && Vector2.Distance(transform.position, parasite.position) <= detectionRange)
                {
                    state = State.Chase;
                    break;
                }

                if (Vector2.Distance((Vector2)transform.position, patrolPoint) < 0.1f) ChoosePatrolPoint();

                MoveTo(patrolPoint);
                break;

            case State.Chase:
                if (parasite == null || Vector2.Distance(transform.position, parasite.position) > detectionRange)
                {
                    state = State.ReturnToBase;
                }
                else if (Vector2.Distance(transform.position, parasite.position) <= attackRange)
                {
                    state = State.Attack;
                }
                else
                {
                    MoveTo(parasite.position);
                }
                break;

            case State.Attack:
                if (parasite != null)
                {
                    GameObject killedParasite = parasite.gameObject;
                    parasite = null;
                    Destroy(killedParasite);

                    Vector3 spawnPosition = colonyBase != null ? colonyBase.position : transform.position;
                    spawnPosition.z = transform.position.z;

                    Instantiate(gameObject, spawnPosition, transform.rotation);
                }

                state = State.ReturnToBase;
                break;

            case State.ReturnToBase:
                Vector2 destination = colonyBase != null ? (Vector2)colonyBase.position : home;

                if (Vector2.Distance((Vector2)transform.position, destination) < 0.15f)
                {
                    state = State.Patrol;
                    ChoosePatrolPoint();
                }
                else
                {
                    MoveTo(destination);
                }
                break;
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