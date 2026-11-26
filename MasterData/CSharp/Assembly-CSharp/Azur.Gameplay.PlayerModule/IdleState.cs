using Azur.Gameplay.Core;
using Lens.Gameplay.Managers;

namespace Azur.Gameplay.PlayerModule;

public class IdleState : RideStateBase
{
	public override EMountRideState StateType => EMountRideState.Idle;

	protected override bool ShouldForbidInput => false;

	public override void OnEnter(MountComponent owner, bool isForced = false)
	{
		base.OnEnter(owner, isForced);
		if (!isForced)
		{
			owner.mountMgr.Dispatch(EMountEvent.EMountLeaveAniEnd, VarList.Get() < owner.playerId);
			owner.TriggerPlayerEvent(EPlayerInternalEvent.OnRefreshMainHeroPetActive);
			LuaShitManager.GetTable("L_PlayerManager").DoAction("sendEvent", "outMountEnd");
		}
	}

	public override bool CanTransitionTo(EMountRideState target)
	{
		if (target != EMountRideState.WaitingRide)
		{
			return target == EMountRideState.RideAnim;
		}
		return true;
	}
}
