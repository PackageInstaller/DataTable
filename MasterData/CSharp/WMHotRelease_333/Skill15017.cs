using System.Collections.Generic;

public class Skill15017 : ActiveSkillCtrl
{
	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (baseUnitCtrl.model.IsDead)
		{
			return;
		}
		List<BaseSkillStatus> canDisperseStatus = baseUnitCtrl.BuffContainer.GetCanDisperseStatus(isPositive: true);
		if (canDisperseStatus.Count != 0)
		{
			if (canDisperseStatus.Count == 1)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, canDisperseStatus.get_Item(0).StatusId);
				return;
			}
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, canDisperseStatus.get_Item(randomInt).StatusId);
		}
	}
}
