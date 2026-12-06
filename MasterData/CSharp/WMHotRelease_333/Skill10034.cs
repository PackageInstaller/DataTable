using System.Collections.Generic;

public class Skill10034 : AssaultSkillCtrl
{
	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		RawChangeSkillCDAndChargePower(data);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		base.GetSkillPerform(data, targets, dynamicParam);
		RawChangeSkillCDAndChargePower(data);
	}

	private void RawChangeSkillCDAndChargePower(PerformData data)
	{
		if (_targets.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < _targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = _targets.get_Item(i);
			if (SkillInfo.Lv == 4)
			{
				RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
			}
			if (baseUnitCtrl.model.ActiveSkill.Count != 0)
			{
				SkillInfo skillInfo = baseUnitCtrl.model.ActiveSkill.get_Item(0);
				if (skillInfo.skBase.CDType == SkillCDType.CD)
				{
					int iD = skillInfo.ID;
					ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, baseUnitCtrl, iD, 1);
				}
			}
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
