using UnityEngine;

public class SkillStatus347 : BaseSkillStatus
{
	private int _subDefense;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(statusInfo.ParamArr[0]);
		_subDefense = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * num) * 0.01f) * -1;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		if (Target.model.TacticsSkill != null)
		{
			for (int i = 0; i < Target.model.TacticsSkill.Count; i++)
			{
				int iD = Target.model.TacticsSkill.get_Item(i).ID;
				PassiveSkillCtrl passiveSkill = Target.skillCtrl.GetPassiveSkill(iD);
				passiveSkill.Pause(performData);
			}
		}
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, _subDefense);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		if (Target.model.TacticsSkill != null)
		{
			for (int i = 0; i < Target.model.TacticsSkill.Count; i++)
			{
				int iD = Target.model.TacticsSkill.get_Item(i).ID;
				PassiveSkillCtrl passiveSkill = Target.skillCtrl.GetPassiveSkill(iD);
				passiveSkill.Continue(performData);
			}
		}
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, _subDefense);
	}
}
