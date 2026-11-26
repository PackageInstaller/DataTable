using Cinemachine;
using UnityEngine;

namespace Lens.Framework.Managers;

public class HomeBuildCameraTacticsManager : NewCameraTacticsBase
{
	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_collectionCamera.prefab";

	private float m_CameraDistance = 2f;

	public void SetHomeBuildData(Transform targetTrans, float distance)
	{
		m_CameraDistance = distance;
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
			Vector3 eulerAngles = cineMachineCamera.Follow.rotation.eulerAngles;
			AxisState horizontalAxis = cinemachineComponent2.m_HorizontalAxis;
			horizontalAxis.Value = eulerAngles.y - 180f;
			cinemachineComponent2.m_HorizontalAxis = horizontalAxis;
			AxisState verticalAxis = cinemachineComponent2.m_VerticalAxis;
			verticalAxis.Value = eulerAngles.x;
			cinemachineComponent2.m_VerticalAxis = verticalAxis;
			cinemachineComponent.m_CameraDistance = m_CameraDistance;
		}
	}
}
