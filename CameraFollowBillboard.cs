using UnityEngine;

/// <summary>
/// Attaches to a GameObject so that it:
///   1. Follows the main camera's position with configurable lerp smoothing.
///   2. Billboards (always rotates to face the camera).
/// </summary>
public class CameraFollowBillboard : MonoBehaviour
{
    [Header("Follow Settings")]

    [Tooltip("Optional explicit camera reference. Falls back to Camera.main if left empty.")]
    [SerializeField] private Camera targetCamera;

    [Tooltip("Offset from the camera position (in world space) where the object should sit.")]
    [SerializeField] private Vector3 positionOffset = new Vector3(0f, 0f, 5f);

    [Tooltip("How quickly the object lerps toward the target position. Higher = snappier.")]
    [Range(0.1f, 50f)]
    [SerializeField] private float followSpeed = 5f;

    [Tooltip("If true the offset is interpreted in the camera's local space, " +
             "so the object always stays e.g. 5 units in front of the camera regardless of rotation.")]
    [SerializeField] private bool useLocalOffset = true;

    [Header("Billboard Settings")]

    [Tooltip("If true the billboard only rotates around the Y-axis (useful for upright sprites/quads).")]
    [SerializeField] private bool lockYAxis = false;

    [Tooltip("How quickly the billboard rotation lerps toward the target rotation. " +
             "Set very high (or use instantBillboard) for an always-facing look.")]
    [Range(0.1f, 50f)]
    [SerializeField] private float billboardSpeed = 15f;

    [Tooltip("When true the rotation snaps instantly to face the camera each frame (no lerp).")]
    [SerializeField] private bool instantBillboard = false;

    // ------------------------------------------------------------------ //

    private Camera cam;

    // ------------------------------------------------------------------ //

    private void Start()
    {
        ResolveCamera();

        // Snap to the target position immediately on the first frame so
        // there is no visible "fly-in" from the origin.
        if (cam != null)
        {
            transform.position = ComputeTargetPosition();
            ApplyBillboard(instant: true);
        }
    }

    private void LateUpdate()
    {
        // LateUpdate runs after the camera has finished moving for the
        // frame, which prevents jitter.
        if (cam == null)
        {
            ResolveCamera();
            if (cam == null) return;
        }

        FollowCamera();
        ApplyBillboard(instantBillboard);
    }

    // ------------------------------------------------------------------ //
    // Position follow
    // ------------------------------------------------------------------ //

    private void FollowCamera()
    {
        Vector3 target = ComputeTargetPosition();
        transform.position = Vector3.Lerp(transform.position, target, followSpeed * Time.deltaTime);
    }

    private Vector3 ComputeTargetPosition()
    {
        if (useLocalOffset)
        {
            // Offset relative to the camera's orientation.
            return cam.transform.position
                 + cam.transform.right   * positionOffset.x
                 + cam.transform.up      * positionOffset.y
                 + cam.transform.forward * positionOffset.z;
        }

        // Offset in raw world space.
        return cam.transform.position + positionOffset;
    }

    // ------------------------------------------------------------------ //
    // Billboarding
    // ------------------------------------------------------------------ //

    private void ApplyBillboard(bool instant)
    {
        Quaternion targetRotation = ComputeBillboardRotation();

        if (instant)
        {
            transform.rotation = targetRotation;
        }
        else
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                billboardSpeed * Time.deltaTime
            );
        }
    }

    private Quaternion ComputeBillboardRotation()
    {
        // Direction from this object toward the camera.
        Vector3 directionToCamera = cam.transform.position - transform.position;

        if (lockYAxis)
        {
            // Flatten so we only rotate around the world Y-axis.
            directionToCamera.y = 0f;
        }

        if (directionToCamera.sqrMagnitude < 0.0001f)
        {
            // Avoid zero-length look direction.
            return transform.rotation;
        }

        // LookRotation points the object's forward (+Z) toward the camera.
        return Quaternion.LookRotation(directionToCamera, Vector3.up);
    }

    // ------------------------------------------------------------------ //
    // Helpers
    // ------------------------------------------------------------------ //

    private void ResolveCamera()
    {
        cam = targetCamera != null ? targetCamera : Camera.main;
    }
}
