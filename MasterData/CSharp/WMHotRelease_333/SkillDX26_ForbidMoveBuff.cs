public class SkillDX26_ForbidMoveBuff : BaseSkillStatus
{
	private BaseUnitCtrl _target;

	private int _roundDuration;

	public SkillDX26_ForbidMoveBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10026;
		GridTarget = gridTarget;
		InitEventListenerInfo(3, OnReach, this);
		InitEventListenerInfo(0, OnRoundBegin, this);
		InitEventListenerInfo(4, OnDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 0);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 4);
	}

	private void SetStatus(PerformData performData, BaseUnitCtrl target)
	{
		RawSetAttributeCommand.CreateAndExcute(performData, -1, target, AttributeType.MoveValue, 0);
	}

	private void ClearStatus(PerformData performData, BaseUnitCtrl target)
	{
		int origin = target.model.GetOrigin(AttributeType.MoveValue);
		RawSetAttributeCommand.CreateAndExcute(performData, -1, target, AttributeType.MoveValue, origin);
	}

	private void OnReach(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.PerformData != null && GridTarget.hasUnit && (_target == null || GridTarget.curUnit != _target.model))
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
			SetStatus(battleReachGridEvtParam.PerformData, unitCtrl);
			_roundDuration = 0;
			_target = unitCtrl;
		}
	}

	private void OnRoundBegin(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (!(_target == null))
		{
			_roundDuration++;
			if (_roundDuration > 1)
			{
				Clear(battleRoundEvtParam.PerformData);
			}
		}
	}

	private void OnDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (_target != null && _target.model.dynamicId == battleUnitDeadEvtParam.victimDynamicId)
		{
			Clear(battleUnitDeadEvtParam.PerformData);
		}
	}

	private void Clear(PerformData performData)
	{
		ClearStatus(performData, _target);
		_roundDuration = 0;
		_target = null;
	}
}
