using Cinemachine;
using UnityEngine;

namespace Lens.Framework.Managers;

public class NpcAreaLevelCameraTacticsManager : NewCameraTacticsBase
{
	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_cinemachineVirtualNpcKiBoDuelCamera.prefab";

	private int m_UnitId;

	private Vector3 m_CameraParam;

	private float m_VerticalAxis;

	private float m_HorizontalAxis;

	public void SetNpcAreaLevelData(Transform targetTrans, int unitId, Vector3 cameraParam, float verticalAxis, float horizontalAxis)
	{
		m_UnitId = unitId;
		m_CameraParam = cameraParam;
		m_VerticalAxis = verticalAxis;
		m_HorizontalAxis = horizontalAxis;
		cineMachineCamera.Follow = targetTrans;
		cineMachineCamera.LookAt = targetTrans;
		ApplySettings();
	}

	public void SetNpcData(Transform targetTrans)
	{
		cineMachineCamera.Follow = targetTrans;
		cineMachineCamera.LookAt = targetTrans;
		ApplySettings();
	}

	private void ApplySettings()
	{
		if (!(cineMachineCamera == null) && !(cineMachineCamera.Follow == null))
		{
			CinemachineFramingTransposer cinemachineComponent = cineMachineCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
			CinemachinePOV cinemachineComponent2 = cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
			Vector3 trackedObjectOffset = cinemachineComponent.m_TrackedObjectOffset;
			trackedObjectOffset.x = m_CameraParam.x + 0.44f;
			trackedObjectOffset.y = m_CameraParam.y;
			trackedObjectOffset.z = m_CameraParam.z;
			cinemachineComponent.m_TrackedObjectOffset = trackedObjectOffset;
			AxisState horizontalAxis = cinemachineComponent2.m_HorizontalAxis;
			horizontalAxis.Value = cineMachineCamera.Follow.rotation.eulerAngles.y - 180f;
			cinemachineComponent2.m_HorizontalAxis = horizontalAxis;
			cinemachineComponent2.m_VerticalAxis.Value = m_VerticalAxis;
		}
	}
}
