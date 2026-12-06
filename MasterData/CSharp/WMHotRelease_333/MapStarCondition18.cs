using System.Collections.Generic;

public class MapStarCondition18 : MapStarConditionBase
{
	private int _corpId;

	private int _reqNum;

	private List<int> _defeatUnitOfCorp = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		string[] array = param.Split(';');
		_corpId = int.Parse(array[0]);
		_reqNum = int.Parse(array[1]);
		AddEventListener(4, OnUnitDead);
		AddEventListener(66, OnBattleEnd);
	}

	public override void Clear()
	{
		base.Clear();
		_corpId = 0;
		_reqNum = 0;
		_defeatUnitOfCorp.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.unitForcesData.corpsIndex == _corpId)
			{
				TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
				CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData, battleData);
			}
		}
	}

	public void OnBattleEnd(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
			if (battleEndEvtParam.isVictory && _defeatUnitOfCorp.Count <= _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		int item = param.IntList.get_Item(0);
		if (!_defeatUnitOfCorp.Contains(item))
		{
			_defeatUnitOfCorp.Add(item);
			if (_defeatUnitOfCorp.Count > _reqNum)
			{
				OnFailed();
			}
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary != null)
		{
			_defeatUnitOfCorp.Clear();
			List<int> collection = dictionary.get_Item("defeatUnitOfCorp") as List<int>;
			_defeatUnitOfCorp = new List<int>(collection);
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_defeatUnitOfCorp);
		dictionary.Add("defeatUnitOfCorp", value);
		_selfRecord.Record(dictionary);
	}
}
