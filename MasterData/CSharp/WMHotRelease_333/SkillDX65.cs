using System.Collections.Generic;

public class SkillDX65 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		string[] array = _effectParam.Split(';');
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		string text = array[0];
		string[] array2 = text.Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			GridVector pos2 = GridVector.FromString(array2[i]);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos2);
			if (byPos.hasUnit)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				list.Add(unitCtrl);
				continue;
			}
			BaseUnitCtrl block = byPos.block;
			if (block != null)
			{
				list.Add(block);
			}
		}
		if (list.Count != 0)
		{
			SkillDX65_UnitForcesChangeBuff skillDX65_UnitForcesChangeBuff = new SkillDX65_UnitForcesChangeBuff(_effectParam, list, _gridCtrl);
			_gridCtrl.BuffContainer.OnlyAddBuff(skillDX65_UnitForcesChangeBuff);
			skillDX65_UnitForcesChangeBuff.Execute(performData);
		}
	}
}
