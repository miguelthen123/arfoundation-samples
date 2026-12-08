using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class ARSpawnController : MonoBehaviour
{
    public enum SpawnMode
    {
        OnPlane,
        InMidAir
    }

    [Header("Mode Toggle")]
    [SerializeField] private SpawnMode spawnMode = SpawnMode.OnPlane;

    [Header("Shared References")]
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private Camera arCamera;

    [Header("Plane Mode Settings")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private bool moveExistingObjectOnPlane = false;

    [Header("Mid-Air Mode Settings")]
    [SerializeField] private float midAirDistance = 1.5f;
    [SerializeField] private bool faceCameraInMidAir = true;

    private GameObject spawnedPlaneObject;
    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private void Awake()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        if (raycastManager == null)
            raycastManager = GetComponent<ARRaycastManager>();
    }

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        if (Touch.activeTouches.Count == 0 || objectToSpawn == null)
            return;

        Touch primaryTouch = Touch.activeTouches[0];
        if (primaryTouch.phase != UnityEngine.InputSystem.TouchPhase.Began)
            return;

        if (spawnMode == SpawnMode.OnPlane)
        {
            TrySpawnOnPlane(primaryTouch.screenPosition);
        }
        else
        {
            TrySpawnInMidAir(primaryTouch.screenPosition);
        }
    }

    private void TrySpawnOnPlane(Vector2 screenPosition)
    {
        if (raycastManager == null)
            return;

        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (moveExistingObjectOnPlane && spawnedPlaneObject != null)
            {
                spawnedPlaneObject.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
            }
            else
            {
                spawnedPlaneObject = Instantiate(objectToSpawn, hitPose.position, hitPose.rotation);
            }
        }
    }

    private void TrySpawnInMidAir(Vector2 screenPosition)
    {
        if (arCamera == null)
            return;

        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        Vector3 spawnPosition = ray.GetPoint(midAirDistance);

        Quaternion spawnRotation = Quaternion.identity;
        if (faceCameraInMidAir)
        {
            Vector3 directionToCamera = arCamera.transform.position - spawnPosition;
            directionToCamera.y = 0f;
            if (directionToCamera.sqrMagnitude > 0.0001f)
                spawnRotation = Quaternion.LookRotation(-directionToCamera.normalized, Vector3.up);
        }

        // Instantiated in world space with no parent so it does not stick to the camera
        Instantiate(objectToSpawn, spawnPosition, spawnRotation);
    }

    // Optional: call from a UI Toggle or Button at runtime
    public void SetMidAirMode(bool enabled)
    {
        spawnMode = enabled ? SpawnMode.InMidAir : SpawnMode.OnPlane;
    }
}