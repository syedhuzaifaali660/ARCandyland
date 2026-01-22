using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("GameComponents")]
    public GameObject ARCam;
    public GameObject imageTarget;

    [HideInInspector] public static GameManager singleton;



    private void Awake()
    {
        if (singleton == null)
            singleton = this;
        else if (singleton != this)
            Destroy(gameObject);

    }


    public void StartGame()
    {
        ARCam.SetActive(true);
        imageTarget.SetActive(true);
    }

    public void StopGame()
    {
        ARCam.SetActive(false);
        imageTarget.SetActive(false);
    }
}
