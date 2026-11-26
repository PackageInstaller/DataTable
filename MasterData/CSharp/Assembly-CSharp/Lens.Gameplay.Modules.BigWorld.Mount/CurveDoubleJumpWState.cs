using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CurveDoubleJumpWState : BaseCurveJumpState
{
	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (entity != null && entity.data.mountControlConfig != null)
		{
			p_jumpForwardCurve = entity.data.mountControlConfig.waterSurfaceMoveParam.jumpForwardCurve;
			p_jumpUpCurve = entity.data.mountControlConfig.waterSurfaceMoveParam.jumpUpCurve;
			p_duration = Mathf.Max(p_duration, p_jumpForwardCurve.keys[p_jumpForwardCurve.length - 1].time, p_jumpUpCurve.keys[p_jumpUpCurve.length - 1].time);
		}
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		p_MountEntity.GetEntity<MountEntity>()?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstWaterSurface);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		PlayerEntity playerEntity = entity.GetPlayer()?.GetEntity<PlayerEntity>();
		if (playerEntity != null)
		{
			playerEntity.data.doubleJump = true;
		}
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		entity.data.animator.CrossFade("DoubleJump_W", entity2.data.mountControlConfig.doubleJumpNormalizedTransitionTime, -1, entity2.data.mountControlConfig.doubleJumpNormalizedOffsetTime);
		base.EnterDefaultPose();
	}
}
