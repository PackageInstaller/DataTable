public static class ReadyAttackComponent
{
	public static PerformData PrepareAttack(BaseUnitCtrl attacker, BaseUnitCtrl target, GridVector hitPos)
	{
		PerformData performData = new PerformData();
		performData.Attacker = attacker;
		performData.Targets.Add(target);
		performData.TryAddPreviewUnit(attacker);
		performData.TryAddPreviewUnit(target);
		Prepare(performData, attacker, target, hitPos);
		Clear();
		return performData;
	}

	public static void PrepareAttack(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, GridVector hitPos)
	{
		performData.Attacker = attacker;
		performData.TryAddPreviewUnit(target);
		performData.Targets.Add(target);
		Prepare(performData, attacker, target, hitPos);
		Clear();
	}

	private static void Prepare(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, GridVector hitPos)
	{
		PreviewUnit previewUnit = performData.PreviewUnits.get_Item(target.model.dynamicId);
		BattleWarningCheck.Check(performData, attacker, attacker.model.pos);
		BattleWarningCheck.CancelReadyAnim(performData, attacker);
		if (attacker.model.IsDead || (int)attacker.model.Hp <= 0 || attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun) || target.model.IsDead || (int)target.model.Hp <= 0)
		{
			return;
		}
		BeforeTriggerAttack(performData, attacker, PerformProcessType.Attack, target);
		if (DamageCheck.CheckTargetDefeat(performData, attacker))
		{
			return;
		}
		RawCheckFirstStrikeCommand.CreateAndExcute(performData, attacker, target);
		bool isFirstStrike = performData.IsFirstStrike;
		bool flag = true;
		if (isFirstStrike)
		{
			if (PerformDataTool.IsTriggerAttackBack(performData, attacker, target))
			{
				TriggerAttack(performData, attacker, PerformProcessType.AttackBack, target, attacker, DamageType.AttackBackDamage, isFirstStrike: true, FindTargetHelper.FindNearestHitPos(attacker.model, target.model.pos));
				if (CheckAttackEnd(attacker, target))
				{
					previewUnit.IsAttackBack = flag;
					return;
				}
			}
			else
			{
				flag = false;
			}
			BattleWarningCheck.BackToReady(performData, attacker);
			TriggerAttack(performData, attacker, PerformProcessType.Attack, attacker, target, DamageType.AttackDamage, isFirstStrike: true, hitPos);
		}
		else
		{
			BattleWarningCheck.BackToReady(performData, attacker);
			TriggerAttack(performData, attacker, PerformProcessType.Attack, attacker, target, DamageType.AttackDamage, isFirstStrike: false, hitPos);
			if (CheckAttackEnd(attacker, target))
			{
				return;
			}
			if (PerformDataTool.IsTriggerAttackBack(performData, attacker, target))
			{
				TriggerAttack(performData, attacker, PerformProcessType.AttackBack, target, attacker, DamageType.AttackBackDamage, isFirstStrike: false, FindTargetHelper.FindNearestHitPos(attacker.model, target.model.pos));
			}
			else
			{
				flag = false;
			}
		}
		previewUnit.IsAttackBack = flag;
		if (!flag && MapCtrl.inst.mapData.battleMode != BattleMode.AdvancedWars && target.model.ArmySoldier != ArmySoldier.BlockUnit)
		{
			ImgTipData battleData = BattleDataPool.Inst.GetBattleData<ImgTipData>();
			battleData.Init(target, ImgTipType.Wufafanji);
			battleData.PreExcute();
			performData.AppendPerform(battleData);
		}
	}

	private static void Clear()
	{
	}

	private static void BeforeTriggerAttack(PerformData performParam, BaseUnitCtrl processAttacker, PerformProcessType processType, BaseUnitCtrl target)
	{
		ActedTriggerAttackCheckParam actedTriggerAttackCheckParam = new ActedTriggerAttackCheckParam();
		actedTriggerAttackCheckParam.Type = processType;
		actedTriggerAttackCheckParam.PerformData = performParam;
		actedTriggerAttackCheckParam.ProcessAttacker = processAttacker;
		actedTriggerAttackCheckParam.Targets.Add(target);
		BattleEventSystem.Inst.DispatchEvent(94, actedTriggerAttackCheckParam);
	}

	private static void TriggerAttack(PerformData performParam, BaseUnitCtrl processAttacker, PerformProcessType processType, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damagetype, bool isFirstStrike, GridVector hitPos)
	{
		PerformCheckParam performCheckParam = new PerformCheckParam();
		performCheckParam.Type = processType;
		performCheckParam.PerformData = performParam;
		performCheckParam.ProcessAttacker = processAttacker;
		AttackCheckParam attackCheckParam = new AttackCheckParam();
		attackCheckParam.Attacker = attacker;
		attackCheckParam.Target = target;
		attackCheckParam.TriggerFirstStrike = isFirstStrike;
		attackCheckParam.hitPos = hitPos;
		performCheckParam.CheckParm = attackCheckParam;
		BattleEventSystem.Inst.DispatchEvent(49, performCheckParam);
		if (performCheckParam.ReplacePerform == null)
		{
			int weaponForcePercent = attacker.UnitAI.GetWeaponForcePercent(damagetype == DamageType.AttackBackDamage);
			if (isFirstStrike && damagetype == DamageType.AttackBackDamage)
			{
				RawImgTipCommand.CreateAndExcute(performParam, attacker, ImgTipType.Xiangong);
			}
			int targetCount = 1;
			if (damagetype == DamageType.AttackBackDamage && WeaponSelectAndAttackHelper.IsAoeAttackBack(attacker.model, out targetCount))
			{
				DamageCheck.GetDamageDataForTargets(performParam, attacker, attackCheckParam.AttackBackTargets = FindTargetHelper.GetAttackBackTargets(attacker.model, targetCount), damagetype, weaponForcePercent);
			}
			else
			{
				DamageCheck.GetDamageData(performParam, attacker, target, damagetype, weaponForcePercent, hitPos);
			}
		}
		else
		{
			RawPerformCommand replacePerform = performCheckParam.ReplacePerform;
			replacePerform.PreExcute(performParam);
			BattleDataPool.Inst.ClearBattleData(replacePerform);
		}
		if ((int)target.model.Hp > 0 && damagetype == DamageType.AttackDamage)
		{
			OnBeforeTeamWorkParam eventParamData = BattleDataPool.Inst.GetEventParamData<OnBeforeTeamWorkParam>();
			eventParamData.Attacker = attacker;
			eventParamData.Target = target;
			BattleEventSystem.Inst.DispatchEvent(134, eventParamData);
			if (!eventParamData.Ignore)
			{
				OnCheckTeamWorkParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<OnCheckTeamWorkParam>();
				eventParamData2.Attacker = attacker;
				eventParamData2.Target = target;
				eventParamData2.DamageType = damagetype;
				eventParamData2.PerformData = performParam;
				BattleEventSystem.Inst.DispatchEvent(108, eventParamData2);
				if ((int)target.model.Hp <= 0)
				{
					RawUnitDeadCommand.CreateAndExcute(performParam, target, attacker.model.dynamicId, DamageType.TargetCombo, forceDead: false);
				}
				BattleEventSystem.Inst.DispatchEvent(127, eventParamData2);
				BattleDataPool.Inst.ClearEventParamData(eventParamData2);
			}
		}
		BattleEventSystem.Inst.DispatchEvent(50, performCheckParam);
		if ((int)attacker.model.Hp <= 0)
		{
			return;
		}
		if (damagetype == DamageType.AttackDamage)
		{
			BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
			battleUnitActEndAddBuff.Type = processType;
			battleUnitActEndAddBuff.ProcessAttacker = attacker;
			battleUnitActEndAddBuff.Attacker = attacker;
			battleUnitActEndAddBuff.PerformData = performParam;
			battleUnitActEndAddBuff.CheckParm = attackCheckParam;
			BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
			if (DamageCheck.CheckTargetDefeat(performParam, attacker))
			{
				return;
			}
			BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
			battleUnitActEndEvtParam.dynamicId = attacker.model.dynamicId;
			battleUnitActEndEvtParam.Type = processType;
			battleUnitActEndEvtParam.PerformData = performParam;
			BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
		battleUnitActEndAddBuff2.Type = processType;
		battleUnitActEndAddBuff2.PerformData = performParam;
		battleUnitActEndAddBuff2.ProcessAttacker = processAttacker;
		battleUnitActEndAddBuff2.Attacker = attacker;
		battleUnitActEndAddBuff2.CheckParm = attackCheckParam;
		BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
	}

	private static bool CheckAttackEnd(BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		if ((int)attacker.model.Armor + (int)attacker.model.Hp <= 0 || (int)target.model.Armor + (int)target.model.Hp <= 0)
		{
			return true;
		}
		return false;
	}
}
