using System.Collections.Generic;
using UnityEngine;

public class AttackLogic : BaseSkillLogic
{
	private DamageType _damageType;

	private int _forcePercent = 100;

	private int _attackCount = 1;

	private bool _needTimelineEvent;

	private bool _needCheckAddAttack = true;

	private List<int> _eachDamage = new List<int>();

	private List<int> _eachTransferDamage = new List<int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_damageType = (DamageType)int.Parse(data.SkillParamDic.get_Item("damage_type").ToString());
		_attackCount = int.Parse(data.SkillParamDic.get_Item("count").ToString());
		_needTimelineEvent = data.SkillParamDic.ContainsKey("need_timeline_event") && data.SkillParamDic.get_Item("need_timeline_event").ToString() == "1";
		_needCheckAddAttack = data.SkillParamDic.get_Item("need_check_add_attack").ToString() == "1";
		_forcePercent = int.Parse(data.SkillParamDic.get_Item("force_percent").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		if (_forcePercent > 0)
		{
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_forcePercent);
		}
		data.TryAddPreviewUnit(target);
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
			float f = CalculateDamage(target, previewUnit, inputData.HitPos);
			num = Mathf.FloorToInt(f);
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
			num2 = AfterCalculateDamage(data, target, num2, DamageType.TransferDamage);
			OnGetRealDamage(data, target, num2, DamageType.TransferDamage);
		}
		if (num > 0)
		{
			if (target.model.IsPerDamageOne)
			{
				num = 1;
			}
			num = AfterCalculateDamage(data, target, num, _damageType);
			if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
			{
				num = 0;
			}
			else if (num <= 0)
			{
				previewUnit.IsImmune = true;
			}
			OnGetRealDamage(data, target, num, _damageType);
		}
		DamageValueAnimType damageValueAnimType = DamageValueAnimType.DamageNum;
		Dictionary<AttributeType, float> attributeDic = previewUnit.AttributeDic;
		if (attributeDic.ContainsKey(AttributeType.WeaponForce) && attributeDic.ContainsKey(AttributeType.ForcePercent))
		{
			int weaponForce = Mathf.RoundToInt(attributeDic.get_Item(AttributeType.WeaponForce));
			float forcePercet = attributeDic.get_Item(AttributeType.ForcePercent);
			damageValueAnimType = DamageValueCtrl.GetDamageValueAnimType(num, weaponForce, forcePercet);
		}
		GetEachDamage(num, _attackCount, _eachDamage);
		GetEachDamage(num2, _attackCount, _eachTransferDamage);
		bool flag = false;
		for (int i = 0; i < _attackCount; i++)
		{
			int damage = _eachDamage.get_Item(i);
			AddDamagePerform(data, target, previewUnit, damage, damageValueAnimType);
			if (_eachTransferDamage.get_Item(i) <= 0)
			{
				continue;
			}
			if (!flag)
			{
				if (!CheckHadIntervenePerform(data, previewUnit.TransferTarget, previewUnit.TimeLineString) && previewUnit.ShowTransferTimeline)
				{
					RawOnlyPerformCommand.CreateAndExcute(data, previewUnit.TransferTarget, previewUnit.TimeLineString, needInterceptPerform: false);
					RawImgTipCommand.CreateAndExcute(data, previewUnit.TransferTarget, ImgTipType.Yuanfang);
				}
				flag = true;
			}
			PreviewUnit previewAttacker = data.TryAddPreviewUnit(previewUnit.TransferTarget);
			AddDamagePerform(data, previewUnit.TransferTarget, previewAttacker, _eachTransferDamage.get_Item(i), damageValueAnimType);
		}
		PreviewUnit previewTarget = data.PreviewUnits.get_Item(target.model.dynamicId);
		ArmorAndHpChange(data, previewTarget, target.model.Armor, target.model.Hp);
		if (num2 > 0)
		{
			PreviewUnit previewTarget2 = data.PreviewUnits.get_Item(previewUnit.TransferTarget.model.dynamicId);
			ArmorAndHpChange(data, previewTarget2, previewUnit.TransferTarget.model.Armor, previewUnit.TransferTarget.model.Hp);
			if (previewUnit.TransferTarget != null && (int)previewUnit.TransferTarget.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(data, previewUnit.TransferTarget, _unit.model.dynamicId, _damageType, forceDead: false, PerformData.SkillId);
			}
		}
		if (_needCheckAddAttack)
		{
			AddAppendBuff(previewUnit, data, target, num);
			CheckAddAttack(_unit, target, _damageType, data);
			if ((int)target.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(data, target, _unit.model.dynamicId, _damageType, forceDead: false, PerformData.SkillId);
			}
		}
		else
		{
			AddAppendBuff(previewUnit, data, target, num);
		}
		return PerformData.NextPerform[0];
	}

	private void AddAppendBuff(PreviewUnit previewAttacker, PerformData data, BaseUnitCtrl target, int damage)
	{
		if (!DamageHelper.IsDodge(previewAttacker) && !previewAttacker.IsImmune)
		{
			for (int i = 0; i < previewAttacker.DamageAppendBuff.Count; i++)
			{
				StatusData status = previewAttacker.DamageAppendBuff.get_Item(i);
				RawAddBuffCommand.CreateAndExcute(data, _unit, target, status);
			}
			OnCheckBloodDrainParam onCheckBloodDrainParam = new OnCheckBloodDrainParam();
			onCheckBloodDrainParam.DamageValue = damage;
			onCheckBloodDrainParam.SkillId = PerformData.SkillId;
			onCheckBloodDrainParam.DamageType = _damageType;
			onCheckBloodDrainParam.Target = target;
			onCheckBloodDrainParam.PerformData = data;
			onCheckBloodDrainParam.Attacker = _unit;
			BattleEventSystem.Inst.DispatchEvent(133, onCheckBloodDrainParam);
		}
	}

	private bool CheckHadIntervenePerform(PerformData performData, BaseUnitCtrl interveneUnit, string timeLineName)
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

	private void AddDamagePerform(PerformData performData, BaseUnitCtrl target, PreviewUnit previewAttacker, int damage, DamageValueAnimType damageValueAnimType)
	{
		bool flag = DamageHelper.IsDodge(previewAttacker);
		if (flag || previewAttacker.IsImmune)
		{
			damage = 0;
		}
		DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
		battleData.DataType = PerformDataType.Damage;
		if (_needTimelineEvent)
		{
			battleData.TimelineEvent = "damage";
		}
		battleData.IsCombo = _attackCount > 1;
		battleData.damageType = _damageType;
		battleData.IsDodge = flag;
		battleData.IsImmune = previewAttacker.IsImmune;
		battleData.AttackerId = _unit.model.dynamicId;
		battleData.Target = target;
		battleData.damageShowType = damageValueAnimType;
		battleData.SetDamage(performData, damage, previewAttacker.DamageOnlyHp, previewAttacker.DamageOnlyArmor);
		performData.AppendPerform(battleData);
		battleData.PreExcute();
	}

	private int AfterCalculateDamage(PerformData data, BaseUnitCtrl target, int damage, DamageType damageType)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = new AfterCalculateDamageParam();
		afterCalculateDamageParam.SkillId = PerformData.SkillId;
		afterCalculateDamageParam.DamageValue = damage;
		afterCalculateDamageParam.DamageType = damageType;
		afterCalculateDamageParam.Target = target;
		afterCalculateDamageParam.PerformData = data;
		afterCalculateDamageParam.Attacker = _unit;
		BattleEventSystem.Inst.DispatchEvent(84, afterCalculateDamageParam);
		return afterCalculateDamageParam.DamageValue;
	}

	private void OnGetRealDamage(PerformData data, BaseUnitCtrl target, int damage, DamageType damageType)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = new AfterCalculateDamageParam();
		afterCalculateDamageParam.SkillId = PerformData.SkillId;
		afterCalculateDamageParam.DamageValue = damage;
		afterCalculateDamageParam.DamageType = damageType;
		afterCalculateDamageParam.Target = target;
		afterCalculateDamageParam.PerformData = data;
		afterCalculateDamageParam.Attacker = _unit;
		BattleEventSystem.Inst.DispatchEvent(124, afterCalculateDamageParam);
	}

	private void ArmorAndHpChange(PerformData performData, PreviewUnit previewTarget, int newArmor, int newHp)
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
			unitHpAndArmorChangeEvtParam.DamageType = _damageType;
			previewTarget.UpdateCurrentArmorAndHp(newArmor, newHp);
			BattleEventSystem.Inst.DispatchEvent(1, unitHpAndArmorChangeEvtParam);
		}
	}

	private void CheckAddAttack(BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType type, PerformData performData)
	{
		CheckAddAttackParam checkAddAttackParam = new CheckAddAttackParam();
		checkAddAttackParam.Attacker = attacker;
		checkAddAttackParam.Target = target;
		checkAddAttackParam.DamageType = type;
		checkAddAttackParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(103, checkAddAttackParam);
	}

	private float CalculateDamage(BaseUnitCtrl target, PreviewUnit attackerPreview, GridVector hitPos)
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
		int num2 = UnitHelper.GetFinalDamage(attackerPreview, wMInt, target.model.MotorValue, targetHadArmor, damageChangePercent, damageChangeValue, useMainWeapon: true, target, hitPos);
		if (attackerPreview.MaxDamage > 0)
		{
			num2 = Mathf.Min(attackerPreview.MaxDamage, num2);
		}
		return num2;
	}

	private void GetEachDamage(int damage, int count, List<int> damageList)
	{
		damageList.Clear();
		int num = Mathf.FloorToInt(damage / count);
		for (int i = 0; i < count; i++)
		{
			if (i == count - 1)
			{
				int item = damage - (count - 1) * num;
				damageList.Add(item);
			}
			else
			{
				damageList.Add(num);
			}
		}
	}

	public void SetNeedTimelineEvent(bool isNeed)
	{
		_needTimelineEvent = isNeed;
	}

	public override void Clear()
	{
		base.Clear();
		_eachDamage.Clear();
		_eachTransferDamage.Clear();
	}
}
