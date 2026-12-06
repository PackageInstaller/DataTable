public static class ReadyEnemyMoveComponent
{
	public static PerformData PrepareMove(BaseUnitCtrl attacker, GridVector target, bool setActed)
	{
		PerformData performData = new PerformData();
		performData.TryAddPreviewUnit(attacker);
		if (target != attacker.model.OriginPos)
		{
			BattleWarningCheck.Check(performData, attacker, attacker.model.OriginPos);
			if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				return performData;
			}
			TriggerMove(performData, attacker, target, setActed);
		}
		else if (setActed)
		{
			NotMoveAndSetActed(performData, attacker);
		}
		return performData;
	}

	private static void NotMoveAndSetActed(PerformData performData, BaseUnitCtrl attacker)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
		battleUnitActEndAddBuff.Type = PerformProcessType.Idle;
		battleUnitActEndAddBuff.ProcessAttacker = attacker;
		battleUnitActEndAddBuff.Attacker = attacker;
		battleUnitActEndAddBuff.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
		if (!DamageCheck.CheckTargetDefeat(performData, attacker))
		{
			PerformCheckParam performCheckParam = new PerformCheckParam();
			performCheckParam.Type = PerformProcessType.Idle;
			performCheckParam.PerformData = performData;
			performCheckParam.ProcessAttacker = attacker;
			BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
			BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
			battleUnitActEndEvtParam.dynamicId = attacker.model.dynamicId;
			battleUnitActEndEvtParam.Type = PerformProcessType.Idle;
			battleUnitActEndEvtParam.PerformData = performData;
			BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
			BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff2.Type = PerformProcessType.Idle;
			battleUnitActEndAddBuff2.PerformData = performData;
			battleUnitActEndAddBuff2.ProcessAttacker = attacker;
			battleUnitActEndAddBuff2.Attacker = attacker;
			BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
			if (performData.GetPerformList().Count != 0)
			{
			}
		}
	}

	public static void TriggerMove(PerformData performParam, BaseUnitCtrl attacker, GridVector target, bool setActed)
	{
		PerformCheckParam performCheckParam = new PerformCheckParam();
		performCheckParam.Type = PerformProcessType.Move;
		performCheckParam.ProcessAttacker = attacker;
		performCheckParam.PerformData = performParam;
		MoveCheckParam moveCheckParam = new MoveCheckParam();
		moveCheckParam.Attacker = attacker;
		moveCheckParam.MoveTarget = target;
		performCheckParam.CheckParm = moveCheckParam;
		BattleEventSystem.Inst.DispatchEvent(49, performCheckParam);
		EnemyMoveData battleData = BattleDataPool.Inst.GetBattleData<EnemyMoveData>();
		battleData.Unit = attacker;
		battleData.MoveStart = attacker.model.pos;
		battleData.MoveEnd = target;
		battleData.DataType = PerformDataType.Perform;
		performParam.AppendPerform(battleData);
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = attacker.model.dynamicId;
		battleUnitLeaveEvtParam.leavePos = attacker.model.OriginPos;
		battleUnitLeaveEvtParam.toPos = target;
		battleUnitLeaveEvtParam.PerformData = performParam;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		attacker.model.UpdatePosition(target);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = attacker.model.dynamicId;
		battleReachGridEvtParam.grids = attacker.model.GetCurViewOccupyGrids(target);
		battleReachGridEvtParam.isChangePos = target != attacker.model.OriginPos;
		battleReachGridEvtParam.leavePos = attacker.model.OriginPos;
		battleReachGridEvtParam.toPos = target;
		battleReachGridEvtParam.PerformData = performParam;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
		BattleWarningCheck.Check(performParam, attacker, target);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0)
		{
			return;
		}
		GridEffectCheck.TriggerGridEffect(attacker, performParam);
		if (DamageCheck.CheckTargetDefeat(performParam, attacker))
		{
			return;
		}
		BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
		if (!DamageCheck.CheckTargetDefeat(performParam, attacker) && setActed)
		{
			BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff.Type = PerformProcessType.Move;
			battleUnitActEndAddBuff.ProcessAttacker = attacker;
			battleUnitActEndAddBuff.Attacker = attacker;
			battleUnitActEndAddBuff.PerformData = performParam;
			BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
			if (!DamageCheck.CheckTargetDefeat(performParam, attacker))
			{
				BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
				battleUnitActEndEvtParam.dynamicId = attacker.model.dynamicId;
				battleUnitActEndEvtParam.Type = PerformProcessType.Move;
				battleUnitActEndEvtParam.PerformData = performParam;
				BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
				BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
				battleUnitActEndAddBuff2.Type = PerformProcessType.Move;
				battleUnitActEndAddBuff2.ProcessAttacker = attacker;
				battleUnitActEndAddBuff2.Attacker = attacker;
				battleUnitActEndAddBuff2.PerformData = performParam;
				battleUnitActEndAddBuff2.CheckParm = moveCheckParam;
				BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
			}
		}
	}
}
