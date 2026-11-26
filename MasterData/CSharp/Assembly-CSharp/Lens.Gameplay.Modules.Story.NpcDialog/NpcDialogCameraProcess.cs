using Azur.Gameplay.PlayerModule;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogCameraProcess : NpcDialogProcess
{
	private float _waitTime;

	private bool _waitingBlend;

	private MountStateCamera _savedMountCameraConfig;

	private bool _wasInMountState;

	protected override void OnApply(NpcDialogController controller)
	{
		RiderCameraTacticsManager riderCameraTacticsManager = CameraManager.GetTactics(ECameraType.Rider) as RiderCameraTacticsManager;
		int num;
		if (riderCameraTacticsManager != null && riderCameraTacticsManager.rideStateCameraConfig != null)
		{
			MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
			num = ((myPlayerData != null && myPlayerData.mainControlType == EPlayerMainControlType.Mount) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		_wasInMountState = flag;
		if (flag)
		{
			_savedMountCameraConfig = riderCameraTacticsManager.rideStateCameraConfig;
		}
		CameraManager.ActivateTactics(ECameraType.Story, CinemachineBlendDefinition.Style.EaseIn, 1000);
		AzurWorld.StoryMgr.SwitchCamera();
		IsApplyComplete = true;
	}

	protected override void OnRevert(NpcDialogController controller)
	{
		_waitTime = 0f;
		_waitingBlend = false;
		if (controller.stopReason == EStoryStopReason.Force)
		{
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.Story);
			if (tactics != null && tactics.enable)
			{
				CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
				CameraManager.DeactivateTactics(ECameraType.Story);
			}
			IsRevertComplete = true;
		}
		else if (CameraManager.GetTactics(ECameraType.Story) is StoryCameraTacticsManager { enable: not false } storyCameraTacticsManager)
		{
			float cameraPovH = storyCameraTacticsManager.GetCameraPovH();
			float cameraPovV = storyCameraTacticsManager.GetCameraPovV();
			float cameraPOVHorizontal = cameraPovH;
			float cameraPOVVertical = cameraPovV;
			CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom, 1000);
			_waitTime = 1.5f;
			_waitingBlend = true;
			storyCameraTacticsManager.DeactivateAfterBlend();
			if (_wasInMountState && _savedMountCameraConfig != null)
			{
				if (CameraManager.GetTactics(ECameraType.Rider) is RiderCameraTacticsManager riderCameraTacticsManager)
				{
					riderCameraTacticsManager.ApplyMountCameraConfig(_savedMountCameraConfig);
					riderCameraTacticsManager.SetCameraPOVHorizontal(cameraPOVHorizontal);
					riderCameraTacticsManager.SetCameraPOVVertical(cameraPOVVertical);
					riderCameraTacticsManager.SetCameraDis(_savedMountCameraConfig.Dis);
				}
			}
			else
			{
				CameraManager.GetTactics(ECameraType.NewWorld)?.SetCameraPOVHorizontal(cameraPOVHorizontal);
				CameraManager.GetTactics(ECameraType.NewWorld)?.SetCameraPOVVertical(cameraPOVVertical);
			}
		}
		else
		{
			IsRevertComplete = true;
		}
	}

	protected override void OnRevertUpdate(NpcDialogController controller, float deltaTime)
	{
		if (_waitingBlend)
		{
			_waitTime -= deltaTime;
			if (_waitTime <= 0f)
			{
				_waitingBlend = false;
				CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
				IsRevertComplete = true;
			}
		}
	}

	private void OnBlendComplete()
	{
		_waitTime = 0.5f;
		_waitingBlend = true;
	}
}
