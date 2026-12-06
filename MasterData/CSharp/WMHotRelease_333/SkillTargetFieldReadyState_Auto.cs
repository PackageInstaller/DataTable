using System.Collections.Generic;

public class SkillTargetFieldReadyState_Auto : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		List<GridVector> redPos = SkillIndicator.GetSkillRange(unit.model, skill.skBase, usePos).GetRedPos(usePos);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		for (int i = 0; i < redPos.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(redPos.get_Item(i));
			if (byPos != null && byPos.hasUnit && !byPos.hasDeadUnit)
			{
				list.Add(UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId));
			}
		}
		list = SkillTargetsHelper.FilterOutArmiesInConfig(unit.model, list, skill.skBase.SkillTargets);
		BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(unit.model, list);
		if (minArmorAndMinHPAndMinDisTarget != null)
		{
			GridVector pos = minArmorAndMinHPAndMinDisTarget.model.pos;
			if (minArmorAndMinHPAndMinDisTarget.model.dynamicId != unit.model.dynamicId)
			{
				unit.view.FaceToTarget(pos);
			}
			IndicatorDir dir = ((unit.model.faceTo != FaceTo.Right) ? IndicatorDir.Left : IndicatorDir.Right);
			unit.model.ChangeIndicatorDir(dir);
			List<GridVector> ranges = MapGridRange.CalcRange(skill.skBase.SkillReadyStateParam);
			List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(unit.model, skill.skBase, ranges, pos, isNeedTarget: false);
			if (!skillTargets.Contains(minArmorAndMinHPAndMinDisTarget))
			{
				skillTargets.Add(minArmorAndMinHPAndMinDisTarget);
			}
			battleData.Targets.AddRange(skillTargets);
			battleData.CanUse = true;
			battleData.HitPos = pos;
		}
		return battleData;
	}
}
