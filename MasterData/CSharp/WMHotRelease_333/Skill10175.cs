using System.Collections.Generic;
using UnityEngine;

public class Skill10175 : ActiveSkillCtrl
{
	private int _targetStatusId = 521;

	private int _baseRepairPercent = 15;

	private int _extraRepairPercentPerLayer = 5;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_targetStatusId = int.Parse(skill.skBase.SkillParameter[0]);
		_baseRepairPercent = int.Parse(skill.skBase.SkillParameter[1]);
		_extraRepairPercentPerLayer = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		int num = 0;
		if (_unit.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			num = _unit.BuffContainer.GetStatus(_targetStatusId).GetLayer();
		}
		int num2 = (int)_unit.model.MaxHp + (int)_unit.model.MaxArmor;
		int repairValue = Mathf.FloorToInt((float)(num2 * (_baseRepairPercent + _extraRepairPercentPerLayer * num)) / 100f);
		RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.SkillRecover, repairValue, needTimelineEvent: false);
		foreach (BaseUnitCtrl target in targets)
		{
			int num3 = (int)target.model.MaxHp + (int)target.model.MaxArmor;
			int repairValue2 = Mathf.FloorToInt((float)(num3 * (_baseRepairPercent + _extraRepairPercentPerLayer * num)) / 100f);
			RepairCheck.GetRepairDataWithValue(data, _unit, target, DamageType.SkillRecover, repairValue2, needTimelineEvent: false);
			if (num > 0)
			{
				ActiveSkillCtrl chargeSkill = target.skillCtrl.GetChargeSkill();
				if (chargeSkill != null)
				{
					ChargePowerData.RawChargePower(data, target, chargeSkill.SkillInfo.ID, num);
				}
				StatusData statusData = new StatusData(SkillInfo.skBase.BuffData.get_Item(0));
				statusData.Layer = num;
				RawAddBuffCommand.CreateAndExcute(data, _unit, target, statusData);
			}
		}
		if (num > 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(data, _unit, null, _targetStatusId);
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
