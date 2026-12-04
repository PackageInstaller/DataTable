using System;
using Cinemachine;
using UnityEngine;

namespace CSnap.Client;

public interface IVirtualCamera
{
	Transform follow { get; set; }

	Transform lookAt { get; set; }

	int priority { get; set; }

	bool isActivated { get; }

	bool isFreezeRotation { get; set; }

	int m_LayerIndex { get; set; }

	object proxy { get; }

	GameObject vcamGameObj { get; }

	Vector3 lookAtPos { get; }

	Vector3 followPos { get; }

	Vector3? aimPoint { get; set; }

	Vector3? crosshairHitPoint { get; set; }

	float zoomMagnification { get; set; }

	ICinemachineCamera activeChild { get; }

	event Action<IVirtualCamera, ILogicCamera> onActiveForOutputCamera;

	void SetCameraDataController(ICameraDataController cameraDataController);

	void Activate();

	void Deactivate();

	void PopulateCameraData(ref CameraData cameraData);

	void ActiveForOutputCamera(ILogicCamera outputCamera, IVirtualCamera vcam = null);

	void OnTransitionFromCamera(IVirtualCamera fromCam);

	void UpdateCameraState(float dt);

	void ForceCameraPosition(Vector3 position, Quaternion rotation);

	Vector3 GetSupposedCameraPos();
}
