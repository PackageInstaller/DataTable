public class ChangeCommandSkillData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private int _oldSkillId;

	private int _newSkillId;

	private bool _refreshSkilCD;

	public void Init(BaseUnitCtrl unit, int skillId, bool refreshSkilCD)
	{
		_unit = unit;
		_oldSkillId = _unit.model.CommandSkill.ID;
		_newSkillId = skillId;
		_refreshSkilCD = refreshSkilCD;
	}

	public override void PreExcute()
	{
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, _newSkillId, 0);
		ActiveSkillCtrl activeSkillCtrl = _unit.skillCtrl.CreateActiveSkill(skillInfo);
		activeSkillCtrl.Start(null);
		if (_refreshSkilCD)
		{
			activeSkillCtrl.RefreshSkillCD();
		}
		_unit.model.CommandSkill = skillInfo;
	}

	public override void Undo()
	{
		SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, _oldSkillId, 0);
		ActiveSkillCtrl activeSkillCtrl = _unit.skillCtrl.CreateActiveSkill(skillInfo);
		activeSkillCtrl.Start(null);
		_unit.model.CommandSkill = skillInfo;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_oldSkillId = 0;
		_newSkillId = 0;
		_refreshSkilCD = false;
	}

	public static void RawChangeCommandSkill(PerformData performData, BaseUnitCtrl unit, int skillId, bool refreshSkilCD)
	{
		ChangeCommandSkillData battleData = BattleDataPool.Inst.GetBattleData<ChangeCommandSkillData>();
		battleData.Init(unit, skillId, refreshSkilCD);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
