using UnityEngine;
 
public class ScreenManager : MonoBehaviour
{
    public GameObject homePage;
    public GameObject characterPage;
 
    public void ShowCharacter()
    {
        homePage.SetActive(false);
        characterPage.SetActive(true);
    }
}