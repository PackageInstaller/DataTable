using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_FanRing : TargetSelect
{
	private LFloat _innerRadius;

	private LFloat _outerRadius;

	private LFloat _angle;

	public override ETargetSelectType selectType => ETargetSelectType.FanRing;

	public override bool selectByUnit => false;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_FanRing_ConfigData targetSelect_FanRing_ConfigData)
		{
			_innerRadius = new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.innerRadius);
			_outerRadius = new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.outerRadius);
			centerRange = new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.centerRange);
			selectRange = centerRange + _outerRadius;
			_angle = new LFloat(isUseRawVal: true, targetSelect_FanRing_ConfigData.angle);
		}
	}

	protected override void OnInitialize(IReadOnlyList<int> tabConfig)
	{
		base.OnInitialize(tabConfig);
		if (tabConfig.Count > 3)
		{
			_innerRadius = new LFloat(isUseRawVal: true, tabConfig.get_Item(0));
			_outerRadius = new LFloat(isUseRawVal: true, tabConfig.get_Item(1));
			centerRange = new LFloat(isUseRawVal: true, tabConfig.get_Item(2));
			selectRange = centerRange + _outerRadius;
			_angle = new LFloat(isUseRawVal: true, tabConfig.get_Item(3));
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		LVector2 pos = input.pos;
		LVector2 vector = pos - selfPos;
		vector = LVector2.ClampMagnitude(vector, centerRange);
		CollisionCheck(position: input.pos = selfPos + vector, prefab: CollisionUtil.GetFanRingPrefab(_innerRadius, _outerRadius, _angle), deg: LMath.AngleIntUp(input.aspect), targets: targets, collision: collision);
	}

	public override void OnReset()
	{
		base.OnReset();
		_innerRadius = LFloat.zero;
		_outerRadius = LFloat.zero;
		_angle = LFloat.zero;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
