using System.Collections.Generic;

public class Skill10150 : ActiveSkillCtrl
{
	private int _buffId = 475;

	private bool _hadBuff;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_buffId = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		_hadBuff = _unit.BuffContainer.CheckHadBuff(_buffId);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		base.CheckAddBuff(data, targets);
		if (_hadBuff)
		{
			int dynamicId = targets.get_Item(0).model.dynamicId;
			if (data.PreviewUnits.get_Item(dynamicId).ArmorAndHp <= 0)
			{
				ChangeActiveSkillCDData.RawSetActiveSkillReady(data, _unit, SkillInfo.ID);
			}
			_hadBuff = false;
		}
	}

	protected override string GetTimelineName(SkillInfo skillInfo)
	{
		if (!_unit.BuffContainer.CheckHadBuff(_buffId))
		{
			return SkillInfo.skBase.skillPerform;
		}
		return SkillInfo.skBase.skillPerform + "b";
	}
}
