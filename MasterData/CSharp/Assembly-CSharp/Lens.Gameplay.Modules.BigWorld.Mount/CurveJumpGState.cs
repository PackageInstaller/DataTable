using Azur.Gameplay.Log;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CurveJumpGState : BaseCurveJumpState
{
	private bool m_enterFromSprint;

	private float SprintSpeedScale => BattleConfigManager.Data.sprintJumpSpeedScale;

	private float SprintSpeedYScale => BattleConfigManager.Data.sprintJumpSpeedYScale;

	protected override AnimationCurve RotateVelocityCurve => m_entity.GetEntity<AliveEntity>().data.characterControlProperty.mountRotateVelocityCurve;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (entity != null && entity.data.mountControlConfig != null)
		{
			p_jumpForwardCurve = entity.data.mountControlConfig.groundMoveParam.jumpForwardCurve;
			p_jumpUpCurve = entity.data.mountControlConfig.groundMoveParam.jumpUpCurve;
			p_duration = Mathf.Max(p_jumpForwardCurve.keys[p_jumpForwardCurve.length - 1].time, p_jumpUpCurve.keys[p_jumpUpCurve.length - 1].time);
		}
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		p_MountEntity.GetEntity<MountEntity>().ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstGround);
		m_enterFromSprint = false;
		if (m_entity.GetEntity<AliveEntity>().state.GetPreviousState() == EFsmStateType.MountSprint)
		{
			m_enterFromSprint = true;
		}
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		entity.data.animator.CrossFade("Jump", entity2.data.mountControlConfig.jumpNormalizedTransitionTime, -1, entity2.data.mountControlConfig.jumpNormalizedOffsetTime);
		base.EnterDefaultPose();
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 result = base.CalcDesiredCurveVelocity();
		if (m_enterFromSprint)
		{
			result.x *= SprintSpeedScale;
			if (result.y > 0f)
			{
				result.y *= SprintSpeedYScale;
			}
			result.z *= SprintSpeedScale;
		}
		return result;
	}
}
