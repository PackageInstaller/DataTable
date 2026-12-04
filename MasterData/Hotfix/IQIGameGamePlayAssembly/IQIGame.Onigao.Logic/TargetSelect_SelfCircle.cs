using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_SelfCircle : TargetSelect
{
	private LFloat _radius = LFloat.zero;

	public override ETargetSelectType selectType => ETargetSelectType.SelfCircle;

	public override bool selectByUnit => false;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_SelfCircle_ConfigData targetSelect_SelfCircle_ConfigData)
		{
			_radius = new LFloat(isUseRawVal: true, targetSelect_SelfCircle_ConfigData.radius);
			centerRange = LFloat.zero;
			selectRange = _radius;
		}
	}

	protected override void OnInitialize(IReadOnlyList<int> rTabConfig)
	{
		base.OnInitialize(rTabConfig);
		if (rTabConfig.Count > 1)
		{
			_radius = new LFloat(isUseRawVal: true, rTabConfig.get_Item(0));
			centerRange = LFloat.zero;
			selectRange = _radius;
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		CollisionCheck(CollisionUtil.GetCirclePrefab(_radius), selfPos, LFloat.zero, targets, collision);
	}

	public override void OnReset()
	{
		base.OnReset();
		_radius = LFloat.zero;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
