public class SkillStatus521 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(10, OnBattleTurnBegin, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 10);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 10);
	}

	public void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == Target.model.unitForce)
		{
			ActiveSkillCtrl chargeSkill = Target.skillCtrl.GetChargeSkill();
			if (chargeSkill != null)
			{
				ChargePowerData.RawChargePower(battleTurnEvtParam.PerformData, Target, chargeSkill.SkillInfo.ID, _layer);
			}
		}
	}
}
