using System.Collections.Generic;

public class BattleFormationState : BattleBaseState
{
	private Dictionary<int, BaseUnitCtrl> _inTempPosUnit = new Dictionary<int, BaseUnitCtrl>();

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		FormationCtrl.inst.SetDragState(enable: false);
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType == BattleStateEventType.OnClickStartBattle)
		{
			End();
		}
	}
}
