public class MapStarCondition17 : MapStarConditionBase
{
	private int _reqNum;

	private int _enterBattlePlayerUnitCount;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_reqNum = int.Parse(param);
		AddEventListener(0, OnRoundBegin);
		AddEventListener(4, OnUnitDead);
		AddEventListener(66, OnBattleEnd);
	}

	public override void Clear()
	{
		base.Clear();
		_reqNum = 0;
		_enterBattlePlayerUnitCount = 0;
	}

	public void OnRoundBegin(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			int currentRound = battleRoundEvtParam.currentRound;
			if (currentRound <= 1)
			{
				_enterBattlePlayerUnitCount = UnitManager.Inst.GetEnterCount();
			}
		}
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.unitForce == UnitForcesManager.Inst.playerUnitForces && !unitCtrl.model.isFromMap && !unitCtrl.model.IsSummoned && !unitCtrl.model.isBlock)
			{
				CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	public void OnBattleEnd(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (battleEndEvtParam.isVictory)
		{
			int playerAliveCountNotFromMapAndSummoned = UnitManager.Inst.GetPlayerAliveCountNotFromMapAndSummoned();
			int num = _enterBattlePlayerUnitCount - playerAliveCountNotFromMapAndSummoned;
			if (num <= _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			int playerAliveCountNotFromMapAndSummoned = UnitManager.Inst.GetPlayerAliveCountNotFromMapAndSummoned();
			int num = _enterBattlePlayerUnitCount - playerAliveCountNotFromMapAndSummoned;
			if (num > _reqNum)
			{
				OnFailed();
			}
		}
	}
}
