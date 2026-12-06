using System.Collections.Generic;

public class BattleRoundEndState : BattleBaseState
{
	private bool _toNewRound;

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		_toNewRound = false;
		LogStackManager.LogRound(RoundManager.inst.CurRound, start: false);
		UnitManager.Inst.ClearDeadUnit();
		PerformData performData = BattleDataPool.Inst.GetBattleData<PerformData>();
		RoundEndParam roundEndParam = new RoundEndParam();
		roundEndParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(21, roundEndParam);
		IReadOnlyList<BattlePerformData> performList = performData.GetPerformList();
		if (performList.Count > 0)
		{
			BaseBattleScene.inst.StartCoroutine(BattlePerformState.SpecialPerform(performList, () =>
			{
				performData.Clear();
				BattleDataPool.Inst.ClearBattleData(performData);
				ToNewRound();
			}));
		}
		else
		{
			performData.Clear();
			BattleDataPool.Inst.ClearBattleData(performData);
			ToNewRound();
		}
	}

	private void ToNewRound()
	{
		if (!_toNewRound)
		{
			_toNewRound = true;
			BattleEventTrigger.inst.TriggerEvent(21, null, () =>
			{
				End();
			});
		}
	}

	public override void End()
	{
		GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.ChangeRoundState, null);
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
	}
}
