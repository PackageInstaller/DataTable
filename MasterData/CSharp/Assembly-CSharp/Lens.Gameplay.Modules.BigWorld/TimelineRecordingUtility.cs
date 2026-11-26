using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TimelineRecordingUtility : MonoBehaviour
{
	public CinemachineVirtualCamera camera;

	public Transform lookAtTarget;

	public void SetLookAtTarget()
	{
		camera.LookAt = lookAtTarget;
	}

	public void ResetLookAtTarget()
	{
		camera.LookAt = null;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
