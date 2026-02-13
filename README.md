# Unity

## CameraFollowBillboard

A `MonoBehaviour` script that makes a GameObject:

1. **Follow the camera** — smoothly lerps toward the camera's position (plus a configurable offset).
2. **Billboard** — continuously rotates so its forward axis faces the camera.

### Inspector Settings

| Field | Description |
|---|---|
| **Target Camera** | Optional explicit camera. Falls back to `Camera.main`. |
| **Position Offset** | World-space (or camera-local) offset from the camera. |
| **Follow Speed** | Lerp speed for position tracking. Higher = snappier. |
| **Use Local Offset** | When enabled the offset is relative to the camera's orientation (e.g. "always 5 m in front"). |
| **Lock Y Axis** | Billboard rotates only around the Y-axis (good for upright sprites). |
| **Billboard Speed** | Slerp speed for rotation. Ignored when *Instant Billboard* is on. |
| **Instant Billboard** | Snap rotation every frame instead of lerping. |

### Quick Start

1. Attach `CameraFollowBillboard.cs` to any GameObject.
2. Adjust **Position Offset** and speeds in the Inspector.
3. Press Play — the object will follow and face the camera.
