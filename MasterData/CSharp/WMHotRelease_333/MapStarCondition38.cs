using System.Collections.Generic;

public class MapStarCondition38 : MapStarConditionBase
{
	private int _reqRound;

	private int _reqNum;

	private int _limitType;

	private List<int> _limitParamList = new List<int>();

	private Dictionary<int, List<int>> _defeatEnemyPerRound = new Dictionary<int, List<int>>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		string[] array = param.Split(';');
		_reqRound = int.Parse(array[0]);
		_reqNum = int.Parse(array[1]);
		if (array.Length > 2)
		{
			_limitType = int.Parse(array[2]);
			string[] array2 = array[3].Split(',');
			string[] array3 = array2;
			foreach (string s in array3)
			{
				_limitParamList.Add(int.Parse(s));
			}
		}
		AddEventListener(4, OnUnitDead);
	}

	public override void Clear()
	{
		base.Clear();
		_reqRound = 0;
		_reqNum = 0;
		_limitType = 0;
		_limitParamList.Clear();
		_defeatEnemyPerRound.Clear();
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.unitForce != UnitForcesManager.Inst.enemyUnitForces || unitCtrl.model.isBlock)
		{
			return;
		}
		bool flag = false;
		switch (_limitType)
		{
		case 1:
			foreach (int limitParam in _limitParamList)
			{
				if (!unitCtrl.model.ArmyTypes.Contains((ArmyType)limitParam))
				{
					continue;
				}
				flag = true;
				break;
			}
			break;
		case 2:
			if (_limitParamList.Contains((int)unitCtrl.model.ArmySoldier))
			{
				flag = true;
			}
			break;
		case 3:
			if (_limitParamList.Contains(unitCtrl.model.markId))
			{
				flag = true;
			}
			break;
		case 4:
			if (_limitParamList.Contains(unitCtrl.model.cardId))
			{
				flag = true;
			}
			break;
		default:
			flag = true;
			break;
		}
		if (flag)
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
			CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData, battleData);
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		int curRound = RoundManager.inst.CurRound;
		int item = param.IntList.get_Item(0);
		if (_defeatEnemyPerRound.ContainsKey(curRound))
		{
			if (_defeatEnemyPerRound.get_Item(curRound).Contains(item))
			{
				return;
			}
			_defeatEnemyPerRound.get_Item(curRound).Add(item);
		}
		else
		{
			_defeatEnemyPerRound.set_Item(curRound, new List<int> { item });
		}
		int num = CalcDefeatNum();
		OnProgress("(" + num + "/" + _reqNum + ")");
		if (num >= _reqNum)
		{
			OnCompleted();
		}
	}

	private int CalcDefeatNum()
	{
		int curRound = RoundManager.inst.CurRound;
		int num = curRound - _reqRound + 1;
		int num2 = 0;
		for (int i = num; i <= curRound; i++)
		{
			if (i > 0 && _defeatEnemyPerRound.ContainsKey(i))
			{
				num2 += _defeatEnemyPerRound.get_Item(i).Count;
			}
		}
		return num2;
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<int, List<int>> item in _defeatEnemyPerRound)
		{
			List<int> list = new List<int>();
			list.AddRange(item.Value);
			dictionary.set_Item(item.Key.ToString(), (object)list);
		}
		_selfRecord.Record(dictionary);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary == null)
		{
			return;
		}
		_defeatEnemyPerRound.Clear();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			List<int> collection = item.Value as List<int>;
			_defeatEnemyPerRound.set_Item(int.Parse(item.Key), new List<int>(collection));
		}
		int num = CalcDefeatNum();
		OnProgress("(" + num + "/" + _reqNum + ")");
	}
}
