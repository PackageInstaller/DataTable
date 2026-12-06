using System.Collections.Generic;

public class BattleCannonAttackPerformState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		CannonAttackEventParam cannonAttackEventParam = param as CannonAttackEventParam;
		List<BaseUnitCtrl> cannons = cannonAttackEventParam.Cannons;
		List<BaseUnitCtrl> targets = cannonAttackEventParam.Targets;
		for (int i = 0; i < targets.Count; i++)
		{
			if (targets.get_Item(i) != null)
			{
			}
		}
		WMTimer.Delay(2f, () =>
		{
			OnAttackEnd();
		});
	}

	public override void End()
	{
		GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.SelectUnitState, null);
		RunType = StateRunType.End;
	}

	private void OnAttackEnd()
	{
		End();
	}
}
