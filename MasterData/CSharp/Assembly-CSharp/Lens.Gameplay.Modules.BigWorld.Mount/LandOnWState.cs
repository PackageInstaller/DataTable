using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class LandOnWState : BaseWaterSurfaceState
{
	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		if (entity2 == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		AliveEntity aliveEntity = entity2.data.rider?.GetEntity<AliveEntity>();
		entity2.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
		aliveEntity?.data.animator.SetOverrideTypeId(entity2.data.mountControlConfig.WaterRiderOverrideIndex);
		entity?.CrossFade("AirToLand_W", 0.25f);
		entity?.state.SetBool(entity.state.globalData.Flying, v: false);
		entity2.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstWaterSurface);
		if (entity != null)
		{
			entity.state.globalData.flyVerticalDir = 0;
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null)
		{
			entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
			ChangeControlConfigArgs changeControlConfigArgs = ClassManager.Get<ChangeControlConfigArgs>();
			changeControlConfigArgs.configType = ChangeControlConfigArgs.ControlConfigType.Character;
			entity.Transmit(ETransmitType.ChangeControlConfig, changeControlConfigArgs);
			ClassManager.Free(changeControlConfigArgs);
			entity.characterMovement.constrainToGround = true;
			entity.data.animator.SetBool(AnimParamHash.Running, value: false);
		}
	}
}
