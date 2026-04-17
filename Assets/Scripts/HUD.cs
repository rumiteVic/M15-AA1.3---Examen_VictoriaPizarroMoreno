using UnityEngine;

public class HUD : MonoBehaviour
{

    public GameObject buttonTest;
    public GameObject buttonExitTest;
    public GameObject testScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        testScreen.SetActive(false);
        buttonExitTest.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowTest()
    {
        buttonExitTest.SetActive(true);
        buttonTest.SetActive(false);
        testScreen.SetActive(true);
    }

    public void HideTest()
    {
        buttonExitTest.SetActive(false);
        buttonTest.SetActive(true);
        testScreen.SetActive(false);
    }


}
