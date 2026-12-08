

using UnityEngine;

using TMPro;

using Unity.Collections;

using UnityEngine.XR.ARFoundation;

using UnityEngine.XR.ARSubsystems;
 
public class PoseMatching : MonoBehaviour

{

    public ARHumanBodyManager bodyManager;

    public TMP_Text feedbackText;

    public PoseSequenceManager poseSequenceManager;
 
    [Header("Pose 1 Settings")]

    public float handHeightTolerance = -0.20f;
 
    [Header("Pose 2 Settings")]

    public float handHeadDistance = 0.30f;
 
    [Header("Hold Settings")]

    public float poseHoldDuration = 0.25f;
 
    private float correctPoseTimer = 0f;

    private bool poseCompleted = false;

    private int lastLevelIndex = -1;
 
    bool TryGetJoint(

        NativeArray<XRHumanBodyPose2DJoint> joints,

        int jointIndex,

        out XRHumanBodyPose2DJoint result)

    {

        for (int i = 0; i < joints.Length; i++)

        {

            if (joints[i].index == jointIndex)

            {

                result = joints[i];

                return result.tracked;

            }

        }
 
        result = default;

        return false;

    }
 
    void Start()

    {

        if (bodyManager != null)

        {

            bodyManager.pose2DRequested = true;

        }

    }
 
    void Update()

    {

        if (bodyManager == null ||

            feedbackText == null ||

            poseSequenceManager == null)

            return;
 
        int currentLevel = poseSequenceManager.CurrentLevelIndex;
 
        // Reset detection when entering a new level

        if (currentLevel != lastLevelIndex)

        {

            lastLevelIndex = currentLevel;

            correctPoseTimer = 0f;

            poseCompleted = false;

        }
 
        if (!poseSequenceManager.CanCheckPose || poseCompleted)

            return;
 
        var joints =

            bodyManager.GetHumanBodyPose2DJoints(Allocator.Temp);
 
        try

        {

            // Track shoulders and hands

            bool rightShoulderTracked =

                TryGetJoint(joints, 2, out var rightShoulder);
 
            bool rightHandTracked =

                TryGetJoint(joints, 4, out var rightHand);
 
            bool leftShoulderTracked =

                TryGetJoint(joints, 5, out var leftShoulder);
 
            bool leftHandTracked =

                TryGetJoint(joints, 7, out var leftHand);
 
            if (!rightShoulderTracked ||

                !rightHandTracked ||

                !leftShoulderTracked ||

                !leftHandTracked)

            {

                correctPoseTimer = 0f;

                feedbackText.text = "Show your upper body!";

                return;

            }
 
            bool poseDetected = false;
 
            // LEVEL 1: Raise both arms

            if (currentLevel == 0)

            {

                bool rightArmRaised =

                    rightHand.position.y >

                    rightShoulder.position.y + handHeightTolerance;
 
                bool leftArmRaised =

                    leftHand.position.y >

                    leftShoulder.position.y + handHeightTolerance;
 
                poseDetected = rightArmRaised && leftArmRaised;

            }
 
            // LEVEL 2: Put both hands beside your head

            else if (currentLevel == 1)

            {

                bool headTracked =

                    TryGetJoint(joints, 0, out var head);
 
                if (!headTracked)

                {

                    correctPoseTimer = 0f;

                    feedbackText.text = "Show your upper body!";

                    return;

                }
 
                float rightHandDistance =

                    Vector2.Distance(rightHand.position, head.position);
 
                float leftHandDistance =

                    Vector2.Distance(leftHand.position, head.position);
 
                bool rightHandNearHead =

                    rightHandDistance <= handHeadDistance;
 
                bool leftHandNearHead =

                    leftHandDistance <= handHeadDistance;
 
                poseDetected =

                    rightHandNearHead && leftHandNearHead;

            }
 
            // Feedback

            if (poseDetected)

            {

                correctPoseTimer += Time.deltaTime;
 
                if (correctPoseTimer >= poseHoldDuration)

                {

                    poseCompleted = true;

                    feedbackText.text = "Correct! Great job! ⭐";
 
                    poseSequenceManager.OnPoseMatched();

                }

                else

                {

                    feedbackText.text = "Good! Hold your pose!";

                }

            }

            else

            {

                correctPoseTimer = 0f;
 
                if (currentLevel == 0)

                {

                    feedbackText.text = "Try again! Raise both arms!";

                }

                else

                {

                    feedbackText.text =

                        "Try again! Put both hands near your head!";

                }

            }

        }

        finally

        {

            if (joints.IsCreated)

            {

                joints.Dispose();

            }

        }

    }

}

 