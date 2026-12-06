public class MapStarCondition24 : MapStarConditionBase
{
	private int _groupId;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_groupId = int.Parse(param);
		AddEventListener(4, OnUnitDead);
		AddEventListener(66, OnBattleEnd);
	}

	public override void Clear()
	{
		base.Clear();
		_groupId = 0;
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.counterGroupdId == _groupId)
			{
				CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	public void OnBattleEnd(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
			if (battleEndEvtParam.isVictory)
			{
				OnCompleted();
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			OnFailed();
		}
	}
}
