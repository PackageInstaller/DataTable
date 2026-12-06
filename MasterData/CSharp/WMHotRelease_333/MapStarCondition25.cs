using System.Collections.Generic;

public class MapStarCondition25 : MapStarConditionBase
{
	private int _markId;

	private int _reqRoundAfterEnter;

	private int _unitOfMarkEnterRound = -1;

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		string[] array = param.Split(';');
		_markId = int.Parse(array[0]);
		_reqRoundAfterEnter = int.Parse(array[1]);
		AddEventListener(118, OnRoleEnterPerform);
		AddEventListener(4, OnUnitDead);
		AddEventListener(0, OnRoundBegin);
	}

	public override void Clear()
	{
		base.Clear();
		_markId = 0;
		_reqRoundAfterEnter = 0;
		_unitOfMarkEnterRound = -1;
	}

	public void OnRoleEnterPerform(int id, IParam param)
	{
		BattleRoleEnterEvtPerformParam battleRoleEnterEvtPerformParam = param as BattleRoleEnterEvtPerformParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtPerformParam.DynamicId);
		if (unitCtrl.model.markId == _markId)
		{
			_unitOfMarkEnterRound = RoundManager.inst.CurRound;
		}
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished && _unitOfMarkEnterRound != -1)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.markId == _markId)
			{
				CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	public void OnRoundBegin(int id, IParam param)
	{
		if (!_recordFinished && _unitOfMarkEnterRound != -1)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			int currentRound = battleRoundEvtParam.currentRound;
			int num = _unitOfMarkEnterRound + _reqRoundAfterEnter;
			if (num < currentRound)
			{
				OnFailed();
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			OnCompleted();
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary != null)
		{
			int num = int.Parse(dictionary.get_Item("unitOfMarkEnterRound").ToString());
			if (num != _unitOfMarkEnterRound)
			{
				_unitOfMarkEnterRound = num;
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("unitOfMarkEnterRound", _unitOfMarkEnterRound);
		Dictionary<string, object> data = dictionary;
		_selfRecord.Record(data);
	}
}
