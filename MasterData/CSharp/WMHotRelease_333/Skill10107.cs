using System.Collections.Generic;

public class Skill10107 : ActiveSkillCtrl
{
	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		BaseUnitModel model = targets.get_Item(0).model;
		if (model.IsDead)
		{
			ChargePowerData.RawChargePower(data, _unit, SkillInfo.ID, 2);
		}
	}
}
