using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct TaskCameraGazeNewWorldSnapshot
{
	public bool valid;

	public Vector3 position;

	public Quaternion rotation;

	public bool hasPov;

	public float povHorizontal;

	public float povVertical;

	public float cameraDistance;
}
