using System.Collections.Generic;
using UnityEngine;

public class MapStarCondition22 : MapStarConditionBase
{
	private int _type = -1;

	private int _markIdOrCardId;

	private int _reqNum;

	private List<int> _unitOfIdDefeat = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		string[] array = param.Split(';');
		_type = int.Parse(array[0]);
		_markIdOrCardId = int.Parse(array[1]);
		_reqNum = int.Parse(array[2]);
		if (_type != 1 && _type != 2)
		{
			Debug.LogError("MapStarCondition22.Init : error ID type " + _type);
		}
		else
		{
			AddEventListener(4, OnUnitDead);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_type = -1;
		_markIdOrCardId = 0;
		_reqNum = 0;
		_unitOfIdDefeat.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == -1)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces)
		{
			BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.casterDynamicId);
			if ((_type != 1 || unitCtrl2.model.markId == _markIdOrCardId) && (_type != 2 || unitCtrl2.model.cardId == _markIdOrCardId))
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
		if (!_unitOfIdDefeat.Contains(item))
		{
			_unitOfIdDefeat.Add(item);
			OnProgress("(" + _unitOfIdDefeat.Count + "/" + (_reqNum + 1) + ")");
			if (_unitOfIdDefeat.Count > _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_unitOfIdDefeat);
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
			_unitOfIdDefeat.Clear();
			_unitOfIdDefeat.AddRange(collection);
			OnProgress("(" + _unitOfIdDefeat.Count + "/" + (_reqNum + 1) + ")");
		}
	}
}
