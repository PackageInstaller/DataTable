using System.Collections.Generic;

public class Skill15058Condition : SkillUseCondition
{
	private SkillSearchUnitAroundPos _searchComponent;

	private List<BaseUnitCtrl> _tempTargets = new List<BaseUnitCtrl>();

	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		if (_searchComponent == null)
		{
			_searchComponent = new SkillSearchUnitAroundPos(2, isManhattan: true);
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
			List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
			for (int j = 0; j < list.Count; j++)
			{
				if (list.get_Item(j) != baseUnitCtrl2.model.dynamicId)
				{
					BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(j));
					if (unit.model.IsEnemyForce(unitCtrl.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
					{
						list2.Add(unitCtrl);
					}
				}
			}
			int num3 = unit.model.pos.ManhattanDistanceTo(baseUnitCtrl2.model.pos);
			if (list2.Count > num2)
			{
				_tempTargets = list2;
				baseUnitCtrl = baseUnitCtrl2;
				num = num3;
				num2 = list2.Count;
			}
			else if (list2.Count == num2 && num3 > num)
			{
				_tempTargets = list2;
				baseUnitCtrl = baseUnitCtrl2;
				num = num3;
			}
		}
		if (baseUnitCtrl != null)
		{
			battleData.CanUse = true;
			battleData.Targets.Add(baseUnitCtrl);
			battleData.Targets.AddRange(_tempTargets);
		}
		return battleData;
	}
}
