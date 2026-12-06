using System.Collections.Generic;

public class MapStarCondition6 : MapStarConditionBase
{
	private int _reqNum;

	private int _reqRound = -1;

	private List<int> _defeatEnemyList = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		AddEventListener(4, OnUnitDead);
		string[] array = param.Split(';');
		_reqNum = int.Parse(array[0]);
		if (array.Length >= 2 && array[1] != "-1")
		{
			_reqRound = int.Parse(array[1]);
			AddEventListener(0, OnRoundBegin);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_reqNum = 0;
		_reqRound = -1;
		_defeatEnemyList.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces && !unitCtrl.model.isBlock)
			{
				TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
				CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData, battleData);
			}
		}
	}

	public void OnRoundBegin(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			int currentRound = battleRoundEvtParam.currentRound;
			if (_reqRound < currentRound)
			{
				OnFailed();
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
		if (!_defeatEnemyList.Contains(item))
		{
			_defeatEnemyList.Add(item);
			OnProgress("(" + _defeatEnemyList.Count + "/" + (_reqNum + 1) + ")");
			if (_defeatEnemyList.Count > _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_defeatEnemyList);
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
			_defeatEnemyList.Clear();
			_defeatEnemyList.AddRange(collection);
			OnProgress("(" + _defeatEnemyList.Count + "/" + (_reqNum + 1) + ")");
		}
	}
}
