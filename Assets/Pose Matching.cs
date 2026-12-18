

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

    public float handHeightTolerance = -0.03f;
 
    [Header("Pose 2 Settings")]

    public float handHeadDistance = 0.13f;
 
    [Header("Pose 3 - Lotus Pose Settings")]

    public float handKneeDistance = 0.21f;

    public float footCrossDistance = 0.32f;

    public float kneeOutwardDistance = 0.08f;
 
    [Header("Hold Settings")]

    public float poseHoldDuration = 0.45f;
 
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

            poseSequenceManager == null)

        {

            return;

        }
 
        feedbackText = poseSequenceManager.GetCurrentFeedbackText();
 
        if (feedbackText == null)

            return;
 
        int currentLevel = poseSequenceManager.CurrentLevelIndex;
 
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
 
            // POSE 1: Raise both arms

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
 
            // POSE 2: Put both hands beside the head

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
 
                poseDetected =

                    rightHandDistance <= handHeadDistance &&

                    leftHandDistance <= handHeadDistance;

            }
 
            // POSE 3: Seated lotus meditation pose

            else if (currentLevel == 2)

            {

                bool rightHipTracked =

                    TryGetJoint(joints, 8, out var rightHip);
 
                bool rightKneeTracked =

                    TryGetJoint(joints, 9, out var rightKnee);
 
                bool rightFootTracked =

                    TryGetJoint(joints, 10, out var rightFoot);
 
                bool leftHipTracked =

                    TryGetJoint(joints, 11, out var leftHip);
 
                bool leftKneeTracked =

                    TryGetJoint(joints, 12, out var leftKnee);
 
                bool leftFootTracked =

                    TryGetJoint(joints, 13, out var leftFoot);
 
                if (!rightHipTracked ||

                    !rightKneeTracked ||

                    !rightFootTracked ||

                    !leftHipTracked ||

                    !leftKneeTracked ||

                    !leftFootTracked)

                {

                    correctPoseTimer = 0f;

                    feedbackText.text = "Show your full body!";

                    return;

                }
 
                bool rightHandNearKnee =

                    Vector2.Distance(rightHand.position, rightKnee.position)
<= handKneeDistance;
 
                bool leftHandNearKnee =

                    Vector2.Distance(leftHand.position, leftKnee.position)
<= handKneeDistance;
 
                bool rightKneeOutward =

                    Mathf.Abs(rightKnee.position.x - rightHip.position.x)
> kneeOutwardDistance;
 
                bool leftKneeOutward =

                    Mathf.Abs(leftKnee.position.x - leftHip.position.x)
> kneeOutwardDistance;
 
                bool rightFootCrossed =

                    Vector2.Distance(rightFoot.position, leftKnee.position)
<= footCrossDistance;
 
                bool leftFootCrossed =

                    Vector2.Distance(leftFoot.position, rightKnee.position)
<= footCrossDistance;
 
                poseDetected =

                    rightHandNearKnee &&

                    leftHandNearKnee &&

                    rightKneeOutward &&

                    leftKneeOutward &&

                    rightFootCrossed &&

                    leftFootCrossed;

            }
 
            // FEEDBACK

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

                    feedbackText.text = "Try again! Raise both arms!";

                else if (currentLevel == 1)

                    feedbackText.text = "Try again! Put both hands near your head!";

                else if (currentLevel == 2)

                    feedbackText.text = "Try again! Sit cross-legged and place both hands on your knees!";

            }

        }

        finally

        {

            if (joints.IsCreated)

                joints.Dispose();

        }

    }

}

 