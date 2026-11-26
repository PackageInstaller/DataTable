using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class BattleSpecialIdleState : BaseState
{
	private string stateName;

	private float duration;

	public override void Enter(IFsmArgs args)
	{
		BattleSpecialIdleArgs battleSpecialIdleArgs = args as BattleSpecialIdleArgs;
		stateName = battleSpecialIdleArgs.stateName;
		duration = battleSpecialIdleArgs.duration / 1000f;
		base.Enter(args);
	}

	protected override void EnterDefaultPose()
	{
		m_entity.entity.PlayAnimation(stateName);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (time >= duration)
		{
			CutToIdle();
		}
	}

	private void CutToIdle()
	{
		bool isBattle = m_data.animator.blackBoard.isBattle;
		switch (m_data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			if (m_data.animator.HasState("Locomotion"))
			{
				m_data.animator.CrossFadeInFixedTime("Locomotion", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				m_entity.entity.state.ForceChangeState(EFsmStateType.Run);
			}
			else
			{
				m_data.animator.CrossFadeInFixedTime(isBattle ? "Engage_Idle" : "Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
				m_entity.entity.state.ForceChangeState(isBattle ? EFsmStateType.EngageIdle : EFsmStateType.Idle);
			}
			break;
		case ControlProperty.EMoveType.Air:
			m_data.animator.CrossFadeInFixedTime(isBattle ? "Engage_Idle_Air" : "Idle_Air", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
			m_entity.entity.state.ForceChangeState(isBattle ? EFsmStateType.EngageIdleAir : EFsmStateType.IdleAir);
			break;
		case ControlProperty.EMoveType.WaterSurface:
			m_data.animator.CrossFadeInFixedTime(isBattle ? "Engage_Idle_Water" : "Idle_Water", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
			m_entity.entity.state.ForceChangeState(isBattle ? EFsmStateType.EngageIdleWater : EFsmStateType.IdleWater);
			break;
		}
	}
}
