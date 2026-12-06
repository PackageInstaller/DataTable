using System.Collections.Generic;

public class MapStarCondition34 : MapStarConditionBase
{
	private int _cardId;

	private int _reqNum;

	private int _reqRound = -1;

	private List<int> _defeatEnemies = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		AddEventListener(4, OnUnitDead);
		string[] array = param.Split(';');
		_cardId = int.Parse(array[0]);
		_reqNum = int.Parse(array[1]);
		if (array.Length >= 3 && array[2] != "-1")
		{
			_reqRound = int.Parse(array[2]);
			AddEventListener(0, OnRoundBegin);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_cardId = 0;
		_reqNum = 0;
		_reqRound = -1;
		_defeatEnemies.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces && !unitCtrl.model.isBlock)
		{
			BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.casterDynamicId);
			if (!(unitCtrl2 == null) && unitCtrl2.model.cardId == _cardId)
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
		if (!_defeatEnemies.Contains(item))
		{
			_defeatEnemies.Add(item);
			OnProgress("(" + _defeatEnemies.Count + "/" + (_reqNum + 1) + ")");
			if (_defeatEnemies.Count > _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_defeatEnemies);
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
			_defeatEnemies.Clear();
			_defeatEnemies.AddRange(collection);
			OnProgress("(" + _defeatEnemies.Count + "/" + (_reqNum + 1) + ")");
		}
	}
}
