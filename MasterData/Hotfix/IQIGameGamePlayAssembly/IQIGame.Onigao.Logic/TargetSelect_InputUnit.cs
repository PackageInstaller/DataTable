using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_InputUnit : TargetSelect
{
	public override ETargetSelectType selectType => ETargetSelectType.InputUnit;

	public override bool selectByUnit => true;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_InputUnit_ConfigData targetSelect_InputUnit_ConfigData)
		{
			selectRange = (centerRange = new LFloat(isUseRawVal: true, targetSelect_InputUnit_ConfigData.range));
		}
	}

	protected override void OnInitialize(IReadOnlyList<int> rTabConfig)
	{
		base.OnInitialize(rTabConfig);
		if (rTabConfig.Count > 0)
		{
			selectRange = (centerRange = new LFloat(isUseRawVal: true, rTabConfig.get_Item(0)));
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		IUnit rTarget = input.unit;
		if (rTarget != null)
		{
			LFloat sqrMagnitude = (selfPos - rTarget.pos).sqrMagnitude;
			if (!rTarget.IsDead() && (targetRelation == ETargetRelation.None || (targetRelation & BattleUtil.CheckRelation(self, rTarget)) != 0))
			{
				targets.RemoveAll((IUnit x) => x != rTarget);
				LFloat lFloat = selectRange + rTarget.radius;
				if (sqrMagnitude <= lFloat * lFloat)
				{
					return;
				}
			}
		}
		targets.Clear();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
