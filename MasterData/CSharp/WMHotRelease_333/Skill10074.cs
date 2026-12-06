using System.Collections.Generic;

public class Skill10074 : ActiveSkillCtrl
{
	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		BattleEventSystem.Inst.AddEventListener(50, OnAfterPerformCheck, this);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID != SkillInfo.ID)
		{
			return;
		}
		List<BaseUnitCtrl> skillTargets = skillCheckParam.SkillTargets;
		for (int i = 0; i < skillTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = skillTargets.get_Item(i);
			List<BaseSkillStatus> canDisperseStatus = baseUnitCtrl.BuffContainer.GetCanDisperseStatus(isPositive: false);
			if (canDisperseStatus != null && canDisperseStatus.Count != 0)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performCheckParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
				RawRemoveBuffCommand.CreateAndExcute(performCheckParam.PerformData, baseUnitCtrl, null, canDisperseStatus.get_Item(randomInt).StatusId);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(50, OnAfterPerformCheck, this);
	}
}
