using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Self : TargetSelect
{
	public override ETargetSelectType selectType => ETargetSelectType.Self;

	public override void TrySelect(SelectParam input, LVector2 selfPos, List<IUnit> outTargets, bool selectDead = false, CollisionQuery collision = null)
	{
		outTargets.Add(self);
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		if (targets.Contains(self))
		{
			targets.Clear();
			targets.Add(self);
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
