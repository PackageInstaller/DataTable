public class SkillStatus502 : BaseSkillStatus
{
	private int _addBuffStep = 3;

	private SkillCounter _haveMoveStep;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addBuffStep = int.Parse(_statusInfo.ParamArr[0]);
		_haveMoveStep = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 85);
		AddEventListener(performData, 88);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 85);
		RemoveEventListener(performData, 88);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == Target.model.dynamicId && !battleReachGridEvtParam.isForceChangePos && battleReachGridEvtParam.PerformData != null)
		{
			int value = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			_haveMoveStep.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, value);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == Target.model.dynamicId && CasterId != Target.model.dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			if (_haveMoveStep.GetCounterTimes() >= _addBuffStep)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, UnitManager.Inst.GetUnitCtrl(CasterId), Target, _statusInfo.AppendStatus.get_Item(0));
			}
			_haveMoveStep.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, 0);
		}
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		_haveMoveStep.RawChangeCount(beforeChangeRoundParam.PerformData, isSet: true, 0);
	}
}
