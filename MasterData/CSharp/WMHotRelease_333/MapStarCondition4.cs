using System.Collections.Generic;

public class MapStarCondition4 : MapStarConditionBase
{
	private ArmyType _armyType = ArmyType.Undefined;

	private int _reqNum = -1;

	private int _reqRound = -1;

	private List<int> _defeatEnemyOfArmyType = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		AddEventListener(4, OnUnitDead);
		string[] array = param.Split(';');
		_armyType = (ArmyType)int.Parse(array[0]);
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
		_armyType = ArmyType.Undefined;
		_reqNum = -1;
		_reqRound = -1;
		_defeatEnemyOfArmyType.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces && unitCtrl.model.ArmyTypes.Contains(_armyType))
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
		if (_reqNum == -1)
		{
			bool flag = false;
			List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
			foreach (BaseUnitCtrl item2 in allAliveEnemy)
			{
				if (item2.model.ArmyTypes.Contains(_armyType))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				OnCompleted();
			}
		}
		else if (!_defeatEnemyOfArmyType.Contains(item))
		{
			_defeatEnemyOfArmyType.Add(item);
			if (_defeatEnemyOfArmyType.Count > _reqNum)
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
			List<int> collection = dictionary.get_Item("defeatEnemyOfArmyType") as List<int>;
			_defeatEnemyOfArmyType.Clear();
			_defeatEnemyOfArmyType.AddRange(collection);
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_defeatEnemyOfArmyType);
		dictionary.Add("defeatEnemyOfArmyType", value);
		_selfRecord.Record(dictionary);
	}
}
