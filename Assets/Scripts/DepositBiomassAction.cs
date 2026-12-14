using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DepositBiomass", story: "[Self] deposits biomass at [Base]", category: "Action", id: "e02f02b614c6b9660fc30472c535a044")]
public partial class DepositBiomassAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Base;

    protected override Status OnUpdate()
    {
        if (Self == null || Self.Value == null || Base == null || Base.Value == null)
            return Status.Failure;

        ColonyBase colony = Base.Value.GetComponent<ColonyBase>();

        if (colony == null)
        {
            Debug.LogError("Base has no ColonyBase component.");
            return Status.Failure;
        }

        colony.DepositAndSpawn(Self.Value);
        return Status.Success;
    }
}