using Unity.Behavior;
using UnityEngine;

public class ColonyBase : MonoBehaviour
{
    [SerializeField] private int storedBiomass;

    public void DepositAndSpawn(GameObject sourceScavenger)
    {
        if (sourceScavenger == null) return;

        storedBiomass++;

        Vector3 spawnPosition = transform.position;
        spawnPosition.z = sourceScavenger.transform.position.z;

        GameObject newScavenger = Instantiate(sourceScavenger, spawnPosition, sourceScavenger.transform.rotation);

        BehaviorGraphAgent agent = newScavenger.GetComponent<BehaviorGraphAgent>();

        if (agent == null)
        {
            Debug.LogError("New Scavenger has no Behavior Graph Agent.");
            return;
        }

        bool selfSet = agent.SetVariableValue("Self", newScavenger);
        bool baseSet = agent.SetVariableValue("Base", gameObject);
        bool targetSet = agent.SetVariableValue<GameObject>("Target", null);

        if (!selfSet || !baseSet || !targetSet) Debug.LogError("Could not set the new Scavenger's Blackboard values.");
    }
}