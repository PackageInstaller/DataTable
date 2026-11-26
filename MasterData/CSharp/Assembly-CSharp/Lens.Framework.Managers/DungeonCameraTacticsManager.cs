using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine;
using UnityEngine;

namespace Lens.Framework.Managers;

public class DungeonCameraTacticsManager : NewCameraTacticsBase
{
	public const string CAMERA_PREFAB_PATH = "Program/Camera/pre_dungeonEntryCamera.prefab";

	private int m_DoorId;

	public void SetDungeonDoorId(Transform targetTrans, int doorId)
	{
		m_DoorId = doorId;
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
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_DoorId);
			if (data == null)
			{
				MJLog.LogError("DungeonCameraTacticsManager:ApplySettings - Invalid door id: {0}", m_DoorId);
				return;
			}
			float cameraDistance = data.cameraDistance;
			float cameraVerticalAngle = data.cameraVerticalAngle;
			float cameraHorizontalAngle = data.cameraHorizontalAngle;
			AxisState horizontalAxis = cinemachineComponent2.m_HorizontalAxis;
			horizontalAxis.Value = cameraHorizontalAngle;
			cinemachineComponent2.m_HorizontalAxis = horizontalAxis;
			AxisState verticalAxis = cinemachineComponent2.m_VerticalAxis;
			verticalAxis.Value = cameraVerticalAngle;
			cinemachineComponent2.m_VerticalAxis = verticalAxis;
			cinemachineComponent.m_CameraDistance = cameraDistance;
		}
	}
}
