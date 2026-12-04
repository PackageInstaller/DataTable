using Cinemachine;
using UnityEngine;

namespace CSnap.Client;

public interface ILogicCamera
{
	string name { get; }

	bool isActivated { get; }

	Vector3 position { get; }

	Quaternion rotation { get; }

	ICinemachineCamera activeCinemachineCamera { get; }

	float fieldOfView { get; }

	float aspect { get; }

	void CameraUpdate(float dt);

	void CameraLateUpdate(float dt);

	void ForceCameraPosition(Vector3 pos, Quaternion rot);
}
