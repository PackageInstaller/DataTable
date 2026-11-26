using Azur.Gameplay.Core.Play;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraGroupAction : EntityAction
{
	public override void OnEnter()
	{
		base.OnEnter();
		CameraManager.SetControlCameraWithMouse(value: false);
		if (CameraManager.GetTactics(ECameraType.LookAt).enable)
		{
			CameraManager.SetControlCameraWithMouse(value: true);
			return;
		}
		if (CameraManager.switchFovTimelineFinalIgnore)
		{
			CameraManager.SetControlCameraWithMouse(value: true);
			return;
		}
		BattleCommonTacticsManager camera = CameraManager.CreateBattleCommonTactics();
		if (camera == null)
		{
			CameraManager.SetControlCameraWithMouse(value: true);
			return;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		if (tactics != null)
		{
			camera.cineMachineCamera.ForceCameraPosition(tactics.cineMachineCamera.transform.position, tactics.cineMachineCamera.transform.rotation);
		}
		camera.cineMachineCamera.LookAt = CameraManager.GetLookAtNode().transform;
		camera.cineMachineCamera.Follow = CameraManager.GetFollowNode().transform;
		camera.SetCameraDis(BattleConfigManager.Data.switchCameraDistance);
		camera.SetCameraFov(BattleConfigManager.Data.switchCameraFOV);
		camera.pov.m_VerticalAxis.Value = BattleConfigManager.Data.switchCameraHeightAngle;
		camera.pov.m_VerticalAxis.m_InputAxisValue = 0f;
		camera.pov.m_HorizontalAxis.m_InputAxisValue = 0f;
		if (tactics != null && tactics.pov != null)
		{
			tactics.pov.m_VerticalAxis.m_InputAxisValue = 0f;
			tactics.pov.m_HorizontalAxis.m_InputAxisValue = 0f;
		}
		camera.SetEnabled(isEnable: true);
		TimerMgr.instance.Once((float d) =>
		{
			CameraManager.SetControlCameraWithMouse(value: true);
			camera.SetEnabled(isEnable: false);
		}, (float)BattleConfigManager.Data.switchCameraRemainTime * 0.001f);
	}

	public override bool IsFinished()
	{
		return true;
	}
}
