using UnityEngine;

public class MapStarCondition21 : MapStarConditionBase
{
	private int _type = -1;

	private int _markIdOrCardId;

	private int _victimMarkId;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		string[] array = param.Split(';');
		_type = int.Parse(array[0]);
		_markIdOrCardId = int.Parse(array[1]);
		_victimMarkId = int.Parse(array[2]);
		if (_type != 1 && _type != 2)
		{
			Debug.LogError("MapStarCondition21.Init : error ID type " + _type);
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
		_victimMarkId = 0;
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
		if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces && unitCtrl.model.markId == _victimMarkId)
		{
			BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.casterDynamicId);
			if ((_type != 1 || unitCtrl2.model.markId == _markIdOrCardId) && (_type != 2 || unitCtrl2.model.cardId == _markIdOrCardId))
			{
				CreateAndExcuteTriggerCmd(battleUnitDeadEvtParam.PerformData);
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			OnCompleted();
		}
	}
}
