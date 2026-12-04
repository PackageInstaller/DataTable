using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_LastHitSelf : TargetSelect
{
	public override ETargetSelectType selectType => ETargetSelectType.LastHitSelf;

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		int customProperty = self.GetCustomProperty<int>(ECustomProperty.LastHitSelf);
		foreach (IUnit rUnit in self.GetUnits(-1))
		{
			if (rUnit.guid == customProperty)
			{
				targets.RemoveAll((IUnit x) => x != rUnit);
				return;
			}
		}
		targets.Clear();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
