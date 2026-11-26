using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BossBigCourageCameraTacticsManager : NewCameraTacticsBase
{
	public static int bossBigCourageDisableCallIndex = -1;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		SetCameraMinDis(1f);
		SetCameraMaxDis(20f);
	}

	protected override void InitializeComponent()
	{
		base.InitializeComponent();
		inputProvider = cinemachineCameraPrefab.GetOrAddComponent<VirtualCameraInputProvider>();
		AddOrGetCameraComponent<CameraBehaviorComponent>(null);
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		enable = true;
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
	}

	public override void OnSwitchExit()
	{
		p_isBlending = true;
		blendType = EBlendType.Exit;
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
	}
}
