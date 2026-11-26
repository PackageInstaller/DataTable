using Cinemachine;
using UnityEngine;

namespace Lens.Framework.Managers;

public class CustomizeCameraTacticsManager : NewCameraTacticsBase
{
	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_cinemachineVirtualCustomizeCamera.prefab";

	private Vector3 m_Pos;

	private float m_horizontal;

	private float m_vertical;

	private bool m_isHorizontal;

	public void SetNpcData(Transform targetTrans, Vector3 pos, float horizontalY = 0f, float verticalY = 0f, bool isHorizontal = false)
	{
		m_horizontal = horizontalY;
		m_vertical = verticalY;
		m_Pos = pos;
		m_isHorizontal = isHorizontal;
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
			trackedObjectOffset.x += m_Pos.x;
			trackedObjectOffset.y += m_Pos.y;
			trackedObjectOffset.z += m_Pos.z;
			cinemachineComponent.m_TrackedObjectOffset = trackedObjectOffset;
			AxisState horizontalAxis = cinemachineComponent2.m_HorizontalAxis;
			if (m_isHorizontal)
			{
				Vector3 eulerAngles = cineMachineCamera.Follow.rotation.eulerAngles;
				horizontalAxis.Value = m_horizontal + Mathf.Round(eulerAngles.y * 100f) / 100f;
			}
			else
			{
				horizontalAxis.Value += m_horizontal;
			}
			cinemachineComponent2.m_HorizontalAxis = horizontalAxis;
			AxisState verticalAxis = cinemachineComponent2.m_VerticalAxis;
			verticalAxis.Value += m_vertical;
			cinemachineComponent2.m_VerticalAxis = verticalAxis;
		}
	}
}
