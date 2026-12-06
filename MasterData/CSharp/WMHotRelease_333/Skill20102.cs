using System.Collections.Generic;

public class Skill20102 : ActiveSkillCtrl
{
	private IndicatorDir _dir = IndicatorDir.None;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		_dir = dynamicParam.SkillDir;
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		List<StatusData> buffData = SkillInfo.skBase.BuffData;
		for (int i = 0; i < buffData.Count; i++)
		{
			StatusData statusData = buffData.get_Item(i);
			statusData.IndicatorDir = _dir;
		}
		base.CheckAddBuff(data, targets);
		for (int j = 0; j < buffData.Count; j++)
		{
			StatusData statusData2 = buffData.get_Item(j);
			statusData2.IndicatorDir = IndicatorDir.None;
		}
		_dir = IndicatorDir.None;
	}
}
