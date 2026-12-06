using System.Collections.Generic;

public static class ReadyIssueComponent
{
	public static PerformData PrepareIssue(BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, SkillInfo skill, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		PerformData performData = new PerformData();
		performData.Attacker = attacker;
		performData.Targets.AddRange(targets);
		performData.TryAddPreviewUnit(attacker);
		for (int i = 0; i < targets.Count; i++)
		{
			performData.TryAddPreviewUnit(targets.get_Item(i));
		}
		if (skill.skBase.IsNeedTarget && skill.skBase.EnemyAttackBack)
		{
			PrepareNeedTarget(performData, attacker, targets, skill.ID, dynamicParam, hitPos);
		}
		else
		{
			Prepare(performData, attacker, targets, skill.ID, dynamicParam, hitPos);
		}
		Clear();
		return performData;
	}

	public static void PrepareIssue(PerformData performParam, BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, SkillInfo skill, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		performParam.Attacker = attacker;
		performParam.Targets.AddRange(targets);
		for (int i = 0; i < targets.Count; i++)
		{
			performParam.TryAddPreviewUnit(targets.get_Item(i));
		}
		if (skill.skBase.IsNeedTarget && skill.skBase.EnemyAttackBack)
		{
			PrepareNeedTarget(performParam, attacker, targets, skill.ID, dynamicParam, hitPos);
		}
		else
		{
			Prepare(performParam, attacker, targets, skill.ID, dynamicParam, hitPos);
		}
		Clear();
	}

	private static void Clear()
	{
	}

