using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Combo : TargetSelect
{
	public override ETargetSelectType selectType => ETargetSelectType.Combo;

	public override bool selectByUnit => true;

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		IEnumerable<IFormulaObject> units = self.GetUnits(self.teamIndex);
		IFormulaObject rComboTarget = BattleUtil.GetComboTarget(self, units);
		if (rComboTarget != null)
		{
			targets.RemoveAll((IUnit x) => x != rComboTarget);
		}
		else
		{
			targets.Clear();
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
