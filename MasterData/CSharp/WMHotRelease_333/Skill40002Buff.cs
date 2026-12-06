public class Skill40002Buff : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private SkillFlag _triggerFlag;

	private int _triggerLayer = 4;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_triggerLayer = int.Parse(skill.skBase.SkillParameter[0]);
		_triggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(73, OnBeforeChangeTurn, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 73);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnAfterPerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			int buffLayer = GetBuffLayer();
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			int buffLayer2 = GetBuffLayer();
			if (buffLayer < _triggerLayer && buffLayer2 >= _triggerLayer)
			{
				AddAttackRange(performCheckParam.PerformData);
			}
		}
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == _unit.model.unitForce && GetBuffLayer() >= _triggerLayer)
		{
			AddAttackRange(battleTurnEvtParam.PerformData);
		}
	}

	private void OnBeforeChangeTurn(int id, IParam param)
	{
		BeforeChangeTurnParam beforeChangeTurnParam = param as BeforeChangeTurnParam;
		if (RoundManager.inst.CurCorpsTurn.forces == _unit.model.unitForce && GetBuffLayer() >= _triggerLayer)
		{
			RevertAttackRange(beforeChangeTurnParam.PerformData);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusEndParam.StatusId);
			if (onStatusEndParam.StatusId == 21 && _triggerFlag.GetFlag())
			{
				RevertAttackRange(onStatusEndParam.PerformData);
			}
		}
	}

	private void AddAttackRange(PerformData data)
	{
		ChangeShotRangeData.RawChangeShootRange(data, _unit, 1, -1);
		ChangeShotRangeData.RawChangeShootRange(data, _unit, 1, 10001);
		_triggerFlag.RawSetFlag(data, value: true);
	}

	private void RevertAttackRange(PerformData data)
	{
		ChangeShotRangeData.RawChangeShootRange(data, _unit, -1, -1);
		ChangeShotRangeData.RawChangeShootRange(data, _unit, -1, 10001);
		_triggerFlag.RawSetFlag(data, value: false);
	}

	private int GetBuffLayer()
	{
		return _unit.BuffContainer.GetStatus(21)?.GetLayer() ?? 0;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 50);
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 73);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_triggerFlag.Clear();
	}
}