	private static void Prepare(PerformData performParam, BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, int skillId, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BattleWarningCheck.Check(performParam, attacker, attacker.model.pos);
		BattleWarningCheck.CancelReadyAnim(performParam, attacker);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return;
		}
		ActiveSkillCtrl activeSkill = attacker.skillCtrl.GetActiveSkill(skillId);
		if (targets != null && activeSkill.SkillInfo.skBase.SkillType == SkillType.Attack && activeSkill.SkillInfo.skBase.SkillRangeType == SkillRangeType.Single)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
			if (baseUnitCtrl.model.IsDead || (int)baseUnitCtrl.model.Hp <= 0)
			{
				return;
			}
		}
		BattleWarningCheck.BackToReady(performParam, attacker);
		TriggerIssue(performParam, attacker, targets, skillId, dynamicParam, hitPos);
	}

	private static void PrepareNeedTarget(PerformData performParam, BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, int skillId, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PreviewUnit previewUnit = performParam.PreviewUnits.get_Item(baseUnitCtrl.model.dynamicId);
		BattleWarningCheck.Check(performParam, attacker, attacker.model.pos);
		BattleWarningCheck.CancelReadyAnim(performParam, attacker);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			return;
		}
		RawCheckFirstStrikeCommand.CreateAndExcute(performParam, attacker, baseUnitCtrl);
		BattleWarningCheck.BackToReady(performParam, attacker);
		if (!TriggerIssue(performParam, attacker, targets, skillId, dynamicParam, hitPos))
		{
			return;
		}
		bool flag = true;
		if (PerformDataTool.IsTriggerAttackBack(performParam, attacker, baseUnitCtrl))
		{
			TriggerAttackBack(performParam, attacker, baseUnitCtrl, attacker, isFirstStrike: false);
			DamageCheck.CheckTargetDefeat(performParam, baseUnitCtrl, -1, addCheckPoint: false);
			if (attacker.model.IsDead || baseUnitCtrl.model.IsDead)
			{
				previewUnit.IsAttackBack = flag;
				return;
			}
		}
		else
		{
			flag = false;
		}
		previewUnit.IsAttackBack = flag;
		if (!flag && MapCtrl.inst.mapData.battleMode != BattleMode.AdvancedWars && !baseUnitCtrl.model.IsDead && baseUnitCtrl.model.ArmySoldier != ArmySoldier.BlockUnit)
		{
			ImgTipData battleData = BattleDataPool.Inst.GetBattleData<ImgTipData>();
			battleData.Init(baseUnitCtrl, ImgTipType.Wufafanji);
			battleData.PreExcute();
			performParam.AppendPerform(battleData);
		}
	}

	private static bool TriggerIssue(PerformData performParam, BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, int skillId, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		PerformCheckParam performCheckParam = new PerformCheckParam();
		performCheckParam.Type = PerformProcessType.Skill;
		performCheckParam.PerformData = performParam;
		performCheckParam.ProcessAttacker = attacker;
		ActiveSkillCtrl activeSkill = attacker.skillCtrl.GetActiveSkill(skillId);
		SkillCheckParam skillCheckParam = new SkillCheckParam();
		skillCheckParam.SkillInfo = activeSkill.SkillInfo;
		skillCheckParam.Attacker = attacker;
		skillCheckParam.SkillTargets = targets;
		skillCheckParam.hitPos = hitPos;
		performCheckParam.CheckParm = skillCheckParam;
		BattleEventSystem.Inst.DispatchEvent(49, performCheckParam);
		GridVector gridVector = new GridVector(attacker.model.pos);
		List<GridVector> list = new List<GridVector>();
		if (targets != null)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				list.Add(new GridVector(targets.get_Item(i).model.pos));
			}
		}
		ShowCutInData battleData = BattleDataPool.Inst.GetBattleData<ShowCutInData>();
		battleData.Init(attacker, targets, skillId);
		battleData.PreExcute();
		performParam.AppendPerform(battleData);
		activeSkill.SkillEnterCD(performParam);
		activeSkill.GetSkillPerform(performParam, targets, dynamicParam, hitPos);
		if (activeSkill.SkillInfo.skBase.SkillType == SkillType.Recover)
		{
			DamageCheck.CheckRepair(performParam, attacker);
		}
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
			if (!attacker.model.IsDead && (int)attacker.model.Hp > 0)
			{
				GridEffectCheck.TriggerGridEffect(attacker, performParam);
			}
		}
		if (targets != null)
		{
			for (int j = 0; j < targets.Count; j++)
			{
				BaseUnitCtrl baseUnitCtrl = targets.get_Item(j);
				if (list.get_Item(j) == baseUnitCtrl.model.pos)
				{
					continue;
				}
				BattleUnitLeaveEvtParam battleUnitLeaveEvtParam2 = new BattleUnitLeaveEvtParam();
				battleUnitLeaveEvtParam2.isForceChangePos = true;
				battleUnitLeaveEvtParam2.dynamicId = baseUnitCtrl.model.dynamicId;
				battleUnitLeaveEvtParam2.leavePos = list.get_Item(j);
				battleUnitLeaveEvtParam2.toPos = baseUnitCtrl.model.pos;
				battleUnitLeaveEvtParam2.PerformData = performParam;
				BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam2);
				if (!DamageCheck.CheckTargetDefeat(performParam, baseUnitCtrl, -1, addCheckPoint: false, dispatchDeadEvent: false))
				{
					BattleReachGridEvtParam battleReachGridEvtParam2 = new BattleReachGridEvtParam();
					battleReachGridEvtParam2.dynamicId = baseUnitCtrl.model.dynamicId;
					battleReachGridEvtParam2.grids = baseUnitCtrl.model.GetCurViewOccupyGrids(baseUnitCtrl.model.pos);
					battleReachGridEvtParam2.isForceChangePos = true;
					battleReachGridEvtParam2.isChangePos = true;
					battleReachGridEvtParam2.leavePos = list.get_Item(j);
					battleReachGridEvtParam2.toPos = baseUnitCtrl.model.pos;
					battleReachGridEvtParam2.PerformData = performParam;
					BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam2);
					BattleWarningCheck.Check(performParam, baseUnitCtrl, baseUnitCtrl.model.pos);
					if (!baseUnitCtrl.model.IsDead && (int)baseUnitCtrl.model.Hp > 0)
					{
						GridEffectCheck.TriggerGridEffect(baseUnitCtrl, performParam);
					}
				}
			}
		}
		if (targets != null && activeSkill.SkillInfo.skBase.SkillType == SkillType.Attack && activeSkill.SkillInfo.skBase.SkillRangeType == SkillRangeType.Single)
		{
			BaseUnitCtrl baseUnitCtrl2 = targets.get_Item(0);
			if ((int)baseUnitCtrl2.model.Hp > 0)
			{
				OnBeforeTeamWorkParam eventParamData = BattleDataPool.Inst.GetEventParamData<OnBeforeTeamWorkParam>();
				eventParamData.Attacker = attacker;
				eventParamData.Target = baseUnitCtrl2;
				BattleEventSystem.Inst.DispatchEvent(134, eventParamData);
				if (!eventParamData.Ignore)
				{
					OnCheckTeamWorkParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<OnCheckTeamWorkParam>();
					eventParamData2.Attacker = attacker;
					eventParamData2.Target = targets.get_Item(0);
					eventParamData2.DamageType = DamageType.SkillDamage;
					eventParamData2.PerformData = performParam;
					BattleEventSystem.Inst.DispatchEvent(108, eventParamData2);
					if ((int)baseUnitCtrl2.model.Hp <= 0)
					{
						RawUnitDeadCommand.CreateAndExcute(performParam, baseUnitCtrl2, attacker.model.dynamicId, DamageType.TargetCombo, forceDead: false);
					}
					BattleEventSystem.Inst.DispatchEvent(127, eventParamData2);
					BattleDataPool.Inst.ClearEventParamData(eventParamData2);
				}
			}
		}
		BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
		if (activeSkill.SkillInfo.skBase.isReckonInAction)
		{
			if (!attacker.model.IsDead)
			{
				BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
				battleUnitActEndAddBuff.Type = PerformProcessType.Skill;
				battleUnitActEndAddBuff.ProcessAttacker = attacker;
				battleUnitActEndAddBuff.Attacker = attacker;
				battleUnitActEndAddBuff.PerformData = performParam;
				battleUnitActEndAddBuff.CheckParm = skillCheckParam;
				BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
				if (DamageCheck.CheckTargetDefeat(performParam, attacker))
				{
					return false;
				}
				BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
				battleUnitActEndEvtParam.dynamicId = attacker.model.dynamicId;
				battleUnitActEndEvtParam.skillId = skillId;
				battleUnitActEndEvtParam.Type = PerformProcessType.Skill;
				battleUnitActEndEvtParam.PerformData = performParam;
				BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
			}
			BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff2.Type = PerformProcessType.Skill;
			battleUnitActEndAddBuff2.PerformData = performParam;
			battleUnitActEndAddBuff2.ProcessAttacker = attacker;
			battleUnitActEndAddBuff2.Attacker = attacker;
			battleUnitActEndAddBuff2.CheckParm = skillCheckParam;
			BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
		}
		return true;
	}

	private static void TriggerAttackBack(PerformData performParam, BaseUnitCtrl processAttacker, BaseUnitCtrl attacker, BaseUnitCtrl target, bool isFirstStrike)
	{
		PerformCheckParam performCheckParam = new PerformCheckParam();
		performCheckParam.Type = PerformProcessType.SkillBack;
		performCheckParam.PerformData = performParam;
		performCheckParam.ProcessAttacker = processAttacker;
		AttackCheckParam attackCheckParam = new AttackCheckParam();
		attackCheckParam.Attacker = attacker;
		attackCheckParam.Target = target;
		attackCheckParam.TriggerFirstStrike = isFirstStrike;
		attackCheckParam.hitPos = FindTargetHelper.FindNearestHitPos(target.model, attacker.model.pos);
		performCheckParam.CheckParm = attackCheckParam;
		BattleEventSystem.Inst.DispatchEvent(49, performCheckParam);
		if (performCheckParam.ReplacePerform == null)
		{
			if (isFirstStrike)
			{
				RawImgTipCommand.CreateAndExcute(performParam, attacker, ImgTipType.Xiangong);
			}
			int weaponForcePercent = attacker.UnitAI.GetWeaponForcePercent(isAttackBack: true);
			int targetCount = 1;
			if (WeaponSelectAndAttackHelper.IsAoeAttackBack(attacker.model, out targetCount))
			{
				List<BaseUnitCtrl> attackBackTargets = FindTargetHelper.GetAttackBackTargets(attacker.model, targetCount);
				DamageCheck.GetDamageDataForTargets(performParam, attacker, attackBackTargets, DamageType.AttackBackDamage, weaponForcePercent);
			}
			else
			{
				DamageCheck.GetDamageData(performParam, attacker, target, DamageType.AttackBackDamage, weaponForcePercent, target.model.pos);
			}
		}
		else
		{
			RawPerformCommand replacePerform = performCheckParam.ReplacePerform;
			replacePerform.PreExcute(performParam);
			BattleDataPool.Inst.ClearBattleData(replacePerform);
		}
		BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
		battleUnitActEndAddBuff.Type = PerformProcessType.SkillBack;
		battleUnitActEndAddBuff.PerformData = performParam;
		battleUnitActEndAddBuff.ProcessAttacker = processAttacker;
		battleUnitActEndAddBuff.Attacker = attacker;
		battleUnitActEndAddBuff.CheckParm = attackCheckParam;
		BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff);
	}
}
