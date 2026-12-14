using UnityEngine;

public class ApexPredatorAI : MonoBehaviour
{
    [SerializeField] private Transform hunter;
    [SerializeField] private float speed = 1.8f;
    [SerializeField] private float huntRange = 6f;
    [SerializeField] private float eatRange = 0.4f;
    [SerializeField] private float roamRadius = 3f;

    private enum State { Roam, ChaseHunter, EatHunter }

    private State state = State.Roam;
    private Vector2 home;
    private Vector2 roamPoint;

    private void Start()
    {
        home = transform.position;
        ChooseRoamPoint();
    }

    private void Update()
    {
        switch (state)
        {
            case State.Roam:
                if (hunter != null && DistanceToHunter() <= huntRange)
                {
                    state = State.ChaseHunter;
                }
                else
                {
                    if (Vector2.Distance((Vector2)transform.position, roamPoint) < 0.1f) ChooseRoamPoint();

                    MoveTo(roamPoint);
                }
                break;

            case State.ChaseHunter:
                if (hunter == null || DistanceToHunter() > huntRange)
                {
                    state = State.Roam;
                }
                else if (DistanceToHunter() <= eatRange)
                {
                    state = State.EatHunter;
                }
                else
                {
                    MoveTo(hunter.position);
                }
                break;

            case State.EatHunter:
                if (hunter != null)
                {
                    GameObject prey = hunter.gameObject;
                    Instantiate(gameObject, transform.position, transform.rotation);
                    Destroy(prey);
                }

                hunter = null;
                state = State.Roam;
                ChooseRoamPoint();
                break;
        }
    }

    private float DistanceToHunter()
    {
        return Vector2.Distance((Vector2)transform.position, (Vector2)hunter.position);
    }

    private void MoveTo(Vector2 point)
    {
        Vector2 next = Vector2.MoveTowards((Vector2)transform.position, point, speed * Time.deltaTime);

        transform.position = new Vector3(next.x, next.y, transform.position.z);
    }

    private void ChooseRoamPoint()
    {
        roamPoint = home + Random.insideUnitCircle * roamRadius;
    }
}