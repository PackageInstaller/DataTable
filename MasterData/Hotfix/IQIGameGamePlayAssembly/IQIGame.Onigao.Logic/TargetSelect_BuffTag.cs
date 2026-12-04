using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_BuffTag : TargetSelect
{
	public int tag;

	public override ETargetSelectType selectType => ETargetSelectType.BuffTag;

	public override bool selectByUnit => true;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_BuffTag_ConfigData targetSelect_BuffTag_ConfigData)
		{
			tag = targetSelect_BuffTag_ConfigData.tag;
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		List<IUnit> list = ListPool<IUnit>.Get();
		list.AddRange(targets);
		targets.Clear();
		foreach (IUnit item in list)
		{
			if (item.ContainsBuffTag(tag))
			{
				targets.Add(item);
			}
		}
		ListPool<IUnit>.Put(list);
	}

	public override void OnReset()
	{
		base.OnReset();
		tag = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
