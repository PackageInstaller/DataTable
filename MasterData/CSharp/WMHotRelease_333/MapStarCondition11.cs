public class MapStarCondition11 : MapStarConditionBase
{
	private int _areaId;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		_areaId = int.Parse(param);
		AddEventListener(3, OnUnitReachGrid);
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
		if (battleReachGridEvtParam.isChangePos)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(battleReachGridEvtParam.toPos);
			if (byPos != null && byPos.data.groupId != _areaId)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
				CreateAndExcuteTriggerCmd(battleReachGridEvtParam.PerformData, null, (unitCtrl.model.unitForce != UnitForcesManager.Inst.playerUnitForces) ? 1 : 0);
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (!_recordFinished)
		{
			switch (index)
			{
			case 0:
				OnCompleted();
				break;
			case 1:
				OnFailed();
				break;
			}
		}
	}
}
