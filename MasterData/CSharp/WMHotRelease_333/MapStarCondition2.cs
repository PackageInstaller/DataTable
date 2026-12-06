using System.Collections.Generic;

public class MapStarCondition2 : MapStarConditionBase
{
	private int _cardId;

	private int _reqNum = -1;

	private int _reqRound = -1;

	private List<int> _defeatEnemyOfCardId = new List<int>();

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
		_reqNum = -1;
		_reqRound = -1;
		_defeatEnemyOfCardId.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces && unitCtrl.model.cardId == _cardId)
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
		if (_reqNum == -1)
		{
			bool flag = false;
			List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
			foreach (BaseUnitCtrl item2 in allAliveEnemy)
			{
				if (item2.model.cardId == _cardId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				OnCompleted();
			}
			return;
		}
		int item = param.IntList.get_Item(0);
		if (!_defeatEnemyOfCardId.Contains(item))
		{
			_defeatEnemyOfCardId.Add(item);
			if (_defeatEnemyOfCardId.Count > _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary != null)
		{
			List<int> collection = dictionary.get_Item("defeatEnemyOfCardId") as List<int>;
			_defeatEnemyOfCardId.Clear();
			_defeatEnemyOfCardId.AddRange(collection);
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_defeatEnemyOfCardId);
		dictionary.Add("defeatEnemyOfCardId", value);
		_selfRecord.Record(dictionary);
	}
}
