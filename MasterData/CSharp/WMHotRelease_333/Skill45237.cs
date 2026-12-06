public class Skill45237 : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, _skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && (battleUnitActEndAddBuff.Type == PerformProcessType.Idle || battleUnitActEndAddBuff.Type == PerformProcessType.Skill) && (battleUnitActEndAddBuff.Type != PerformProcessType.Skill || (battleUnitActEndAddBuff.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.SkillInfo.ID == 20100)) && _unit.UnitAI is ISPGMode iSPGMode && (battleUnitActEndAddBuff.Type != PerformProcessType.Idle || iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.SetUp) && _cdCtrl.CooldownRound <= 0)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			RawTriggerCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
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
		_cdCtrl.Clear();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
	}
}
