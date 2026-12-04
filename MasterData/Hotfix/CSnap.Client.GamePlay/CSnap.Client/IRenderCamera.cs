using UnityEngine;

namespace CSnap.Client;

public interface IRenderCamera
{
	Camera Camera { get; set; }

	void CameraUpdate(float dt)
	{
	}

	void CameraLateUpdate(float dt)
	{
	}

	void UpdateCameraRotation(Quaternion rotation);
}
