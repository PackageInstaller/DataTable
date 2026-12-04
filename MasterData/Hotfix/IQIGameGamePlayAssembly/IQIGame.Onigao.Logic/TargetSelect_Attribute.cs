using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Attribute : TargetSelect
{
	private int _count;

	private EAttributeType _attributeType;

	private bool _isMax;

	private Comparison<IUnit> _comparison;

	public override ETargetSelectType selectType => ETargetSelectType.Attribute;

	public override bool selectByUnit => true;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_Attribute_ConfigData targetSelect_Attribute_ConfigData)
		{
			_count = targetSelect_Attribute_ConfigData.count;
			_attributeType = targetSelect_Attribute_ConfigData.attributeType;
			_isMax = targetSelect_Attribute_ConfigData.isMax;
			_comparison = (IUnit x, IUnit y) =>
			{
				LFloat lFloat = x.GetAttr()?.Get(_attributeType) ?? LFloat.zero;
				LFloat other = y.GetAttr()?.Get(_attributeType) ?? LFloat.zero;
				return ((!_isMax) ? 1 : (-1)) * lFloat.CompareTo(other);
			};
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		List<IUnit> list = ListPool<IUnit>.Get();
		list.AddRange(targets);
		targets.Clear();
		if (list.Count > 0)
		{
			list.Sort(_comparison);
			for (int i = 0; i < list.Count && i < _count; i++)
			{
				targets.Add(list.get_Item(i));
			}
		}
		ListPool<IUnit>.Put(list);
	}

	public override void OnReset()
	{
		base.OnReset();
		_count = 0;
		_attributeType = EAttributeType.Min;
		_comparison = null;
		_isMax = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
