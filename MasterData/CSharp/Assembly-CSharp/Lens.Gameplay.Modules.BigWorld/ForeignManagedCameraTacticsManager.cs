using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ForeignManagedCameraTacticsManager : NewCameraTacticsBase
{
	protected override void InitializeComponent()
	{
		cineMachineCamera = cinemachineCameraPrefab.GetComponent<CinemachineVirtualCamera>();
	}

	public override void SetEnabled(bool isEnable)
	{
	}

	public override void Update()
	{
	}

	public override void UpdateNode()
	{
	}

	public override void UpdateLookAtNode()
	{
	}

	public override void UpdateFollowNode()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	public override void OnReset()
	{
		cameraType = ECameraType.None;
		blendDefinitionCustom.IsValid = false;
		blendHintDefinitionCustom.IsValid = false;
		lastFrameEnable = false;
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
	}

	public override void OnSwitchEnterFinish()
	{
		base.OnSwitchEnterFinish();
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
	}

	public override void OnSwitchExitAndComplete()
	{
		base.OnSwitchExitAndComplete();
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		Vector3 eulerAngles = mainCameraBrain.transform.eulerAngles;
		mainCameraBrain.transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 0f);
	}

	public override bool CanFlotGunFollow()
	{
		return false;
	}

	public override void ShakeCamera(CameraShakeData shakeData, float time = -1f)
	{
	}
}
