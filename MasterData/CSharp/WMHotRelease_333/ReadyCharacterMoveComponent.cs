public static class ReadyCharacterMoveComponent
{
	public static PerformData PrepareMove(BaseUnitCtrl attacker, GridVector target, bool setActed)
	{
		if (target == attacker.model.OriginPos && setActed)
		{
			PerformData performData = new PerformData();
			BattleReachGridEvtParam moveParam = new BattleReachGridEvtParam();
			DispatchReachGridEvent(moveParam, attacker, target, performData);
			return NotMoveAndSetActed(attacker, performData);
		}
		if (target == attacker.model.OriginPos && !setActed)
		{
			BattleReachGridEvtParam moveParam2 = new BattleReachGridEvtParam();
			DispatchReachGridEvent(moveParam2, attacker, target, null);
			return null;
		}
		PerformData performData2 = new PerformData();
		performData2.TryAddPreviewUnit(attacker);
		BattleWarningCheck.Check(performData2, attacker, attacker.model.OriginPos);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return performData2;
		}
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = attacker.model.dynamicId;
		battleUnitLeaveEvtParam.leavePos = attacker.model.OriginPos;
		battleUnitLeaveEvtParam.toPos = target;
		battleUnitLeaveEvtParam.PerformData = performData2;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		attacker.model.UpdatePosition(target);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		DispatchReachGridEvent(battleReachGridEvtParam, attacker, target, performData2);
		BattleWarningCheck.Check(performData2, attacker, target);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0)
		{
			return performData2;
		}
		GridEffectCheck.TriggerGridEffect(attacker, performData2);
		if (DamageCheck.CheckTargetDefeat(performData2, attacker))
		{
			return performData2;
		}
		PerformCheckParam performCheckParam = new PerformCheckParam();
		performCheckParam.Type = PerformProcessType.Move;
		performCheckParam.PerformData = performData2;
		performCheckParam.ProcessAttacker = attacker;
		MoveCheckParam moveCheckParam = new MoveCheckParam();
		moveCheckParam.Attacker = attacker;
		moveCheckParam.MoveTarget = target;
		performCheckParam.CheckParm = moveCheckParam;
		BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
		if (DamageCheck.CheckTargetDefeat(performData2, attacker))
		{
			return performData2;
		}
		if (setActed)
		{
			BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff.Type = PerformProcessType.Move;
			battleUnitActEndAddBuff.ProcessAttacker = attacker;
			battleUnitActEndAddBuff.Attacker = attacker;
			battleUnitActEndAddBuff.PerformData = performData2;
			battleUnitActEndAddBuff.CheckParm = battleReachGridEvtParam;
			BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
			if (DamageCheck.CheckTargetDefeat(performData2, attacker))
			{
				return performData2;
			}
			BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
			battleUnitActEndEvtParam.dynamicId = attacker.model.dynamicId;
			battleUnitActEndEvtParam.Type = PerformProcessType.Move;
			battleUnitActEndEvtParam.PerformData = performData2;
			BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
			BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff2.Type = PerformProcessType.Move;
			battleUnitActEndAddBuff2.PerformData = performData2;
			battleUnitActEndAddBuff2.ProcessAttacker = attacker;
			battleUnitActEndAddBuff2.Attacker = attacker;
			battleUnitActEndAddBuff2.CheckParm = battleReachGridEvtParam;
			BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
		}
		return performData2;
	}

	private static void DispatchReachGridEvent(BattleReachGridEvtParam moveParam, BaseUnitCtrl attacker, GridVector target, PerformData performData)
	{
		moveParam.dynamicId = attacker.model.dynamicId;
		moveParam.grids = attacker.model.GetCurViewOccupyGrids(target);
		moveParam.isChangePos = target != attacker.model.OriginPos;
		moveParam.leavePos = attacker.model.OriginPos;
		moveParam.toPos = target;
		moveParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(3, moveParam);
	}

	private static PerformData NotMoveAndSetActed(BaseUnitCtrl attacker, PerformData performData)
	{
		performData.TryAddPreviewUnit(attacker);
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
		battleUnitActEndAddBuff.Type = PerformProcessType.Idle;
		battleUnitActEndAddBuff.ProcessAttacker = attacker;
		battleUnitActEndAddBuff.Attacker = attacker;
		battleUnitActEndAddBuff.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
		if (DamageCheck.CheckTargetDefeat(performData, attacker))
		{
			return performData;
		}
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
		if (performData.GetPerformList().Count == 0)
		{
			return null;
		}
		return performData;
	}
}
