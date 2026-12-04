using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Package : TargetSelect
{
	private List<TargetSelect> _packageSelects = new List<TargetSelect>();

	public override bool selectByUnit => true;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (!(customConfig is TargetSelect_Package_ConfigData targetSelect_Package_ConfigData))
		{
			return;
		}
		foreach (TargetSelect_PackageNode_ConfigData node in targetSelect_Package_ConfigData.nodes)
		{
			TargetSelect item = TargetSelectFactory.CreateTargetSelect(self, node.type, config, node.config);
			_packageSelects.Add(item);
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		foreach (TargetSelect packageSelect in _packageSelects)
		{
			packageSelect.OnFilter(input, selfPos, targets, collision);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		foreach (TargetSelect packageSelect in _packageSelects)
		{
			ClassPool.Put(packageSelect);
		}
		_packageSelects.Clear();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
