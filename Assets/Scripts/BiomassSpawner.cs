using UnityEngine;

public class BiomassSpawner : MonoBehaviour
{
    [SerializeField] private GameObject biomassPrefab;
    [SerializeField] private Transform colonyBase;
    [SerializeField] private Vector2 minPosition = new Vector2(-8f, -4f);
    [SerializeField] private Vector2 maxPosition = new Vector2(8f, 4f);
    [SerializeField] private float spawnInterval = 8f;
    [SerializeField] private int maxBiomass = 8;
    [SerializeField] private float baseClearance = 1f;
    [SerializeField] private float nodeSpacing = 0.6f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnBiomass), spawnInterval, spawnInterval);
    }

    private void SpawnBiomass()
    {
        if (biomassPrefab == null) return;

        GameObject[] nodes = GameObject.FindGameObjectsWithTag("Biomass");

        if (nodes.Length >= maxBiomass) return;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            Vector2 point = new Vector2(Random.Range(minPosition.x, maxPosition.x), Random.Range(minPosition.y, maxPosition.y));

            if (colonyBase != null && Vector2.Distance(point, colonyBase.position) < baseClearance) continue;

            bool tooClose = false;

            foreach (GameObject node in nodes)
            {
                if (node != null && Vector2.Distance(point, node.transform.position) < nodeSpacing)
                {
                    tooClose = true;
                    break;
                }
            }

            if (tooClose) continue;

            Instantiate(biomassPrefab, new Vector3(point.x, point.y, transform.position.z), Quaternion.identity);
            return;
        }
    }
}