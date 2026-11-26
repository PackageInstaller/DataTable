namespace Azur.Gameplay.PlayerModule;

public class WaitingRideState : RideStateBase
{
	public override EMountRideState StateType => EMountRideState.WaitingRide;

	protected override bool ShouldForbidInput => true;

	public override bool CanTransitionTo(EMountRideState target)
	{
		if (target != EMountRideState.RideAnim)
		{
			return target == EMountRideState.Idle;
		}
		return true;
	}
}
