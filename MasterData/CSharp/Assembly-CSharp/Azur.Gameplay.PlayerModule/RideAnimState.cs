using Azur.Gameplay.Core;

namespace Azur.Gameplay.PlayerModule;

public class RideAnimState : RideStateBase
{
	public override EMountRideState StateType => EMountRideState.RideAnim;

	protected override bool ShouldForbidInput => true;

	public override void OnEnter(MountComponent owner, bool isForced = false)
	{
		base.OnEnter(owner, isForced);
		if (!isForced)
		{
			owner.TriggerPlayerEvent(EPlayerInternalEvent.OnRefreshMainHeroPetActive);
			owner.mountMgr.Dispatch(EMountEvent.EMountRideAniStart, VarList.Get() < owner.playerId);
			owner.SetMountCdTime();
		}
	}

	public override bool CanTransitionTo(EMountRideState target)
	{
		if (target != EMountRideState.Riding)
		{
			return target == EMountRideState.Idle;
		}
		return true;
	}
}
