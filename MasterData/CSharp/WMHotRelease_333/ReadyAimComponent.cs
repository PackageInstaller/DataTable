public static class ReadyAimComponent
{
	public static PerformData PrepareAimFinal(PerformData performParam, BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		EnemyAimData battleData = BattleDataPool.Inst.GetBattleData<EnemyAimData>();
		battleData.target = target;
		battleData.attacker = attacker;
		battleData.DataType = PerformDataType.Perform;
		performParam.AppendPerform(battleData);
		return performParam;
	}

	public static PerformData PrepareAim(BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		PerformData performData = new PerformData();
		performData.Attacker = attacker;
		performData.TryAddPreviewUnit(attacker);
		performData.TryAddPreviewUnit(target);
		performData.Targets.Add(target);
		return PrepareAimFinal(performData, attacker, target);
	}

	public static PerformData PrepareAim(PerformData performParam, BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		performParam.Attacker = attacker;
		performParam.TryAddPreviewUnit(attacker);
		performParam.TryAddPreviewUnit(target);
		performParam.Targets.Add(target);
		return PrepareAimFinal(performParam, attacker, target);
	}
}
