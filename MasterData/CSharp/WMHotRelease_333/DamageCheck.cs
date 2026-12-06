using System.Collections.Generic;
using UnityEngine;

public static class DamageCheck
{
	public static DamagePerformData GetDamageData(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, int forcePercent, GridVector hitPos)
	{
		bool attackBack = type == DamageType.AttackBackDamage;
		string attackTimelineNameByTarget = attacker.attackTimelineSelect.GetAttackTimelineNameByTarget(target, attackBack);
		RawPlayTimeLineCommand.CreateAndExcute(performData, attacker, target, attackTimelineNameByTarget, type);
		PreviewUnit previewUnit = performData.TryAddPreviewUnit(attacker);
		previewUnit.RefreshAttribute(attacker);
		previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)forcePercent);
		GetDamageParam(performData, attacker, target, type);
		int attackComboCount = WeaponSelectAndAttackHelper.GetAttackComboCount(attacker, target, type);
		CreateDamagePerform(performData, attacker, target, attackComboCount, isAoe: false, type, "damage", -1, hitPos);
		CheckAddAttack(attacker, target, type, performData);
		CheckTargetDead(attacker, target, performData, type);
		DispathAfterDamageParamEvent(attacker, target, type, performData, hitPos, -1);
		RawTimeLineFinishCommand.CreateAndExcute(performData, attacker.model.dynamicId, needWaitFinish: true);
		return null;
	}

	public static void GetDamageDataForTargets(PerformData performData, BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, DamageType type, int forcePercent)
	{
		if (targets == null || targets.Count == 0)
		{
			return;
		}
		BaseUnitCtrl target = targets.get_Item(0);
		bool attackBack = type == DamageType.AttackBackDamage;
		string attackTimelineNameByTarget = attacker.attackTimelineSelect.GetAttackTimelineNameByTarget(target, attackBack);
		RawPlayTimeLineCommand.CreateAndExcute(performData, attacker, target, attackTimelineNameByTarget, type);
		int attackComboCount = WeaponSelectAndAttackHelper.GetAttackComboCount(attacker, target, type);
		PreviewUnit previewUnit = performData.TryAddPreviewUnit(attacker);
		previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)forcePercent);
		for (int i = 0; i < targets.Count; i++)
		{
			previewUnit.RefreshAttribute(attacker);
			previewUnit.SetAttribute(AttributeType.ForcePercent, forcePercent);
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			GetDamageParam(performData, attacker, baseUnitCtrl, type);
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			CreateDamagePerform(performData, attacker, baseUnitCtrl, attackComboCount, isAoe: true, type, timelineEvent, -1, GridVector.INVALID);
			CheckTargetDead(attacker, baseUnitCtrl, performData, type);
			DispathAfterDamageParamEvent(attacker, baseUnitCtrl, type, performData, baseUnitCtrl.model.pos, -1);
		}
		RawTimeLineFinishCommand.CreateAndExcute(performData, attacker.model.dynamicId, needWaitFinish: true);
	}

	public static DamagePerformData GetDamageDataWithoutCheckDead(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, int forcePercent, string timelineEvent)
	{
		PreviewUnit previewUnit = performData.TryAddPreviewUnit(attacker);
		previewUnit.RefreshAttribute(attacker);
		previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)forcePercent);
		GetDamageParam(performData, attacker, target, type);
		int attackComboCount = WeaponSelectAndAttackHelper.GetAttackComboCount(attacker, target, type);
		CreateDamagePerform(performData, attacker, target, attackComboCount, isAoe: false, type, timelineEvent, -1, GridVector.INVALID);
		CheckAddAttack(attacker, target, type, performData);
		DispathAfterDamageParamEvent(attacker, target, type, performData, target.model.pos, -1);
		return null;
	}

	public static void DamageDataWithoutTimeline(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, int forcePercent, string timelineEvent)
	{
		PreviewUnit previewUnit = performData.PreviewUnits.get_Item(attacker.model.dynamicId);
		previewUnit.RefreshAttribute(attacker);
		previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)forcePercent);
		GetDamageParam(performData, attacker, target, type);
		int attackComboCount = WeaponSelectAndAttackHelper.GetAttackComboCount(attacker, target, type);
		CreateDamagePerform(performData, attacker, target, attackComboCount, isAoe: false, type, timelineEvent, -1, GridVector.INVALID);
		CheckTargetDead(attacker, target, performData, type);
		DispathAfterDamageParamEvent(attacker, target, type, performData, target.model.pos, -1);
	}

	public static void DamageDataWithoutPreviewUnit(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, string timelineEvent)
	{
		GetDamageParam(performData, attacker, target, type);
		CreateDamagePerform(performData, attacker, target, 1, isAoe: false, type, timelineEvent, -1, GridVector.INVALID);
		CheckTargetDead(attacker, target, performData, type);
		DispathAfterDamageParamEvent(attacker, target, type, performData, target.model.pos, -1);
	}

	public static void DamageDataWithoutAttacker(PerformData performData, BaseUnitCtrl target, DamageType damageType)
	{
		GetDamageParam(performData, null, target, damageType);
		CreateDamagePerform(performData, null, target, 1, isAoe: false, damageType, string.Empty, -1, GridVector.INVALID);
		CheckTargetDead(null, target, performData, damageType);
		DispathAfterDamageParamEvent(null, target, damageType, performData, target.model.pos, -1);
	}

	public static void GetSkillDamageData(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int attackCount, bool isAoe, int skillId, string timelineEvent, bool needCheckAddAttack, GridVector hitPos, DamageType damageType = DamageType.SkillDamage)
	{
		GetDamageParam(performData, attacker, target, damageType, skillId);
		CreateDamagePerform(performData, attacker, target, attackCount, isAoe, damageType, timelineEvent, skillId, hitPos);
		if (needCheckAddAttack)
		{
			CheckAddAttack(attacker, target, damageType, performData);
			CheckTargetDead(attacker, target, performData, damageType, skillId);
			DispathAfterDamageParamEvent(attacker, target, damageType, performData, target.model.pos, skillId);
		}
	}

	public static DamagePerformData GetSkillFieldDamageData(PerformData performData, BaseUnitCtrl attacker, List<BaseUnitCtrl> targets, int forcePercent, int damageChangePercent, int skillId)
	{
		DamageType damageType = DamageType.SkillDamage;
		PreviewUnit previewUnit = performData.TryAddPreviewUnit(attacker);
		for (int i = 0; i < targets.Count; i++)
		{
			previewUnit.RefreshAttribute(attacker);
			previewUnit.SetAttribute(AttributeType.ForcePercent, forcePercent);
			previewUnit.DamageChangePercent += damageChangePercent;
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			GetDamageParam(performData, attacker, baseUnitCtrl, damageType, skillId);
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			CreateDamagePerform(performData, attacker, baseUnitCtrl, 1, isAoe: true, damageType, timelineEvent, skillId, GridVector.INVALID);
			CheckTargetDead(attacker, baseUnitCtrl, performData, damageType, skillId);
			DispathAfterDamageParamEvent(attacker, baseUnitCtrl, damageType, performData, baseUnitCtrl.model.pos, skillId);
		}
		return null;
	}

	private static void CreateDamagePerform(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int count, bool isAoe, DamageType damageType, string timelineEvent, int skillId, GridVector hitPos)
	{
		int key = ((!(attacker == null)) ? attacker.model.dynamicId : (-1));
		PreviewUnit previewUnit = performData.PreviewUnits.get_Item(key);
		performData.TryAddPreviewUnit(target);
		int num = 0;
		if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
		{
			num = 0;
		}
		else
		{
			if (!previewUnit.IgnoreIntervene && previewUnit.TransferPercent > 0)
			{
				WMInt wMInt = ((previewUnit.SetCalcDefense != -1) ? ((WMInt)previewUnit.SetCalcDefense) : target.model.Defense);
				if ((int)previewUnit.TransferTarget.model.Defense > (int)wMInt)
				{
					previewUnit.SetCalcDefense = previewUnit.TransferTarget.model.Defense;
				}
			}
			else
			{
				previewUnit.TransferPercent = 0;
			}
			num = CalculateDamage(target, previewUnit, damageType, hitPos);
		}
		int num2 = 0;
		if (num > 0 && previewUnit.TransferPercent > 0)
		{
			num2 = Mathf.FloorToInt((float)(num * previewUnit.TransferPercent) * 0.01f);
			num -= num2;
			if ((int)previewUnit.TransferTarget.model.Armor > 0)
			{
				int armorSub = UnitHelper.GetArmorSub();
				num2 = Mathf.FloorToInt((float)(num2 * (100 - armorSub)) * 0.01f);
			}
			AfterCalculateDamageParam afterCalculateDamageParam = new AfterCalculateDamageParam();
			afterCalculateDamageParam.SkillId = skillId;
			afterCalculateDamageParam.DamageValue = num2;
			afterCalculateDamageParam.DamageType = DamageType.TransferDamage;
			afterCalculateDamageParam.Target = previewUnit.TransferTarget;
			afterCalculateDamageParam.PerformData = performData;
			afterCalculateDamageParam.Attacker = attacker;
			BattleEventSystem.Inst.DispatchEvent(84, afterCalculateDamageParam);
			num2 = afterCalculateDamageParam.DamageValue;
			BattleEventSystem.Inst.DispatchEvent(124, afterCalculateDamageParam);
		}
		if (num > 0)
		{
			if (target.model.IsPerDamageOne)
			{
				num = 1;
			}
			AfterCalculateDamageParam afterCalculateDamageParam2 = new AfterCalculateDamageParam();
			afterCalculateDamageParam2.SkillId = skillId;
			afterCalculateDamageParam2.DamageValue = num;
			afterCalculateDamageParam2.DamageType = damageType;
			afterCalculateDamageParam2.Target = target;
			afterCalculateDamageParam2.PerformData = performData;
			afterCalculateDamageParam2.Attacker = attacker;
			BattleEventSystem.Inst.DispatchEvent(84, afterCalculateDamageParam2);
			if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
			{
				afterCalculateDamageParam2.DamageValue = 0;
				num = 0;
			}
			else
			{
				num = afterCalculateDamageParam2.DamageValue;
				if (num <= 0)
				{
					previewUnit.IsImmune = true;
				}
			}
			BattleEventSystem.Inst.DispatchEvent(124, afterCalculateDamageParam2);
		}
		DamageValueAnimType damageValueAnimType = DamageValueAnimType.DamageNum;
		Dictionary<AttributeType, float> attributeDic = previewUnit.AttributeDic;
		if (attributeDic.ContainsKey(AttributeType.WeaponForce) && attributeDic.ContainsKey(AttributeType.ForcePercent))
		{
			int weaponForce = Mathf.RoundToInt(attributeDic.get_Item(AttributeType.WeaponForce));
			float forcePercet = attributeDic.get_Item(AttributeType.ForcePercent);
			damageValueAnimType = DamageValueCtrl.GetDamageValueAnimType(num, weaponForce, forcePercet);
		}
		List<int> eachDamage = GetEachDamage(num, count);
		List<int> eachDamage2 = GetEachDamage(num2, count);
		bool flag = false;
		if (count == -1)
		{
			Debug.LogError("error： count = -1");
			count = attacker.model.mainWeaponCombo;
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = count;
		if (damageType == DamageType.AttackDamage || damageType == DamageType.AttackBackDamage)
		{
			num3 = WeaponSelectAndAttackHelper.GetAddHitCount(attacker.model, target.model, damageType == DamageType.AttackBackDamage);
			if (num3 != 0)
			{
				num4 = WeaponSelectAndAttackHelper.GetAddHitDamage(num, num3, count);
				for (int i = 0; i < num3; i++)
				{
					eachDamage.Add(num4);
					eachDamage2.Add(0);
				}
			}
		}
		int num6 = count;
		count += num3;
		for (int j = 0; j < count; j++)
		{
			bool flag2 = j >= num5;
			bool flag3 = j >= num5 + num3;
			DamageFireCtrlType fireCtrlType = (flag2 ? (flag3 ? DamageFireCtrlType.Miss : DamageFireCtrlType.Hit) : DamageFireCtrlType.None);
			int damage = ((!flag2) ? eachDamage.get_Item(j) : ((!flag3) ? num4 : 0));
			AddDamagePerform(performData, target, previewUnit, damage, count, isAoe, damageType, timelineEvent, damageValueAnimType, fireCtrlType);
			if (eachDamage2.get_Item(j) > 0)
			{
				if (!flag)
				{
					if (!CheckHadIntervenePerform(performData, previewUnit.TransferTarget, previewUnit.TimeLineString))
					{
						RawImgTipCommand.CreateAndExcute(performData, previewUnit.TransferTarget, ImgTipType.Yuanfang);
					}
					flag = true;
				}
				if (previewUnit.ShowTransferTimeline)
				{
					RawOnlyPerformCommand.CreateAndExcute(performData, previewUnit.TransferTarget, previewUnit.TimeLineString, needInterceptPerform: false);
				}
				PreviewUnit previewAttacker = performData.TryAddPreviewUnit(previewUnit.TransferTarget);
				AddDamagePerform(performData, previewUnit.TransferTarget, previewAttacker, eachDamage2.get_Item(j), count, isAoe, damageType, string.Empty, damageValueAnimType, fireCtrlType);
			}
			if (j >= num6 - 1 && (int)target.model.Hp <= 0)
			{
				break;
			}
		}
		PreviewUnit previewTarget = performData.PreviewUnits.get_Item(target.model.dynamicId);
		ArmorAndHpChange(performData, previewTarget, target.model.Armor, target.model.Hp, damageType);
		if (num2 > 0)
		{
			PreviewUnit previewTarget2 = performData.PreviewUnits.get_Item(previewUnit.TransferTarget.model.dynamicId);
			ArmorAndHpChange(performData, previewTarget2, previewUnit.TransferTarget.model.Armor, previewUnit.TransferTarget.model.Hp, DamageType.TransferDamage);
			CheckTargetDead(attacker, previewUnit.TransferTarget, performData, damageType, skillId);
		}
		if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
		{
			for (int k = 0; k < previewUnit.DamageAppendBuff.Count; k++)
			{
				StatusData status = previewUnit.DamageAppendBuff.get_Item(k);
				RawAddBuffCommand.CreateAndExcute(performData, attacker, target, status);
			}
			OnCheckBloodDrainParam onCheckBloodDrainParam = new OnCheckBloodDrainParam();
			onCheckBloodDrainParam.SkillId = skillId;
			onCheckBloodDrainParam.DamageValue = num;
			onCheckBloodDrainParam.DamageType = damageType;
			onCheckBloodDrainParam.Target = target;
			onCheckBloodDrainParam.PerformData = performData;
			onCheckBloodDrainParam.Attacker = attacker;
			BattleEventSystem.Inst.DispatchEvent(133, onCheckBloodDrainParam);
		}
	}

	private static List<int> GetEachDamage(int damage, int count)
	{
		List<int> list = new List<int>();
		int num = Mathf.FloorToInt(damage / count);
		for (int i = 0; i < count; i++)
		{
			if (i == count - 1)
			{
				int item = damage - (count - 1) * num;
				list.Add(item);
			}
			else
			{
				list.Add(num);
			}
		}
		return list;
	}

	private static bool CheckHadIntervenePerform(PerformData performData, BaseUnitCtrl interveneUnit, string timeLineName)
	{
		bool result = false;
		IReadOnlyList<BattlePerformData> performList = performData.GetPerformList();
		for (int i = 0; i < performList.Count; i++)
		{
			BattlePerformData battlePerformData = performList.get_Item(i);
			if (battlePerformData.DataType == PerformDataType.Timeline)
			{
				PlayTimeLineData playTimeLineData = battlePerformData as PlayTimeLineData;
				if (playTimeLineData.Attacker.model.dynamicId == interveneUnit.model.dynamicId && playTimeLineData.TimelineName == timeLineName)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private static void AddDamagePerform(PerformData performData, BaseUnitCtrl target, PreviewUnit previewAttacker, int damage, int count, bool isAoe, DamageType damageType, string timelineEvent, DamageValueAnimType damageValueAnimType, DamageFireCtrlType fireCtrlType)
	{
		bool flag = DamageHelper.IsDodge(previewAttacker);
		if (flag || previewAttacker.IsImmune)
		{
			damage = 0;
		}
		DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
		battleData.DataType = PerformDataType.Damage;
		if (!string.IsNullOrEmpty(timelineEvent))
		{
			battleData.TimelineEvent = timelineEvent;
		}
		battleData.IsCombo = count > 1;
		battleData.IsAOE = isAoe;
		battleData.damageType = damageType;
		battleData.IsDodge = flag;
		battleData.IsImmune = previewAttacker.IsImmune;
		battleData.AttackerId = previewAttacker.DynamicId;
		battleData.Target = target;
		battleData.DamageFireCtrlType = fireCtrlType;
		battleData.damageShowType = damageValueAnimType;
		battleData.SetDamage(performData, damage, previewAttacker.DamageOnlyHp, previewAttacker.DamageOnlyArmor);
		performData.AppendPerform(battleData);
		battleData.PreExcute();
		if (EditorDebug.NeedShowLog())
		{
			Debug.Log("<color=#FFFFFF>伤害数据：</color>" + previewAttacker.DynamicId + "攻击" + target.model.NumberBasic);
		}
	}

	private static void GetDamageParam(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, int skillId = -1)
	{
		WeaponShootWay shootWay = WeaponShootWay.Curve;
		if (attacker != null)
		{
			shootWay = attacker.UnitAI.GetWeaponShootWay(type == DamageType.AttackBackDamage);
		}
		BeforeDamageParam eventParamData = BattleDataPool.Inst.GetEventParamData<BeforeDamageParam>();
		eventParamData.Type = type;
		eventParamData.ShootWay = shootWay;
		eventParamData.AttackerId = ((!(attacker == null)) ? attacker.model.dynamicId : (-1));
		eventParamData.Target = target;
		eventParamData.SkillId = skillId;
		eventParamData.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(43, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		DamageChangeParam eventParamData2 = BattleDataPool.Inst.GetEventParamData<DamageChangeParam>();
		eventParamData2.Type = type;
		eventParamData2.ShootWay = shootWay;
		eventParamData2.AttackerId = ((!(attacker == null)) ? attacker.model.dynamicId : (-1));
		eventParamData2.Target = target;
		eventParamData2.SkillId = skillId;
		eventParamData2.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(105, eventParamData2);
		BattleDataPool.Inst.ClearEventParamData(eventParamData2);
	}

	private static void CheckAddAttack(BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, PerformData performData)
	{
		CheckAddAttackParam checkAddAttackParam = new CheckAddAttackParam();
		checkAddAttackParam.Attacker = attacker;
		checkAddAttackParam.Target = target;
		checkAddAttackParam.DamageType = type;
		checkAddAttackParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(103, checkAddAttackParam);
	}

	private static void CheckTargetDead(BaseUnitCtrl attacker, BaseUnitCtrl target, PerformData performData, DamageType damageType, int skillId = -1)
	{
		int casterId = ((!(attacker == null)) ? attacker.model.dynamicId : (-1));
		if ((int)target.model.Hp <= 0)
		{
			RawUnitDeadCommand.CreateAndExcute(performData, target, casterId, damageType, forceDead: false, skillId);
		}
	}

	private static void DispathAfterDamageParamEvent(BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, PerformData performData, GridVector hitPos, int skillId)
	{
		OnAfterDamageEventParam eventParamData = BattleDataPool.Inst.GetEventParamData<OnAfterDamageEventParam>();
		eventParamData.attacker = attacker;
		eventParamData.target = target;
		eventParamData.damageType = type;
		eventParamData.PerformData = performData;
		eventParamData.hitPos = hitPos;
		eventParamData.SkillId = skillId;
		BattleEventSystem.Inst.DispatchEvent(59, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
	}

	public static int CalculateDamage(BaseUnitCtrl target, PreviewUnit attackerPreview, DamageType damageType, GridVector hitPos)
	{
		WMInt wMInt = ((attackerPreview.SetCalcDefense != -1) ? ((WMInt)attackerPreview.SetCalcDefense) : target.model.Defense);
		float num = (float)(int)wMInt * (1f + (float)attackerPreview.TargetDefenseChangePercent * 0.01f) + (float)attackerPreview.TargetDefenseChangeValue;
		wMInt = Mathf.RoundToInt(num);
		if (attackerPreview.IgnoreDefense)
		{
			wMInt = 0;
		}
		else if (attackerPreview.IgnoreDefensePercent > 0)
		{
			num *= 1f - (float)attackerPreview.IgnoreDefensePercent * 0.01f;
			wMInt = Mathf.RoundToInt(num);
		}
		int damageChangePercent = attackerPreview.DamageChangePercent;
		int damageChangeValue = attackerPreview.DamageChangeValue;
		foreach (KeyValuePair<AttributeType, float> item in attackerPreview.SetAttributeInfo)
		{
			if (attackerPreview.AttributeDic.ContainsKey(item.Key))
			{
				attackerPreview.AttributeDic.set_Item(item.Key, attackerPreview.SetAttributeInfo.get_Item(item.Key));
			}
			else
			{
				attackerPreview.AttributeDic.Add(item.Key, item.Value);
			}
		}
		bool targetHadArmor = (int)target.model.Armor > 0;
		bool useMainWeapon = WeaponSelectAndAttackHelper.UseMainWeapon(UnitManager.Inst.GetUnitCtrl(attackerPreview.DynamicId), target, damageType);
		int num2 = UnitHelper.GetFinalDamage(attackerPreview, wMInt, target.model.MotorValue, targetHadArmor, damageChangePercent, damageChangeValue, useMainWeapon, target, hitPos);
		if (attackerPreview.MaxDamage > 0)
		{
			num2 = Mathf.Min(attackerPreview.MaxDamage, num2);
		}
		return Mathf.FloorToInt(num2);
	}

	public static bool CheckTargetDefeat(PerformData performData, BaseUnitCtrl target, int skillId = -1, bool addCheckPoint = true, bool dispatchDeadEvent = true)
	{
		if (target.model.IsDead)
		{
			return true;
		}
		int dynamicId = target.model.dynamicId;
		if (!performData.PreviewUnits.ContainsKey(dynamicId))
		{
			return false;
		}
		PreviewUnit previewTarget = performData.PreviewUnits.get_Item(dynamicId);
		DamagePerformData lastDamage = PerformDataTool.GetLastDamage(performData, target);
		if (lastDamage == null)
		{
			if (addCheckPoint)
			{
				performData.AddCheckPoint();
			}
			return false;
		}
		if ((int)target.model.Hp <= 0)
		{
			RawUnitDeadCommand.CreateAndExcute(performData, target, lastDamage.AttackerId, DamageType.None, forceDead: false, skillId);
			if (addCheckPoint)
			{
				performData.AddCheckPoint();
			}
			if ((int)target.model.Hp > 0)
			{
				return false;
			}
			return true;
		}
		ArmorAndHpChange(performData, previewTarget, lastDamage.Target.model.Armor, lastDamage.Target.model.Hp, DamageType.None);
		if (addCheckPoint)
		{
			performData.AddCheckPoint();
		}
		return false;
	}

	public static void CheckRepair(PerformData performData, BaseUnitCtrl target, bool addCheckPoint = true)
	{
		RepairPerformData lastRepair = PerformDataTool.GetLastRepair(performData, target);
		if (lastRepair != null)
		{
			int dynamicId = target.model.dynamicId;
			PreviewUnit previewTarget = performData.PreviewUnits.get_Item(dynamicId);
			ArmorAndHpChange(performData, previewTarget, lastRepair.Target.model.Armor, lastRepair.Target.model.Hp, DamageType.None);
			if (addCheckPoint)
			{
				performData.AddCheckPoint();
			}
		}
	}

	private static void ArmorAndHpChange(PerformData performData, PreviewUnit previewTarget, int newArmor, int newHp, DamageType damageType)
	{
		if (previewTarget.CurrentArmor != newArmor || previewTarget.CurrentHp != newHp)
		{
			UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = new UnitHpAndArmorChangeEvtParam();
			unitHpAndArmorChangeEvtParam.DynamicId = previewTarget.DynamicId;
			unitHpAndArmorChangeEvtParam.OldHp = previewTarget.CurrentHp;
			unitHpAndArmorChangeEvtParam.NewHp = newHp;
			unitHpAndArmorChangeEvtParam.OldArmor = previewTarget.CurrentArmor;
			unitHpAndArmorChangeEvtParam.NewArmor = newArmor;
			unitHpAndArmorChangeEvtParam.PerformData = performData;
			unitHpAndArmorChangeEvtParam.DamageType = damageType;
			previewTarget.UpdateCurrentArmorAndHp(newArmor, newHp);
			BattleEventSystem.Inst.DispatchEvent(1, unitHpAndArmorChangeEvtParam);
		}
	}
}
