public class MapStarCondition10 : MapStarConditionBase
{
	private int _reqRound = -1;

	private int _areaId;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		AddEventListener(3, OnUnitReachGrid);
		string[] array = param.Split(';');
		_areaId = int.Parse(array[1]);
		if (array[0] != "-1")
		{
			_reqRound = int.Parse(array[0]);
			AddEventListener(0, OnRoundBegin);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_reqRound = -1;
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
			if (unitCtrl.model.unitForce == UnitForcesManager.Inst.playerUnitForces && byPos.data.groupId != _areaId)
			{
				CreateAndExcuteTriggerCmd(battleReachGridEvtParam.PerformData);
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
		if (!_recordFinished)
		{
			OnCompleted();
		}
	}
}
