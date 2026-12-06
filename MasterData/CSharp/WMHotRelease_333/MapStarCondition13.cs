public class MapStarCondition13 : MapStarConditionBase
{
	private int _areaId;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_areaId = int.Parse(param);
		AddEventListener(3, OnUnitReachGrid);
		AddEventListener(66, OnBattleEnd);
	}

	public override void Clear()
	{
		base.Clear();
		_areaId = 0;
	}

	public void OnUnitReachGrid(int id, IParam param)
	{
		if (_recordFinished)
		{
			return;
		}
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!battleReachGridEvtParam.isChangePos)
		{
			return;
		}
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(battleReachGridEvtParam.toPos);
		if (byPos != null)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
			if (unitCtrl.model.unitForce == UnitForcesManager.Inst.enemyUnitForces && byPos.data.groupId != _areaId)
			{
				CreateAndExcuteTriggerCmd(battleReachGridEvtParam.PerformData);
			}
		}
	}

	public void OnBattleEnd(int id, IParam param)
	{
		if (!_recordFinished)
		{
			BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
			if (battleEndEvtParam.isVictory)
			{
				OnCompleted();
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			OnFailed();
		}
	}
}
