using System.Collections.Generic;

public class Skill10106 : ActiveSkillCtrl
{
	private int _statusId;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_statusId = SkillInfo.skBase.BuffData.get_Item(0).Id;
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			base.CheckAddBuff(data, targets);
		}
		else
		{
			status.AddDuration(SkillInfo.skBase.BuffData.get_Item(0).Duration);
		}
	}
}
