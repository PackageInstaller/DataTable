public static class ReadySPGSetupComponent
{
	public static PerformData PrepareSetup(BaseUnitCtrl attacker)
	{
		PerformData performData = new PerformData();
		performData.TryAddPreviewUnit(attacker);
		GridEffectCheck.TriggerGridEffect(attacker, performData);
		BattleWarningCheck.Check(performData, attacker, attacker.model.pos);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return performData;
		}
		SPGSetupData battleData = BattleDataPool.Inst.GetBattleData<SPGSetupData>();
		battleData.Unit = attacker;
		performData.AppendPerform(battleData);
		return performData;
	}

	public static void PrepareSetup(PerformData performParam, BaseUnitCtrl attacker)
	{
		GridEffectCheck.TriggerGridEffect(attacker, performParam);
		if (!DamageCheck.CheckTargetDefeat(performParam, attacker))
		{
			BattleWarningCheck.Check(performParam, attacker, attacker.model.pos);
			if (!attacker.model.IsDead && (int)attacker.model.Hp > 0 && !attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				SPGSetupData battleData = BattleDataPool.Inst.GetBattleData<SPGSetupData>();
				battleData.Unit = attacker;
				performParam.AppendPerform(battleData);
			}
		}
	}
}
