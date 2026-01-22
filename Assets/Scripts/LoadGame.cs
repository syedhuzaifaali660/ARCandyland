using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadGame : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        Invoke("GameLoader", 5);
    }

private void GameLoader()
    {
        SceneManager.LoadScene(1);
    }
}
