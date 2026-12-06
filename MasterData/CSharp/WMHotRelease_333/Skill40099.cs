public class Skill40099 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill && battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == 20113)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
			}
			else if (skillCheckParam.SkillInfo.ID == 20122)
			{
				RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, null, _skill.skBase.BuffData.get_Item(2).Id);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(1).Id);
		if (_unit.model.CommandSkill != null && _unit.model.CommandSkill.ID == 20122)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(2).Id);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		if (_unit.model.CommandSkill != null && _unit.model.CommandSkill.ID == 20122)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
