using System.Collections.Generic;

public class Skill20124Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(unit.model.unitForce, unit.model.dynamicId);
		for (int i = 0; i < allAliveUnitByTypeWithoutSelf.Count; i++)
		{
			if (allAliveUnitByTypeWithoutSelf.get_Item(i).model.BattleGroup == BattleGroup.Qishi)
			{
				battleData.Targets.Add(allAliveUnitByTypeWithoutSelf.get_Item(i));
			}
		}
		battleData.CanUse = battleData.Targets.Count > 0;
		return battleData;
	}
}
