using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct TaskCameraGazeProtectState
{
	public Vector3 outwardDir;

	public bool hasOutwardDir;

	public float weight;

	public bool active;

	public void Reset()
	{
		outwardDir = Vector3.back;
		hasOutwardDir = false;
		weight = 0f;
		active = false;
	}
}
