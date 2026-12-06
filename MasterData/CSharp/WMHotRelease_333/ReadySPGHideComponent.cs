public static class ReadySPGHideComponent
{
	public static PerformData PrepareHide(BaseUnitCtrl attacker)
	{
		PerformData performData = new PerformData();
		performData.TryAddPreviewUnit(attacker);
		BattleWarningCheck.Check(performData, attacker, attacker.model.pos);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return performData;
		}
		SPGHideData battleData = BattleDataPool.Inst.GetBattleData<SPGHideData>();
		battleData.Unit = attacker;
		performData.AppendPerform(battleData);
		return performData;
	}

	public static void PrepareHide(PerformData performParam, BaseUnitCtrl attacker)
	{
		BattleWarningCheck.Check(performParam, attacker, attacker.model.pos);
		if (!attacker.model.IsDead && (int)attacker.model.Hp > 0 && !attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			SPGHideData battleData = BattleDataPool.Inst.GetBattleData<SPGHideData>();
			battleData.Unit = attacker;
			performParam.AppendPerform(battleData);
		}
	}
}
