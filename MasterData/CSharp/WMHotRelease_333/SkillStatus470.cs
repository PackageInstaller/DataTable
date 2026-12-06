public class SkillStatus470 : BaseSkillStatus
{
	private int _chargeCount = 1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_chargeCount = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(114, OnUnitLossBuff, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 114);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 114);
		if (Target.model.ActiveSkill.Count >= 2)
		{
			SkillInfo skillInfo = Target.model.ActiveSkill.get_Item(1);
			if (skillInfo.skBase.CDType != SkillCDType.CD)
			{
				ChargePowerData.RawChargePower(performData, Target, skillInfo.ID, _chargeCount);
			}
		}
	}

	private void OnUnitLossBuff(int id, IParam param)
	{
		UnitGetOrLossBuffParam unitGetOrLossBuffParam = param as UnitGetOrLossBuffParam;
		if (unitGetOrLossBuffParam.buffId == StatusId && unitGetOrLossBuffParam.unit.model.dynamicId == Target.model.dynamicId && Target.model.ActiveSkill.Count >= 2)
		{
			SkillInfo skillInfo = Target.model.ActiveSkill.get_Item(1);
			if (skillInfo.skBase.CDType != SkillCDType.CD)
			{
				ChargePowerData.RawChargePower(unitGetOrLossBuffParam.PerformData, Target, skillInfo.ID, _chargeCount);
			}
		}
	}
}
