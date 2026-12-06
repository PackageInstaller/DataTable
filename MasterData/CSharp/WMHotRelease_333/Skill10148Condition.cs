public class Skill10148Condition : SkillUseCondition
{
	private int _statusId = 470;

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		BaseSkillStatus status = unit.BuffContainer.GetStatus(_statusId);
		battleData.CanUse = status != null && status.GetLayer() > 0;
		return battleData;
	}
}
