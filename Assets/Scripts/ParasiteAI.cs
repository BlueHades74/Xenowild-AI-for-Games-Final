using UnityEngine;

public class ParasiteAI : MonoBehaviour
{
    [SerializeField] private Transform scavenger;
    [SerializeField] private Transform apexPredator;
    [SerializeField] private Transform[] tacticalLocations;
    [SerializeField] private float speed = 1.2f;
    [SerializeField] private float infectRange = 0.35f;
    [SerializeField] private float blockedSightPenalty = 10f;

    private enum State { ChooseLocation, MoveToLocation, ApproachTarget, Infect }

    private State state = State.ChooseLocation;
    private Transform target;
    private Transform chosenLocation;

    private void Update()
    {
        if (target == null)
        {
            target = ChoosePrey();
            chosenLocation = null;
            state = State.ChooseLocation;

            if (target == null) return;
        }

        switch (state)
        {
            case State.ChooseLocation:
                chosenLocation = ChooseBestLocation();
                state = chosenLocation != null ? State.MoveToLocation : State.ApproachTarget;
                break;

            case State.MoveToLocation:
                if (chosenLocation == null || Vector2.Distance(transform.position, chosenLocation.position) < 0.15f)
                {
                    state = State.ApproachTarget;
                }
                else
                {
                    MoveTo(chosenLocation.position);
                }
                break;

            case State.ApproachTarget:
                if (Vector2.Distance(transform.position, target.position) <= infectRange)
                {
                    state = State.Infect;
                }
                else
                {
                    MoveTo(target.position);
                }
                break;

            case State.Infect:
                InfectTarget();
                break;
        }
    }

    private Transform ChoosePrey()
    {
        if (scavenger == null) return apexPredator;
        if (apexPredator == null) return scavenger;

        return Vector2.Distance(transform.position, scavenger.position) <= Vector2.Distance(transform.position, apexPredator.position) ? scavenger : apexPredator;
    }

    private Transform ChooseBestLocation()
    {
        Transform best = null;
        float bestScore = float.PositiveInfinity;

        if (tacticalLocations == null) return null;

        foreach (Transform location in tacticalLocations)
        {
            if (location == null) continue;

            float score = Vector2.Distance(location.position, target.position);

            if (!HasClearLineOfSight(location.position)) score += blockedSightPenalty;

            if (score < bestScore)
            {
                bestScore = score;
                best = location;
            }
        }

        return best;
    }

    private bool HasClearLineOfSight(Vector2 from)
    {
        RaycastHit2D hit = Physics2D.Linecast(from, target.position);

        return hit.collider == null || hit.transform == target || hit.transform.IsChildOf(target);
    }

    private void InfectTarget()
    {
        bool ateApex = target == apexPredator;
        GameObject victim = target.gameObject;

        if (ateApex) apexPredator = null;
        else scavenger = null;

        target = null;
        chosenLocation = null;
        state = State.ChooseLocation;

        Destroy(victim);

        int newParasites = ateApex ? 2 : 1;

        for (int i = 0; i < newParasites; i++) Instantiate(gameObject, transform.position, transform.rotation);
    }

    private void MoveTo(Vector2 point)
    {
        Vector2 next = Vector2.MoveTowards((Vector2)transform.position, point, speed * Time.deltaTime);

        transform.position = new Vector3(next.x, next.y, transform.position.z);
    }
}