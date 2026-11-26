using Azur.Gameplay.Core;
using Lens.Gameplay.Managers;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class RidingState : RideStateBase
{
	public override EMountRideState StateType => EMountRideState.Riding;

	protected override bool ShouldForbidInput => false;

	public override void OnEnter(MountComponent owner, bool isForced = false)
	{
		base.OnEnter(owner, isForced);
		if (!isForced)
		{
			owner.TriggerPlayerEvent(EPlayerInternalEvent.OnRefreshMainHeroPetActive);
			owner.mountMgr.Dispatch(EMountEvent.EMountRideAniEnd, VarList.Get() < owner.playerId);
			LuaTable table = LuaShitManager.GetTable("L_PlayerManager");
			table.DoAction("sendEvent", "playMount");
			table.DoAction("startRideMountVoice", owner.mountData.mountGuid);
		}
	}

	public override bool CanTransitionTo(EMountRideState target)
	{
		if (target != EMountRideState.WaitingRide && target != EMountRideState.WaitingLeave && target != EMountRideState.LeaveAnim)
		{
			return target == EMountRideState.Idle;
		}
		return true;
	}
}
