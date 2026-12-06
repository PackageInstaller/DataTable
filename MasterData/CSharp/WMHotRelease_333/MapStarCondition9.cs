public class MapStarCondition9 : MapStarConditionBase
{
	private int _markId;

	private int _areaId;

	private int _reqRound = -1;

	public override void Init(int order, string param, CallBackInt onCompleted, CallBackInt onNoCompleted, CallBackInt onFailed, CallBackStringInt onProgress)
	{
		base.Init(order, param, onCompleted, onNoCompleted, onFailed, onProgress);
		AddEventListener(3, OnUnitReachGrid);
		string[] array = param.Split(';');
		_markId = int.Parse(array[0]);
		_areaId = int.Parse(array[2]);
		_reqRound = int.Parse(array[1]);
		if (_reqRound != -1)
		{
			AddEventListener(0, OnRoundBegin);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_markId = 0;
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
			if (_markId == unitCtrl.model.markId && byPos.data.groupId != _areaId)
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
