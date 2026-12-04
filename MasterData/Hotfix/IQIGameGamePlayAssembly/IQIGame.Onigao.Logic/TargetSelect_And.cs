using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_And : TargetSelect
{
	private readonly List<TargetSelect> _children = new List<TargetSelect>();

	public override ETargetSelectType selectType => ETargetSelectType.And;

	public override bool selectByUnit => true;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (!(customConfig is TargetSelect_And_ConfigData targetSelect_And_ConfigData))
		{
			LogicLog.LogError("And目标选择配置类型错误");
			return;
		}
		if (targetSelect_And_ConfigData.children == null || targetSelect_And_ConfigData.children.Count == 0)
		{
			LogicLog.LogError("And目标选择没有配置子节点");
			return;
		}
		for (int i = 0; i < targetSelect_And_ConfigData.children.Count; i++)
		{
			TargetSelectConfig targetSelectConfig = targetSelect_And_ConfigData.children.get_Item(i);
			if (targetSelectConfig == null)
			{
				LogicLog.LogError($"And目标选择的第[{i}]个子节点配置为空");
				continue;
			}
			TargetSelect targetSelect = TargetSelectFactory.CreateTargetSelect(self, (ETargetSelectType)targetSelectConfig.type, targetSelectConfig, targetSelectConfig.customConfig);
			_children.Add(targetSelect);
			UpdateRange(ref centerRange, targetSelect.centerRange);
			UpdateRange(ref selectRange, targetSelect.selectRange);
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		if (_children.Count == 0)
		{
			targets.Clear();
			return;
		}
		for (int i = 0; i < _children.Count; i++)
		{
			TargetSelect targetSelect = _children.get_Item(i);
			TargetSelectUtil.FilterByRelation(self, targetSelect.targetRelation, targets);
			targetSelect.OnFilter(input, selfPos, targets, collision);
		}
	}

	private static void UpdateRange(ref LFloat range, LFloat childRange)
	{
		if (!(childRange < LFloat.zero) && (range < LFloat.zero || childRange < range))
		{
			range = childRange;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		for (int i = 0; i < _children.Count; i++)
		{
			_children.get_Item(i).Free();
		}
		_children.Clear();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
