using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldResetManager : MonoBehaviour
{
    [SerializeField] private float emptyWorldDelay = 1f;

    private float emptyWorldTimer;
    private bool restarting;

    private void Update()
    {
        int creatureCount = FindObjectsByType<LifeTimer>(FindObjectsSortMode.None).Length;

        if (creatureCount > 0)
        {
            emptyWorldTimer = 0f;
            return;
        }

        emptyWorldTimer += Time.deltaTime;

        if (emptyWorldTimer < emptyWorldDelay || restarting) return;

        restarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}