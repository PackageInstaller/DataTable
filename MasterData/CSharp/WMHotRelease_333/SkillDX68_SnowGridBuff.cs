public class SkillDX68_SnowGridBuff : BaseSkillStatus, ITrigger
{
	private BaseUnitCtrl _target;

	public SkillDX68_SnowGridBuff(string param, MapGridItemCtrl gridTarget)
	{
		GridTarget = gridTarget;
		StatusId = 10068;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(22, OnLeave, this);
		InitEventListenerInfo(4, OnDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 22);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 22);
		RemoveEventListener(performData, 4);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!(battleReachGridEvtParam.toPos != GridTarget.gridPos))
		{
			CheckEnable(battleReachGridEvtParam.PerformData, GridTarget.curUnit);
		}
	}

	private void OnLeave(int eventId, IParam param)
	{
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
		if (_target != null && GridTarget.curUnit != _target.model)
		{
			StopStayEff(battleUnitLeaveEvtParam.PerformData);
		}
	}

	private void OnDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (_target != null && _target.model.dynamicId == battleUnitDeadEvtParam.victimDynamicId)
		{
			StopStayEff(battleUnitDeadEvtParam.PerformData);
		}
	}

	private void CheckEnable(PerformData performData, BaseUnitModel unitModel)
	{
		if (unitModel != null && !unitModel.ArmyTypes.Contains(ArmyType.Air) && (_target == null || unitModel != _target.model))
		{
			_target = UnitManager.Inst.GetUnitCtrl(unitModel.dynamicId);
			PlayStayEff(performData);
		}
	}

	private void PlayStayEff(PerformData performData)
	{
		RawTriggerCommand.CreateAndExcuteForGrid(performData, GridTarget, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	private void StopStayEff(PerformData performData)
	{
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntValue = _target.model.dynamicId;
		RawTriggerCommand.CreateAndExcuteForGrid(performData, GridTarget, TriggerFrom.Buff, StatusId, 1, battleData, finishOnTrigger: false);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		BlockUnitCtrl block = GridTarget.block;
		BlockUnitView blockUnitView = null;
		if (block != null)
		{
			blockUnitView = block.view as BlockUnitView;
		}
		if (index == 0)
		{
			blockUnitView?.PlayLoopEff();
			return;
		}
		blockUnitView?.StopLoopEff();
		_target = null;
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		BlockUnitCtrl block = GridTarget.block;
		BlockUnitView blockUnitView = null;
		if (block != null)
		{
			blockUnitView = block.view as BlockUnitView;
		}
		if (index == 0)
		{
			blockUnitView?.StopLoopEff();
			return;
		}
		blockUnitView?.PlayLoopEff();
		_target = UnitManager.Inst.GetUnitCtrl(param.IntValue);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
