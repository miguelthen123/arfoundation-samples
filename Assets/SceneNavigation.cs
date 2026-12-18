

using UnityEngine;

using UnityEngine.SceneManagement;
 
public class SceneNavigation : MonoBehaviour

{

    public GameObject HomePage;

    public GameObject CharacterPage;

    public GameObject Level;

    public GameObject Pause;

    public GameObject Result;
 
    void Start()

    {

        if (PlayerPrefs.GetInt("ReturnToLevelPage", 0) == 1)

        {

            PlayerPrefs.SetInt("ReturnToLevelPage", 0);

            turnOnLevelPage();

        }

        else

        {

            turnOnHomePage();

        }

    }
 
    public void turnOnHomePage()

    {

        HomePage.SetActive(true);

        CharacterPage.SetActive(false);

        Level.SetActive(false);

        Pause.SetActive(false);

        Result.SetActive(false);

    }
 
    public void GoToNextScene()

    {

        HomePage.SetActive(false);

        CharacterPage.SetActive(true);

        Level.SetActive(false);

        Pause.SetActive(false);

        Result.SetActive(false);

    }
 
    public void turnOnLevelPage()

    {

        HomePage.SetActive(false);

        CharacterPage.SetActive(false);

        Level.SetActive(true);

        Pause.SetActive(false);

        Result.SetActive(false);

    }
 
    public void GoToLevel1()

    {

        PlayerPrefs.SetInt("SelectedLevel", 0);

        SceneManager.LoadScene("BodyTracking");

    }
 
    public void GoToLevel2()

    {

        PlayerPrefs.SetInt("SelectedLevel", 1);

        SceneManager.LoadScene("BodyTracking");

    }
 
    public void GoToLevel3()

    {

        PlayerPrefs.SetInt("SelectedLevel", 2);

        SceneManager.LoadScene("BodyTracking");

    }
 
    public void turnOnPausePage()

    {

        HomePage.SetActive(false);

        CharacterPage.SetActive(false);

        Level.SetActive(false);

        Pause.SetActive(true);

        Result.SetActive(false);

    }
 
    public void turnOnResultPage()

    {

        HomePage.SetActive(false);

        CharacterPage.SetActive(false);

        Level.SetActive(false);

        Pause.SetActive(false);

        Result.SetActive(true);

    }

}

 