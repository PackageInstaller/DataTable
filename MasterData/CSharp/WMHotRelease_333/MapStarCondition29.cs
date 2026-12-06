using System.Collections.Generic;

public class MapStarCondition29 : MapStarConditionBase
{
	private int _reqNum;

	private List<int> _retreatEnemies = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_reqNum = int.Parse(param);
		AddEventListener(18, OnUnitRetreat);
		AddEventListener(66, OnBattleEnd);
	}

	public override void Clear()
	{
		base.Clear();
		_reqNum = 0;
		_retreatEnemies.Clear();
	}

	public void OnUnitRetreat(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleUnitRetreatEvtParam battleUnitRetreatEvtParam = param as BattleUnitRetreatEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitRetreatEvtParam.dynamicId);
		if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces && !_retreatEnemies.Contains(battleUnitRetreatEvtParam.dynamicId))
		{
			_retreatEnemies.Add(battleUnitRetreatEvtParam.dynamicId);
			OnProgress("(" + _retreatEnemies.Count + "/" + (_reqNum + 1) + ")");
			if (_retreatEnemies.Count > _reqNum)
			{
				OnFailed();
			}
		}
	}

	public void OnBattleEnd(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
			if (battleEndEvtParam.isVictory && _retreatEnemies.Count <= _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_retreatEnemies);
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
			_retreatEnemies.Clear();
			_retreatEnemies.AddRange(collection);
			OnProgress("(" + _retreatEnemies.Count + "/" + (_reqNum + 1) + ")");
		}
	}
}
