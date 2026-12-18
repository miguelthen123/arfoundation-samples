

using UnityEngine;

using UnityEngine.SceneManagement;
 
public class PauseMenuController : MonoBehaviour

{

    [Header("Level Pages")]

    public GameObject level1Page;

    public GameObject level2Page;

    public GameObject level3Page;
 
    [Header("Pause Page")]

    public GameObject pausePage;
 
    [Header("Result Page")]

    public GameObject celebrationPage;
 
    private GameObject currentLevelPage;
 
    void Start()

    {

        int selectedLevel = PlayerPrefs.GetInt("SelectedLevel", 0);
 
        pausePage.SetActive(false);

        celebrationPage.SetActive(false);
 
        level1Page.SetActive(selectedLevel == 0);

        level2Page.SetActive(selectedLevel == 1);

        level3Page.SetActive(selectedLevel == 2);
 
        if (selectedLevel == 0)

        {

            currentLevelPage = level1Page;

        }

        else if (selectedLevel == 1)

        {

            currentLevelPage = level2Page;

        }

        else

        {

            currentLevelPage = level3Page;

        }

    }
 
    public void OpenPause()

    {

        currentLevelPage.SetActive(false);

        pausePage.SetActive(true);

    }
 
    public void ResumeGame()

    {

        pausePage.SetActive(false);

        currentLevelPage.SetActive(true);

    }
 
    public void ShowCelebrationPage()

    {

        level1Page.SetActive(false);

        level2Page.SetActive(false);

        level3Page.SetActive(false);
 
        pausePage.SetActive(false);

        celebrationPage.SetActive(true);

    }
 
    public void ContinueToNextLevel()

    {

        int selectedLevel = PlayerPrefs.GetInt("SelectedLevel", 0);
 
        if (selectedLevel == 0)

        {

            // Level 1 → Level 2

            PlayerPrefs.SetInt("SelectedLevel", 1);

            SceneManager.LoadScene("BodyTracking");

        }

        else if (selectedLevel == 1)

        {

            // Level 2 → Level 3

            PlayerPrefs.SetInt("SelectedLevel", 2);

            SceneManager.LoadScene("BodyTracking");

        }

        else if (selectedLevel == 2)

        {

            // Level 3 → Level Selection

            PlayerPrefs.SetInt("ReturnToLevelPage", 1);

            SceneManager.LoadScene("HomePage");

        }

    }
 
    public void ExitToLevelPage()

    {

        PlayerPrefs.SetInt("ReturnToLevelPage", 1);

        SceneManager.LoadScene("HomePage");

    }

}

 