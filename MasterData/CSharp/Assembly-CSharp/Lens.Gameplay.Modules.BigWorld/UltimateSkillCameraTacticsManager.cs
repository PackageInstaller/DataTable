using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class UltimateSkillCameraTacticsManager : NewCameraTacticsBase
{
	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = true)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		DefaultCameraPriorityType = ECameraPriorityType.UltimateSkillCamera;
	}

	public override void Update()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void Dispose()
	{
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void OnSwitchEnterFinish()
	{
		base.OnSwitchEnterFinish();
	}

	public override void OnSwitchExitFinish()
	{
		CameraManager.RemoveTactics(this);
		base.OnSwitchExitFinish();
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
		entity?.Transmit(ETransmitType.UltimateCamera, null);
		entity?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
	}
}
