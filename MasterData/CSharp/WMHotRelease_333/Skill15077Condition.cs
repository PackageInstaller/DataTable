using System.Collections.Generic;

public class Skill15077Condition : SkillUseCondition
{
	public override SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
		unit.view.SetDefaultIndicatorDir();
		List<GridVector> list = MapGridRange.CalcRange("1;3", 0, unit.model);
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).x += unit.model.pos.x;
			list.get_Item(i).y += unit.model.pos.y;
		}
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(list.get_Item(j));
			if (byPos != null && !byPos.hasUnit && byPos.data.HasEffect(GridEffect.DX01))
			{
				num++;
				break;
			}
		}
		if (num == 0)
		{
			return battleData;
		}
		battleData.CanUse = true;
		battleData.Targets.Add(unit);
		return battleData;
	}
}
