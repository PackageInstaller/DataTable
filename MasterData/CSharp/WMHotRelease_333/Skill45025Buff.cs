public class Skill45025Buff : PassiveSkillCtrl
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
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.PerformData != null && battleUnitActEndAddBuff.PerformData.PreviewUnits != null && battleUnitActEndAddBuff.PerformData.PreviewUnits.ContainsKey(_unit.model.dynamicId) && (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId || (battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack)))
		{
			float num = battleUnitActEndAddBuff.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.Armor);
			if (num != (float)(int)_unit.model.Armor && num == 0f && (int)_unit.model.Armor > 0)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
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
