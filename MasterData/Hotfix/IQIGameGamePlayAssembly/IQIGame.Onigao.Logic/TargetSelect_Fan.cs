using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Fan : TargetSelect
{
	public LFloat raduis;

	public LFloat angle;

	public override ETargetSelectType selectType => ETargetSelectType.Fan;

	public override bool selectByUnit => false;

	protected override void OnInitialize(SkillCustomConfig customConfig)
	{
		base.OnInitialize(customConfig);
		if (customConfig is TargetSelect_Fan_ConfigData targetSelect_Fan_ConfigData)
		{
			raduis = new LFloat(isUseRawVal: true, targetSelect_Fan_ConfigData.radius);
			centerRange = new LFloat(isUseRawVal: true, targetSelect_Fan_ConfigData.centerRange);
			selectRange = centerRange + raduis;
			angle = new LFloat(isUseRawVal: true, targetSelect_Fan_ConfigData.angle);
		}
	}

	protected override void OnInitialize(IReadOnlyList<int> rTabConfig)
	{
		base.OnInitialize(rTabConfig);
		if (rTabConfig.Count > 2)
		{
			raduis = new LFloat(isUseRawVal: true, rTabConfig.get_Item(0));
			centerRange = new LFloat(isUseRawVal: true, rTabConfig.get_Item(1));
			selectRange = centerRange + raduis;
			angle = new LFloat(isUseRawVal: true, rTabConfig.get_Item(2));
		}
	}

	public override void OnFilter(SelectParam input, LVector2 selfPos, List<IUnit> targets, CollisionQuery collision = null)
	{
		LVector2 pos = input.pos;
		LVector2 vector = pos - selfPos;
		vector = LVector2.ClampMagnitude(vector, centerRange);
		pos = (input.pos = selfPos + vector);
		LFloat deg = LMath.AngleIntUp(input.aspect);
		CollisionCheck(CollisionUtil.GetFanPrefab(raduis, angle), pos, deg, targets, collision);
	}

	public override void OnReset()
	{
		base.OnReset();
		raduis = default;
		angle = default;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
