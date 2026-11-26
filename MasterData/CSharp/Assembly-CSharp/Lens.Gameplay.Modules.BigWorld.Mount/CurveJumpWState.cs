using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CurveJumpWState : BaseCurveJumpState
{
	private bool m_enterFromSprint;

	private float SprintSpeedScale => BattleConfigManager.Data.sprintJumpSpeedScale;

	private float SprintSpeedYScale => BattleConfigManager.Data.sprintJumpSpeedYScale;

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
		m_enterFromSprint = false;
		if (m_entity.GetEntity<AliveEntity>().state.GetPreviousState() == EFsmStateType.SprintW)
		{
			m_enterFromSprint = true;
		}
	}

	protected override void EnterDefaultPose()
	{
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		m_entity.entity.data.animator.CrossFade("Jump_W", entity.data.mountControlConfig.jumpNormalizedTransitionTime, -1, entity.data.mountControlConfig.jumpNormalizedOffsetTime);
		m_entity.entity.data.animator.SetBool(AnimParamHash.Swim, value: false);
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
