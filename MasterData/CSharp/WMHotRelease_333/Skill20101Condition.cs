using System.Collections.Generic;

public class Skill20101Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(unit.model, usePos);
		if (unit.UnitAI is EnemyBaseAI { attackTendency: EnemyBaseAI.AttackTendency.Defend })
		{
			battleData.CanUse = false;
			return battleData;
		}
		if (dictionary.Count == 0)
		{
			battleData.Targets.Add(unit);
			battleData.CanUse = true;
		}
		else
		{
			battleData.CanUse = false;
		}
		return battleData;
	}
}
