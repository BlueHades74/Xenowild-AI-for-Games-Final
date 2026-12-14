using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Collect Biomass", story: "[Target] is collected and [Biomass] increases by one", category: "Action", id: "a3f63a2df79216bed37aa3cf52f3075a")]
public partial class CollectBiomassAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<int> Biomass;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Target == null || Target.Value == null || Biomass == null) return Status.Failure;

        GameObject resource = Target.Value;
        Target.Value = null;
        UnityEngine.Object.Destroy(resource);

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

