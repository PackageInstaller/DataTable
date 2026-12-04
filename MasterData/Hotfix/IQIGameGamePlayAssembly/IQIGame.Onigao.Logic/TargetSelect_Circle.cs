using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Circle : TargetSelect
{
	private LFloat _radius = LFloat.zero;

	public override ETargetSelectType selectType => ETargetSelectType.Circle;

	public override bool selectByUnit => false;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_Circle_ConfigData targetSelect_Circle_ConfigData)
		{
			_radius = new LFloat(isUseRawVal: true, targetSelect_Circle_ConfigData.radius);
			centerRange = new LFloat(isUseRawVal: true, targetSelect_Circle_ConfigData.centerRange);
			selectRange = centerRange + _radius;
		}
	}

	protected override void OnInitialize(IReadOnlyList<int> rTabConfig)
	{
		base.OnInitialize(rTabConfig);
		if (rTabConfig.Count > 1)
		{
			_radius = new LFloat(isUseRawVal: true, rTabConfig.get_Item(0));
			centerRange = new LFloat(isUseRawVal: true, rTabConfig.get_Item(1));
			selectRange = centerRange + _radius;
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		LVector2 pos = input.pos;
		LVector2 vector = pos - selfPos;
		vector = LVector2.ClampMagnitude(vector, centerRange);
		CollisionCheck(position: input.pos = selfPos + vector, prefab: CollisionUtil.GetCirclePrefab(_radius), deg: LFloat.zero, targets: targets, collision: collision);
		if (config?.customConfig is TargetSelect_Circle_ConfigData { excludeInputUnit: not false } && input.unit != null)
		{
			targets.Remove(input.unit);
		}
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
