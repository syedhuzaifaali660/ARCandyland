using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{

    [Header("UI Elements")]
    public GameObject screen1;
    public GameObject screen2;
    public GameObject scoreCanvas;
    public GameObject screenCanvas;

    // Start is called before the first frame update
    void Awake()
    {
        screen1.SetActive(true);
        scoreCanvas.SetActive(false);
        GameManager.singleton.StopGame();
    }

    public void Screen2OnOffButton()
    {
        screen2.SetActive(true);
        screen1.SetActive(false);
    }

    public void Screen3OnOffButton()
    {
        scoreCanvas.SetActive(true);
        screen2.SetActive(false);
        screenCanvas.SetActive(false);
        GameManager.singleton.StartGame();
    }

    


}
