using UnityEngine;

namespace Cinemachine;

internal class StaticPointVirtualCamera : ICinemachineCamera
{
	public string Name { get; private set; }

	public string Description
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public int Priority { get; set; }

	public Transform LookAt { get; set; }

	public Transform Follow { get; set; }

	public CameraState State { get; private set; }

	public GameObject VirtualCameraGameObject
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public bool IsValid
	{
		get
		{
			/*Error: Unknown opcode: 0x24*/;
		}
	}

	public ICinemachineCamera ParentCamera
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public StaticPointVirtualCamera(CameraState state, string name)
	{
		State = state;
		Name = name;
	}

	public void SetState(CameraState state)
	{
		State = state;
	}

	public bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false)
	{
		return false;
	}

	public void UpdateCameraState(Vector3 worldUp, float deltaTime)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void InternalUpdateCameraState(Vector3 worldUp, float deltaTime)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void OnTargetObjectWarped(Transform target, Vector3 positionDelta)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
