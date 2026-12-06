public class ChangeActiveSkillDisableData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private int _skillId = -1;

	private bool _isDisable;

	public void Init(BaseUnitCtrl unit, int skillId, bool isDisable)
	{
		_unit = unit;
		_skillId = skillId;
		_isDisable = isDisable;
	}

	public override void OnPerform()
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(_skillId);
		if (activeSkill != null)
		{
			if (_isDisable)
			{
				activeSkill.InActive();
			}
			else
			{
				activeSkill.Active();
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_skillId = -1;
	}

	public static void RawChangeActiveSkillDisable(PerformData performData, BaseUnitCtrl unit, int skillId, bool isDisable)
	{
		ChangeActiveSkillDisableData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillDisableData>();
		battleData.Init(unit, skillId, isDisable);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
