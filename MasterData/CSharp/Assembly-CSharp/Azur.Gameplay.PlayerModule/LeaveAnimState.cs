using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class LeaveAnimState : RideStateBase
{
	public override EMountRideState StateType => EMountRideState.LeaveAnim;

	protected override bool ShouldForbidInput => false;

	public override void OnEnter(MountComponent owner, bool isForced = false)
	{
		base.OnEnter(owner, isForced);
		if (isForced)
		{
			return;
		}
		try
		{
			owner.SetMountCdTime();
			owner.mountMgr.Dispatch(EMountEvent.EMountLeaveAniStart, VarList.Get() < owner.playerId);
			LuaTable table = LuaShitManager.GetTable("L_PlayerManager");
			table.DoAction("sendEvent", "outMount");
			table.DoAction("stopRideMountVoice");
		}
		catch (Exception ex)
		{
			MJLog.LogError("[坐骑] LeaveAnimState.OnEnter 异常，原因见下条", ELogModule.PlayerUnit);
			MJLog.LogException(ex, ELogModule.PlayerUnit);
		}
	}

	public override bool CanTransitionTo(EMountRideState target)
	{
		return target == EMountRideState.Idle;
	}
}
