

using UnityEngine;

using UnityEngine.UI;

using TMPro;

using System.Collections;
 
public class PoseSequenceManager : MonoBehaviour

{

    [Header("Level Images")]

    public Image targetPoseImage;

    public Sprite[] poseImages;
 
    [Header("Feedback")]

    public TMP_Text feedbackText;

    public TMP_Text progressText;
 
    [Header("Next Level Button")]

    public Button nextLevelButton;
 
    private int currentLevelIndex = 0;

    private bool isTransitioning = false;

    private bool isLevelCompleted = false;
 
    public int CurrentLevelIndex => currentLevelIndex;
 
    public bool CanCheckPose

    {

        get

        {

            return !isTransitioning &&

                   !isLevelCompleted &&

                   currentLevelIndex < poseImages.Length;

        }

    }
 
    void Start()

    {

        if (nextLevelButton != null)

        {

            nextLevelButton.gameObject.SetActive(false);

        }
 
        ShowCurrentLevel();

    }
 
    void ShowCurrentLevel()

    {

        if (currentLevelIndex < poseImages.Length)

        {

            targetPoseImage.sprite = poseImages[currentLevelIndex];
 
            feedbackText.text = "Copy the pose!";
 
            progressText.text =

                "LEVEL " + (currentLevelIndex + 1);

        }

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
 
        feedbackText.text = "Correct! Great job! ⭐";
 
        yield return new WaitForSeconds(1.2f);
 
        isLevelCompleted = true;
 
        if (currentLevelIndex < poseImages.Length - 1)

        {

            feedbackText.text = "Level completed! 🎉";

            progressText.text =

                "LEVEL " + (currentLevelIndex + 1) + " COMPLETED";
 
            nextLevelButton.gameObject.SetActive(true);

        }

        else

        {

            feedbackText.text = "Amazing! All levels completed! 🎉";

            progressText.text = "ALL LEVELS COMPLETED!";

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
 
            nextLevelButton.gameObject.SetActive(false);
 
            ShowCurrentLevel();

        }

    }

}

 