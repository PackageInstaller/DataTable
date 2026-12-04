using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Or : TargetSelect
{
	private readonly List<TargetSelect> _children = new List<TargetSelect>();

	public override ETargetSelectType selectType => ETargetSelectType.Or;

	public override bool selectByUnit => true;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (!(customConfig is TargetSelect_Or_ConfigData targetSelect_Or_ConfigData))
		{
			LogicLog.LogError("Or目标选择配置类型错误");
			return;
		}
		if (targetSelect_Or_ConfigData.children == null || targetSelect_Or_ConfigData.children.Count == 0)
		{
			LogicLog.LogError("Or目标选择没有配置子节点");
			return;
		}
		for (int i = 0; i < targetSelect_Or_ConfigData.children.Count; i++)
		{
			TargetSelectConfig targetSelectConfig = targetSelect_Or_ConfigData.children.get_Item(i);
			if (targetSelectConfig != null)
			{
				TargetSelect targetSelect = TargetSelectFactory.CreateTargetSelect(self, (ETargetSelectType)targetSelectConfig.type, targetSelectConfig, targetSelectConfig.customConfig);
				_children.Add(targetSelect);
				UpdateRange(ref centerRange, targetSelect.centerRange);
				UpdateRange(ref selectRange, targetSelect.selectRange);
			}
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		List<IUnit> list = ListPool<IUnit>.Get();
		list.AddRange(targets);
		targets.Clear();
		HashSet<IUnit> hashSet = HashSetPool<IUnit>.Get();
		for (int i = 0; i < _children.Count; i++)
		{
			TargetSelect targetSelect = _children.get_Item(i);
			List<IUnit> list2 = ListPool<IUnit>.Get();
			list2.AddRange(list);
			TargetSelectUtil.FilterByRelation(self, targetSelect.targetRelation, list2);
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			try
			{
				selectParam.unit = input.unit;
				selectParam.pos = input.pos;
				selectParam.aspect = input.aspect;
				targetSelect.OnFilter(selectParam, selfPos, list2, collision);
			}
			finally
			{
				ClassPool.Put(selectParam);
			}
			foreach (IUnit item in list2)
			{
				hashSet.Add(item);
			}
			ListPool<IUnit>.Put(list2);
		}
		targets.AddRange(hashSet);
		HashSetPool<IUnit>.Put(hashSet);
		ListPool<IUnit>.Put(list);
	}

	private static void UpdateRange(ref LFloat range, LFloat childRange)
	{
		if (!(childRange < LFloat.zero) && (range < LFloat.zero || childRange > range))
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
