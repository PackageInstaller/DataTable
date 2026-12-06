public class ReadyRepairComponent
{
	public static PerformData PrepareRepair(BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		PerformData performData = new PerformData();
		performData.Attacker = attacker;
		performData.Targets.Add(target);
		performData.TryAddPreviewUnit(attacker);
		performData.TryAddPreviewUnit(target);
		GridEffectCheck.TriggerGridEffect(attacker, performData);
		if (DamageCheck.CheckTargetDefeat(performData, attacker))
		{
			return performData;
		}
		BattleWarningCheck.Check(performData, attacker, attacker.model.pos);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return performData;
		}
		TriggerRepair(performData, attacker, PerformProcessType.Reapir, attacker, target, DamageType.NormalRecover);
		return performData;
	}

	public static void PrepareRepair(PerformData performParam, BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		performParam.Attacker = attacker;
		performParam.Targets.Add(target);
		if (!performParam.PreviewUnits.ContainsKey(target.model.dynamicId))
		{
			performParam.TryAddPreviewUnit(target);
		}
		BattleWarningCheck.Check(performParam, attacker, attacker.model.pos);
		if (!attacker.model.IsDead && (int)attacker.model.Hp > 0 && !attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			TriggerRepair(performParam, attacker, PerformProcessType.Reapir, attacker, target, DamageType.NormalRecover);
		}
	}

	private static void TriggerRepair(PerformData performParam, BaseUnitCtrl processAttacker, PerformProcessType processType, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damagetype)
	{
		PerformCheckParam performCheckParam = new PerformCheckParam();
		performCheckParam.Type = processType;
		performCheckParam.PerformData = performParam;
		performCheckParam.ProcessAttacker = processAttacker;
		RepairCheckParam repairCheckParam = new RepairCheckParam();
		repairCheckParam.Attacker = attacker;
		repairCheckParam.Target = target;
		performCheckParam.CheckParm = repairCheckParam;
		BattleEventSystem.Inst.DispatchEvent(49, performCheckParam);
		if (performCheckParam.ReplacePerform == null)
		{
			RepairCheck.GetRepairData(performParam, attacker, target, damagetype, RepairCalc.Force);
		}
		else
		{
			RawPerformCommand replacePerform = performCheckParam.ReplacePerform;
			replacePerform.PreExcute(performParam);
			BattleDataPool.Inst.ClearBattleData(replacePerform);
		}
		DamageCheck.CheckRepair(performParam, target);
		BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
		battleUnitActEndAddBuff.Type = PerformProcessType.Reapir;
		battleUnitActEndAddBuff.ProcessAttacker = attacker;
		battleUnitActEndAddBuff.Attacker = attacker;
		battleUnitActEndAddBuff.PerformData = performParam;
		battleUnitActEndAddBuff.CheckParm = repairCheckParam;
		BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
		if (!DamageCheck.CheckTargetDefeat(performParam, attacker))
		{
			BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
			battleUnitActEndEvtParam.dynamicId = attacker.model.dynamicId;
			battleUnitActEndEvtParam.Type = PerformProcessType.Reapir;
			battleUnitActEndEvtParam.PerformData = performParam;
			BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
			BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff2.Type = processType;
			battleUnitActEndAddBuff2.PerformData = performParam;
			battleUnitActEndAddBuff2.ProcessAttacker = processAttacker;
			battleUnitActEndAddBuff2.Attacker = attacker;
			battleUnitActEndAddBuff2.CheckParm = repairCheckParam;
			BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
		}
	}
}
