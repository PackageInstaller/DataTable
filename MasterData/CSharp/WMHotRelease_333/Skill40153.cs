public class Skill40153 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int _subRound = 1;

	private int _chargePower = 2;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_subRound = int.Parse(_skill.skBase.SkillParameter[0]);
		_chargePower = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == _unit.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			if (_unit.BuffContainer.CheckHadBuffTag(BuffTag.NegativeTag))
			{
				ChargePowerData.RawChargePower(battleUnitActEndAddBuff.PerformData, _unit, 10118, _chargePower);
				ChangeActiveSkillCDData.RawChangeActiveSkillCD(battleUnitActEndAddBuff.PerformData, _unit, 10117, -_subRound);
			}
		}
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
	}
}
