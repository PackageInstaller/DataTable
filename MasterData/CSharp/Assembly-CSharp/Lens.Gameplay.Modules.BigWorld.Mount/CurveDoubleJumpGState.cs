using Azur.Gameplay.Log;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CurveDoubleJumpGState : BaseCurveJumpState
{
	protected override AnimationCurve RotateVelocityCurve => m_entity.GetEntity<AliveEntity>().data.characterControlProperty.mountRotateVelocityCurve;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (entity != null && entity.data.mountControlConfig != null)
		{
			p_jumpForwardCurve = entity.data.mountControlConfig.groundMoveParam.doubleJumpForwardCurve;
			p_jumpUpCurve = entity.data.mountControlConfig.groundMoveParam.doubleJumpUpCurve;
			p_duration = Mathf.Max(p_duration, p_jumpForwardCurve.keys[p_jumpForwardCurve.length - 1].time, p_jumpUpCurve.keys[p_jumpUpCurve.length - 1].time);
		}
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		p_MountEntity.GetEntity<MountEntity>()?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstGround);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		PlayerEntity entity2 = entity.GetPlayer().GetEntity<PlayerEntity>();
		if (entity2 != null)
		{
			entity2.data.doubleJump = true;
		}
		MountEntity entity3 = p_MountEntity.GetEntity<MountEntity>();
		entity.data.animator.CrossFade("DoubleJump", entity3.data.mountControlConfig.doubleJumpNormalizedTransitionTime, -1, entity3.data.mountControlConfig.doubleJumpNormalizedOffsetTime);
		base.EnterDefaultPose();
	}
}
