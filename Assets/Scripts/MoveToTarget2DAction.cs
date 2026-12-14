using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move to Target 2D", story: "[Self] moves to [Target] at [Speed] speed and stops within [StopDistance]", category: "Action/Navigation", id: "6dcabafd2dd9606272285b2d77b46931")]
public partial class MoveToTarget2DAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> Speed = new BlackboardVariable<float>(2f);
    [SerializeReference] public BlackboardVariable<float> StopDistance = new BlackboardVariable<float>(0.1f);
    [CreateProperty] private Transform actor;
    [CreateProperty] private Transform goal;

    protected override Status OnStart()
    {
        if (Self == null || Self.Value == null)
        {
            Debug.LogError("Move To Target 2D: Self is empty.");
            return Status.Failure;
        }

        if (Target == null || Target.Value == null)
        {
            Debug.LogError("Move To Target 2D: Target is empty.");
            return Status.Failure;
        }

        actor = Self.Value.transform;
        goal = Target.Value.transform;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (actor == null || goal == null)
            return Status.Failure;

        Vector3 pos = actor.position;
        Vector3 dest = goal.position;
        Vector2 from = new Vector2(pos.x, pos.y);
        Vector2 to = new Vector2(dest.x, dest.y);

        if (Vector2.Distance(from, to) <= StopDistance.Value)
            return Status.Success;

        Vector2 next = Vector2.MoveTowards(from, to, Speed.Value * Time.deltaTime);

        actor.position = new Vector3(next.x, next.y, pos.z);
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

