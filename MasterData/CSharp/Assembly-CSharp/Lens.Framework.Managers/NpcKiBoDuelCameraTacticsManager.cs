using Azur.Gameplay.Table;
using Cinemachine;
using UnityEngine;

namespace Lens.Framework.Managers;

public class NpcKiBoDuelCameraTacticsManager : NewCameraTacticsBase
{
	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_cinemachineVirtualNpcKiBoDuelCamera.prefab";

	private int m_UnitId;

	public void SetNpcKiBoDuelData(Transform targetTrans, int unitId)
	{
		m_UnitId = unitId;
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
			trackedObjectOffset.y = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(m_UnitId).fallowCamShift;
			cinemachineComponent.m_TrackedObjectOffset = trackedObjectOffset;
			AxisState horizontalAxis = cinemachineComponent2.m_HorizontalAxis;
			Vector3 eulerAngles = cineMachineCamera.Follow.rotation.eulerAngles;
			horizontalAxis.Value += Mathf.Round(eulerAngles.y * 100f) / 100f;
			cinemachineComponent2.m_HorizontalAxis = horizontalAxis;
		}
	}
}
