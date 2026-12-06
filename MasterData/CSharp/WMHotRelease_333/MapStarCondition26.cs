using System.Collections.Generic;

public class MapStarCondition26 : MapStarConditionBase
{
	private int _markId;

	private int _reqNum;

	private List<int> _defeatUnitOfMarkId = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		string[] array = param.Split(';');
		_markId = int.Parse(array[0]);
		_reqNum = int.Parse(array[1]);
		AddEventListener(4, OnUnitDead);
	}

	public override void Clear()
	{
		base.Clear();
		_markId = 0;
		_reqNum = 0;
		_defeatUnitOfMarkId.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.markId == _markId)
			{
				TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
				CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData, battleData);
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
		if (!_defeatUnitOfMarkId.Contains(item))
		{
			_defeatUnitOfMarkId.Add(item);
			OnProgress("(" + _defeatUnitOfMarkId.Count + "/" + (_reqNum + 1) + ")");
			if (_defeatUnitOfMarkId.Count > _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_defeatUnitOfMarkId);
		dictionary.set_Item("record", (object)value);
		_selfRecord.Record(dictionary);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary != null)
		{
			List<int> collection = dictionary.get_Item("record") as List<int>;
			_defeatUnitOfMarkId.Clear();
			_defeatUnitOfMarkId.AddRange(collection);
			OnProgress("(" + _defeatUnitOfMarkId.Count + "/" + (_reqNum + 1) + ")");
		}
	}
}
