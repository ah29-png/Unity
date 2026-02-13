using UnityEngine;

/// <summary>
/// Follows the camera position with smoothing and always faces the camera.
/// Attach this script to any GameObject you want to behave like a billboard.
/// </summary>
public class CameraFollowBillboard : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform targetCamera;

    [Header("Position Follow")]
    [SerializeField, Min(0f)] private float positionLerpSpeed = 8f;
    [SerializeField] private Vector3 positionOffset = Vector3.zero;

    [Header("Billboard Rotation")]
    [SerializeField, Min(0f)] private float rotationLerpSpeed = 12f;

    private void Awake()
    {
        TryAssignMainCamera();
    }

    private void LateUpdate()
    {
        if (!TryAssignMainCamera())
        {
            return;
        }

        FollowCameraPosition();
        FaceCamera();
    }

    private bool TryAssignMainCamera()
    {
        if (targetCamera != null)
        {
            return true;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return false;
        }

        targetCamera = mainCamera.transform;
        return true;
    }

    private void FollowCameraPosition()
    {
        Vector3 desiredPosition = targetCamera.position + positionOffset;
        float t = 1f - Mathf.Exp(-positionLerpSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, t);
    }

    private void FaceCamera()
    {
        Vector3 toCamera = targetCamera.position - transform.position;
        if (toCamera.sqrMagnitude < 0.0001f)
        {
            return;
        }

        Quaternion desiredRotation = Quaternion.LookRotation(toCamera.normalized, targetCamera.up);
        float t = 1f - Mathf.Exp(-rotationLerpSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, t);
    }
}
