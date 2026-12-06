using System.Collections.Generic;

public class MapStarCondition30 : MapStarConditionBase
{
	private int _reqNum;

	private List<int> _retreatPlayerUnits = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_reqNum = int.Parse(param);
		AddEventListener(18, OnUnitRetreat);
	}

	public override void Clear()
	{
		base.Clear();
		_reqNum = 0;
		_retreatPlayerUnits.Clear();
	}

	public void OnUnitRetreat(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleUnitRetreatEvtParam battleUnitRetreatEvtParam = param as BattleUnitRetreatEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitRetreatEvtParam.dynamicId);
		if (unitCtrl.model.unitForce == UnitForcesManager.Inst.playerUnitForces && !_retreatPlayerUnits.Contains(battleUnitRetreatEvtParam.dynamicId))
		{
			_retreatPlayerUnits.Add(battleUnitRetreatEvtParam.dynamicId);
			OnProgress("(" + _retreatPlayerUnits.Count + "/" + (_reqNum + 1) + ")");
			if (_retreatPlayerUnits.Count > _reqNum)
			{
				OnCompleted();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<int> value = new List<int>(_retreatPlayerUnits);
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
			_retreatPlayerUnits.Clear();
			_retreatPlayerUnits.AddRange(collection);
			OnProgress("(" + _retreatPlayerUnits.Count + "/" + (_reqNum + 1) + ")");
		}
	}
}
