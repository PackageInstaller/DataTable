using Cinemachine;
using UnityEngine;

public class KeepCameraFOV : HotBehaviour
{
	public Camera gameCamera;

	private Camera _unitCamera;

	private void Awake()
	{
		_unitCamera = GetComponent<Camera>();
	}

	private void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(ChangeFOV);
	}

	private void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(ChangeFOV);
	}

	private void ChangeFOV(CinemachineBrain cine)
	{
		_unitCamera.fieldOfView = gameCamera.fieldOfView;
	}
}
