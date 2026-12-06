using System.Collections.Generic;

public static class ReadyGridIssueComponent
{
	public static PerformData PrepareIssue(BaseUnitCtrl attacker, List<MapGridItemCtrl> targets, int skillId, SkillDynamicParam dynamicParam = null)
	{
		PerformData performData = new PerformData();
		performData.Attacker = attacker;
		performData.Grids.AddRange(targets);
		performData.TryAddPreviewUnit(attacker);
		PrepareIssue(performData, attacker, targets, skillId, dynamicParam);
		Clear();
		return performData;
	}

	public static void PrepareIssue(PerformData performParam, BaseUnitCtrl attacker, List<MapGridItemCtrl> targets, int skillId, SkillDynamicParam dynamicParam = null)
	{
		BattleWarningCheck.Check(performParam, attacker, attacker.model.pos);
		if (!attacker.model.IsDead && (int)attacker.model.Hp > 0 && !attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			TriggerIssue(performParam, attacker, attacker, targets, skillId, dynamicParam);
		}
	}

	private static void Clear()
	{
	}

	private static void TriggerIssue(PerformData performParam, BaseUnitCtrl processAttacker, BaseUnitCtrl attacker, List<MapGridItemCtrl> targets, int skillId, SkillDynamicParam dynamicParam)
	{
		PerformCheckParam performCheckParam = new PerformCheckParam();
		performCheckParam.Type = PerformProcessType.Skill;
		performCheckParam.PerformData = performParam;
		performCheckParam.ProcessAttacker = processAttacker;
		ActiveSkillCtrl activeSkill = attacker.skillCtrl.GetActiveSkill(skillId);
		SkillCheckParam skillCheckParam = new SkillCheckParam();
		skillCheckParam.SkillInfo = activeSkill.SkillInfo;
		skillCheckParam.Attacker = attacker;
		skillCheckParam.SkillGridTargets = targets;
		performCheckParam.CheckParm = skillCheckParam;
		BattleEventSystem.Inst.DispatchEvent(49, performCheckParam);
		GridVector gridVector = new GridVector(attacker.model.pos);
		ShowCutInData battleData = BattleDataPool.Inst.GetBattleData<ShowCutInData>();
		battleData.Init(attacker, null, skillId);
		battleData.PreExcute();
		performParam.AppendPerform(battleData);
		activeSkill.SkillEnterCD(performParam);
		activeSkill.GetSkillPerform(performParam, targets, dynamicParam);
		if (gridVector != attacker.model.pos)
		{
			BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
			battleUnitLeaveEvtParam.dynamicId = attacker.model.dynamicId;
			battleUnitLeaveEvtParam.leavePos = gridVector;
			battleUnitLeaveEvtParam.toPos = attacker.model.pos;
			battleUnitLeaveEvtParam.PerformData = performParam;
			BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
			BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
			battleReachGridEvtParam.dynamicId = attacker.model.dynamicId;
			battleReachGridEvtParam.grids = attacker.model.GetCurViewOccupyGrids(attacker.model.pos);
			battleReachGridEvtParam.isChangePos = true;
			battleReachGridEvtParam.leavePos = gridVector;
			battleReachGridEvtParam.isSkillMove = true;
			battleReachGridEvtParam.toPos = attacker.model.pos;
			battleReachGridEvtParam.PerformData = performParam;
			BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
			BattleWarningCheck.Check(performParam, attacker, attacker.model.pos);
			if (attacker.model.IsDead || (int)attacker.model.Hp <= 0)
			{
				return;
			}
			GridEffectCheck.TriggerGridEffect(attacker, performParam);
		}
		BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
		if (!DamageCheck.CheckTargetDefeat(performParam, attacker, skillId) && activeSkill.SkillInfo.skBase.isReckonInAction)
		{
			BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff.Type = PerformProcessType.Skill;
			battleUnitActEndAddBuff.ProcessAttacker = attacker;
			battleUnitActEndAddBuff.Attacker = attacker;
			battleUnitActEndAddBuff.PerformData = performParam;
			battleUnitActEndAddBuff.CheckParm = skillCheckParam;
			BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
			if (!DamageCheck.CheckTargetDefeat(performParam, attacker))
			{
				BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
				battleUnitActEndEvtParam.dynamicId = attacker.model.dynamicId;
				battleUnitActEndEvtParam.skillId = skillId;
				battleUnitActEndEvtParam.Type = PerformProcessType.Skill;
				battleUnitActEndEvtParam.PerformData = performParam;
				BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
				BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
				battleUnitActEndAddBuff2.Type = PerformProcessType.Skill;
				battleUnitActEndAddBuff2.PerformData = performParam;
				battleUnitActEndAddBuff2.ProcessAttacker = processAttacker;
				battleUnitActEndAddBuff2.Attacker = attacker;
				battleUnitActEndAddBuff2.CheckParm = skillCheckParam;
				BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
			}
		}
	}
}
