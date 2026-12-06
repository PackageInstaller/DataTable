public class Skill40020Buff : PassiveSkillCtrl
{
	private int _skillID = 20094;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(40, OnDodgeEnd, this);
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(3));
		_skillEventListener.RawAddListener(performData, 40);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnDodgeEnd(int id, IParam param)
	{
		TwoIntNumberEvtParam twoIntNumberEvtParam = param as TwoIntNumberEvtParam;
		if (twoIntNumberEvtParam.param1 == _unit.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(twoIntNumberEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _dynamicId && performCheckParam.Type == PerformProcessType.Skill && performCheckParam.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.Attacker.model.dynamicId == _dynamicId && (_skillID == -1 || skillCheckParam.SkillInfo.ID == _skillID))
		{
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 40);
		_skillEventListener.RawRemoveListener(performData, 50);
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
	}
}
