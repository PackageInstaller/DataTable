using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_RandomUnit : TargetSelect
{
	public int num;

	public bool repeat;

	public override ETargetSelectType selectType => ETargetSelectType.RandomUnit;

	public override bool selectByUnit => false;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_RandomUnit_ConfigData targetSelect_RandomUnit_ConfigData)
		{
			num = targetSelect_RandomUnit_ConfigData.num;
			repeat = targetSelect_RandomUnit_ConfigData.repeat;
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		List<IUnit> list = ListPool<IUnit>.Get();
		list.AddRange(targets);
		targets.Clear();
		if (list.Count > 0)
		{
			for (int i = 0; i < num; i++)
			{
				int count = list.Count;
				if (count <= 0)
				{
					break;
				}
				int index = self.GetBattleRandom().Range(0, count);
				targets.Add(list.get_Item(index));
				if (!repeat)
				{
					list.RemoveAt(index);
				}
			}
		}
		ListPool<IUnit>.Put(list);
	}

	public override void OnReset()
	{
		base.OnReset();
		num = 0;
		repeat = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
