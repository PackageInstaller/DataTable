using System.Collections.Generic;

public class Skill15031Condition : SkillUseCondition
{
	private SkillSearchUnitAroundPos _searchComponent;

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		if (_searchComponent == null)
		{
			_searchComponent = new SkillSearchUnitAroundPos(3, isManhattan: true);
		}
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.view.SetDefaultIndicatorDir();
		List<BaseUnitCtrl> skillTargetsForEnemy = SkillTargetsHelper.GetSkillTargetsForEnemy(unit.model, skill.skBase, usePos, skill.skBase.IsNeedTarget);
		BaseUnitCtrl baseUnitCtrl = null;
		int num = 0;
		int num2 = -1;
		for (int i = 0; i < skillTargetsForEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = skillTargetsForEnemy.get_Item(i);
			List<int> list = _searchComponent.OnSearch(baseUnitCtrl2.model.pos);
			int num3 = unit.model.pos.ManhattanDistanceTo(baseUnitCtrl2.model.pos);
			if (list.Count > num2)
			{
				baseUnitCtrl = baseUnitCtrl2;
				num2 = list.Count;
				num = num3;
			}
			else if (list.Count == num2 && num3 > num)
			{
				baseUnitCtrl = baseUnitCtrl2;
				num = num3;
			}
		}
		if (baseUnitCtrl != null)
		{
			battleData.CanUse = true;
			battleData.Targets.Add(baseUnitCtrl);
		}
		return battleData;
	}
}
