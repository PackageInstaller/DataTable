using System.Collections.Generic;

public class SkillUseCondition
{
	public virtual SkillUseData CheckUse(BaseUnitCtrl unit, SkillInfo skill, GridVector usePos, bool canMove = false)
	{
		return BattleDataPool.Inst.GetBattleData<SkillUseData>();
	}

	protected List<IndicatorDir> GetDirs(BaseUnitCtrl unit)
	{
		List<IndicatorDir> list = new List<IndicatorDir>();
		if (unit.model.faceTo == FaceTo.Right)
		{
			list.Add(IndicatorDir.Right);
			list.Add(IndicatorDir.Left);
		}
		else
		{
			list.Add(IndicatorDir.Left);
			list.Add(IndicatorDir.Right);
		}
		list.Add(IndicatorDir.Top);
		list.Add(IndicatorDir.Bottom);
		return list;
	}
}
