public class ChangeShotRangeData : BattlePerformData
{
	private int _changeRange;

	private BaseUnitCtrl _unit;

	private int _skillId = -1;

	public void Init(BaseUnitCtrl unit, int changeRange, int skillId)
	{
		_unit = unit;
		_changeRange = changeRange;
		_skillId = skillId;
	}

	public override void PreExcute()
	{
		if (_unit != null && _skillId == -1)
		{
			_unit.model.AttackRangeChange(_changeRange);
		}
		else if (_unit != null)
		{
			ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillId);
			activeSkill.ChangeSkillRange(_changeRange);
		}
	}

	public override void Undo()
	{
		if (_unit != null && _skillId == -1)
		{
			_unit.model.AttackRangeChange(-_changeRange);
		}
		else if (_unit != null)
		{
			ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillId);
			activeSkill.ChangeSkillRange(-_changeRange);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_changeRange = 0;
		_skillId = -1;
	}

	public static void RawChangeShootRange(PerformData performData, BaseUnitCtrl unit, int changeValue, int skillId)
	{
		ChangeShotRangeData battleData = BattleDataPool.Inst.GetBattleData<ChangeShotRangeData>();
		battleData.Init(unit, changeValue, skillId);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
