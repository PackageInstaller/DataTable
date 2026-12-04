using CSnap.Core;
using CSnap.HFSM;
using Entitas;

namespace CustomGamePlay;

internal class MovementFSMState_DashMove : MovementFSMState_DisplacementCurveMove
{
	public MovementFSMState_DashMove(Entity entity, World w, MovementConfigBase movementConfig, bool isAutonomous)
		: base(entity, w, movementConfig, isAutonomous)
	{
	}

	public override void AddTransition()
	{
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(6, 0, (Transition<byte> t) => ShouldStopDash() && OwnerEntityIsIdle()));
		MovementFsmComponent.CustomFSM.AddTransition(new Transition<byte>(6, 1, (Transition<byte> t) => ShouldStopDash() && !OwnerEntityIsIdle()));
	}

	protected override void OnEnterState()
	{
		base.OnEnterState();
	}

	protected override void OnExitState()
	{
		base.OnExitState();
	}

	protected bool ShouldStopDash()
	{
		if (PawnUtil.IsDead(PawnEntity))
		{
			return true;
		}
		if (passedTime >= GetDuration())
		{
			return true;
		}
		return false;
	}

	protected override bool CheckTransition()
	{
		if (passedTime >= GetDuration())
		{
			return true;
		}
		return false;
	}
}
