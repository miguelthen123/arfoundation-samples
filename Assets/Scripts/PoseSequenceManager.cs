

using UnityEngine;

using UnityEngine.UI;

using TMPro;

using System.Collections;
 
public class PoseSequenceManager : MonoBehaviour

{

    [Header("Level Images")]

    public Image targetPoseImage;

    public Sprite[] poseImages;
 
    [Header("Feedback Text for Each Level")]

    public TMP_Text[] feedbackTexts;
 
    [Header("Progress Text")]

    public TMP_Text progressText;
 
    [Header("Next Buttons for Each Level")]

    public Button[] nextLevelButtons;
 
    private int currentLevelIndex = 0;

    private bool isTransitioning = false;

    private bool isLevelCompleted = false;
 
    public int CurrentLevelIndex => currentLevelIndex;
 
    public TMP_Text GetCurrentFeedbackText()

    {

        if (feedbackTexts == null ||

            currentLevelIndex < 0 ||

            currentLevelIndex >= feedbackTexts.Length)

        {

            return null;

        }
 
        return feedbackTexts[currentLevelIndex];

    }
 
    public bool CanCheckPose

    {

        get

        {

            return !isTransitioning &&

                   !isLevelCompleted &&

                   poseImages != null &&

                   currentLevelIndex >= 0 &&

                   currentLevelIndex < poseImages.Length;

        }

    }
 
    void Start()

    {

        currentLevelIndex = PlayerPrefs.GetInt("SelectedLevel", 0);
 
        HideAllNextButtons();
 
        ShowCurrentLevel();

    }
 
    void HideAllNextButtons()

    {

        if (nextLevelButtons == null)

            return;
 
        foreach (Button button in nextLevelButtons)

        {

            if (button != null)

            {

                button.gameObject.SetActive(false);

            }

        }

    }
 
    void ShowCurrentLevel()

    {

        if (poseImages == null ||

            currentLevelIndex < 0 ||

            currentLevelIndex >= poseImages.Length)

        {

            Debug.LogError("Pose image is missing or level index is invalid!");

            return;

        }
 
        HideAllNextButtons();
 
        if (targetPoseImage != null)

        {

            targetPoseImage.sprite = poseImages[currentLevelIndex];

        }
 
        TMP_Text activeFeedback = GetCurrentFeedbackText();
 
        if (activeFeedback != null)

        {

            activeFeedback.text = "Copy the pose!";

        }
 
        if (progressText != null)

        {

            progressText.text = "LEVEL " + (currentLevelIndex + 1);

        }
 
        Debug.Log("Current Level: " + (currentLevelIndex + 1));

    }
 
    public void OnPoseMatched()

    {

        if (!CanCheckPose)

            return;
 
        StartCoroutine(LevelCompletedRoutine());

    }
 
    IEnumerator LevelCompletedRoutine()

    {

        isTransitioning = true;
 
        TMP_Text activeFeedback = GetCurrentFeedbackText();
 
        if (activeFeedback != null)

        {

            activeFeedback.text = "Correct! Great job! ⭐";

        }
 
        yield return new WaitForSeconds(1.2f);
 
        isLevelCompleted = true;
 
        if (activeFeedback != null)

        {

            activeFeedback.text = "Level completed! 🎉";

        }
 
        if (progressText != null)

        {

            progressText.text =

                "LEVEL " + (currentLevelIndex + 1) + " COMPLETED";

        }
 
        if (nextLevelButtons != null &&

            currentLevelIndex < nextLevelButtons.Length)

        {

            if (nextLevelButtons[currentLevelIndex] != null)

            {

                nextLevelButtons[currentLevelIndex].gameObject.SetActive(true);

            }

        }
 
        isTransitioning = false;

    }
 
    public void StartNextLevel()

    {

        if (!isLevelCompleted)

            return;
 
        currentLevelIndex++;
 
        if (currentLevelIndex < poseImages.Length)

        {

            isLevelCompleted = false;

            ShowCurrentLevel();

        }

    }

}

 