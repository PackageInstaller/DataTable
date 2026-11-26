namespace Azur.Gameplay.PlayerModule;

public class WaitingLeaveState : RideStateBase
{
	public override EMountRideState StateType => EMountRideState.WaitingLeave;

	protected override bool ShouldForbidInput => true;

	public override bool CanTransitionTo(EMountRideState target)
	{
		if (target != EMountRideState.LeaveAnim)
		{
			return target == EMountRideState.Idle;
		}
		return true;
	}
}
