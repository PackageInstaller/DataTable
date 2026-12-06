using System.Text;
using UnityEngine;

public static class SetUnitAttribute
{
	private static StringBuilder _sb;

	public static float SetAttribute(BaseUnitCtrl unitCtrl, AttributeType type, int newVal, int casterId)
	{
		float result = unitCtrl.model.GetDynamic(type);
		if (type == AttributeType.Armor)
		{
		}
		SetAttributeInternal(unitCtrl, type, newVal, casterId, 0f);
		return result;
	}

	public static int ChangeAttribute(BaseUnitCtrl unitCtrl, AttributeType type, int changeVal, int casterId)
	{
		if ((float)changeVal == 0f)
		{
			EditorDebug.LogWarning("ChangeAttribute: changeVal is 0!");
			return 0;
		}
		ModifyType modifyType = ((!((float)changeVal > 0f)) ? ModifyType.Sub : ModifyType.Add);
		changeVal = Mathf.Abs(changeVal);
		if (type == AttributeType.Armor && modifyType == ModifyType.Sub)
		{
			SubArmor(unitCtrl, Mathf.RoundToInt(changeVal), casterId);
			return -changeVal;
		}
		if (type == AttributeType.ExtraArmor)
		{
			if (modifyType == ModifyType.Add)
			{
				SetAttributeInternal(unitCtrl, AttributeType.ExtraArmor, (int)unitCtrl.model.ExtraArmor + changeVal, casterId, 0f);
				SetAttributeInternal(unitCtrl, AttributeType.Armor, (int)unitCtrl.model.Armor + changeVal, casterId, 0f);
				return changeVal;
			}
			Debug.LogError("直接减少 ExtraArmor?");
		}
		BaseUnitModel model = unitCtrl.model;
		if (modifyType == ModifyType.Add)
		{
			int num = ModifyAttributeHelper.CalcRealAddVal(model, type, changeVal);
			SetAttributeInternal(unitCtrl, type, model.GetDynamic(type) + num, casterId, changeVal);
			return num;
		}
		int num2 = ModifyAttributeHelper.CalcRealSubVal(model, type, changeVal);
		SetAttributeInternal(unitCtrl, type, model.GetDynamic(type) - num2, casterId, changeVal);
		return -num2;
	}

	public static void ChangeAllAttribute(BaseUnitCtrl unitCtrl, float changePercent, int casterId, AttributeType[] attriArr = null)
	{
		if (attriArr == null || attriArr.Length == 0)
		{
			attriArr = new AttributeType[3]
			{
				AttributeType.WeaponForce,
				AttributeType.MotorValue,
				AttributeType.Defense
			};
		}
		foreach (AttributeType type in attriArr)
		{
			int changeVal = Mathf.FloorToInt((float)unitCtrl.model.GetOrigin(type) * changePercent / 100f);
			ChangeAttribute(unitCtrl, type, changeVal, casterId);
		}
	}

	public static void ChangeAllAttribute(PerformData performData, BaseUnitCtrl unitCtrl, float changePercent, int casterId, AttributeType[] attriArr = null)
	{
		if (attriArr == null || attriArr.Length == 0)
		{
			attriArr = new AttributeType[3]
			{
				AttributeType.WeaponForce,
				AttributeType.MotorValue,
				AttributeType.Defense
			};
		}
		foreach (AttributeType attributeType in attriArr)
		{
			int changeValue = Mathf.FloorToInt((float)unitCtrl.model.GetOrigin(attributeType) * changePercent / 100f);
			RawChangeAttributeCommand.CreateAndExcute(performData, casterId, unitCtrl, attributeType, changeValue);
		}
	}

	public static float RevertAttributeChange(BaseUnitCtrl unitCtrl, AttributeType type, int originChangeVal, int casterId)
	{
		int changeVal = -originChangeVal;
		return ChangeAttribute(unitCtrl, type, changeVal, casterId);
	}

	public static void RevertAllAttributeChange(BaseUnitCtrl unitCtrl, float changePercent, int casterId, AttributeType[] attriArr = null)
	{
		if (attriArr == null || attriArr.Length == 0)
		{
			attriArr = new AttributeType[3]
			{
				AttributeType.WeaponForce,
				AttributeType.MotorValue,
				AttributeType.Defense
			};
		}
		for (int i = 0; i < attriArr.Length; i++)
		{
			AttributeType type = attriArr[i];
			int changeVal = Mathf.FloorToInt((float)unitCtrl.model.GetOrigin(type) * changePercent / 100f) * -1;
			ChangeAttribute(unitCtrl, attriArr[i], changeVal, casterId);
		}
	}

	public static void RevertAllAttributeChange(PerformData performData, BaseUnitCtrl unitCtrl, float changePercent, int casterId, AttributeType[] attriArr = null)
	{
		if (attriArr == null || attriArr.Length == 0)
		{
			attriArr = new AttributeType[3]
			{
				AttributeType.WeaponForce,
				AttributeType.MotorValue,
				AttributeType.Defense
			};
		}
		foreach (AttributeType attributeType in attriArr)
		{
			int changeValue = Mathf.FloorToInt((float)unitCtrl.model.GetOrigin(attributeType) * changePercent / 100f);
			RawRevertAttributeCommand.CreateAndExcute(performData, casterId, unitCtrl, attributeType, changeValue);
		}
	}

	public static void OnDamage(BaseUnitCtrl target, int casterId, float damage, bool isImmune = false, bool isCombo = false)
	{
		if (damage == 0f && UnitForcesManager.Inst.IsPlayerFriend(target.model.unitForce))
		{
			PlayVoiceUtil.PlayVoiceOnUnitDodge(target.model.cardId, target.model.skinId);
		}
		OnNormalDamage(target, casterId, (int)damage, isImmune, isCombo);
	}

	public static void OnRepair(BaseUnitCtrl target, int casterId, int repairValue)
	{
		if (repairValue > 0)
		{
			WMInt maxHp = target.model.MaxHp;
			WMInt hp = target.model.Hp;
			WMInt maxArmor = target.model.MaxArmor;
			WMInt armor = target.model.Armor;
			int num = repairValue;
			int num2 = 0;
			if ((int)maxHp > (int)hp)
			{
				int num3 = Mathf.Min((int)maxHp - (int)hp, repairValue);
				num2 += num3;
				num -= num3;
				ChangeAttribute(target, AttributeType.Hp, num3, casterId);
				BattleStatisticsCtrl.Inst.OnRepair(target, casterId, num3, DamageType.RecoverHp);
				float ratio = (float)(int)target.model.Hp / (float)(int)maxHp;
				target.view.RefreshHpBar(ratio);
			}
			if ((int)maxArmor > (int)armor && num > 0)
			{
				int num4 = Mathf.Min((int)maxArmor - (int)armor, num);
				num2 += num4;
				ChangeAttribute(target, AttributeType.Armor, num4, casterId);
				BattleStatisticsCtrl.Inst.OnRepair(target, casterId, num4, DamageType.RecoverArmor);
				float ratio2 = (float)(int)target.model.Armor / (float)(int)maxArmor;
				target.view.RefreshArmorBar(ratio2);
			}
			if (num2 > 0)
			{
				target.tipCtrl.ShowGreenNum(num2);
			}
		}
	}

	public static void OnRepairArmor(BaseUnitCtrl target, int casterId, int repairValue)
	{
		if (repairValue > 0)
		{
			WMInt maxArmor = target.model.MaxArmor;
			WMInt armor = target.model.Armor;
			int num = 0;
			if ((int)maxArmor > (int)armor && repairValue > 0)
			{
				int num2 = Mathf.Min((int)maxArmor - (int)armor, repairValue);
				num += num2;
				ChangeAttribute(target, AttributeType.Armor, num2, casterId);
				BattleStatisticsCtrl.Inst.OnRepair(target, casterId, num2, DamageType.RecoverArmor);
			}
			if (num > 0)
			{
				target.tipCtrl.ShowGreenNum(num);
			}
		}
	}

	public static void RemoveExtraArmor(BaseUnitCtrl unitCtrl, int casterId)
	{
		if ((int)unitCtrl.model.ExtraArmor > 0)
		{
			SetAttributeInternal(unitCtrl, AttributeType.Armor, (int)unitCtrl.model.Armor - (int)unitCtrl.model.ExtraArmor, casterId, 0f);
			SetAttributeInternal(unitCtrl, AttributeType.ExtraArmor, 0, casterId, 0f);
		}
	}

	private static void OnNormalDamage(BaseUnitCtrl target, int casterId, int damage, bool isImmune, bool isCombo)
	{
		if ((int)target.model.Armor > damage)
		{
			int num = (int)target.model.Armor - damage;
			SubArmor(target, damage, casterId);
			Log(string.Empty, target, AttributeType.Armor, damage, num, add: false);
		}
		else if ((int)target.model.Armor > 0)
		{
			int num2 = damage - (int)target.model.Armor;
			SubArmor(target, target.model.Armor, casterId);
			Log(string.Empty, target, AttributeType.Armor, damage, 0f, add: false);
			if (num2 > 0)
			{
				int b = (int)target.model.Hp - num2;
				b = Mathf.Max(0, b);
				SetAttributeInternal(target, AttributeType.Hp, b, casterId, -num2, b == 0);
				Log(string.Empty, target, AttributeType.Hp, damage, b, add: false);
			}
		}
		else
		{
			int b2 = (int)target.model.Hp - damage;
			b2 = Mathf.Max(0, b2);
			SetAttributeInternal(target, AttributeType.Hp, b2, casterId, -damage);
			Log(string.Empty, target, AttributeType.Hp, damage, b2, add: false);
		}
		target.OnSyncBeDamaged(casterId, damage, DamageType.AttackDamage, isImmune, isCombo, DamageValueAnimType.DamageNum, DamageFireCtrlType.None);
	}

	private static int SubArmor(BaseUnitCtrl unitCtrl, int subVal, int casterId)
	{
		int num = unitCtrl.model.ExtraArmor;
		if (num > 0)
		{
			if (num > subVal)
			{
				SetAttributeInternal(unitCtrl, AttributeType.ExtraArmor, num - subVal, casterId, -subVal);
				Log(string.Empty, unitCtrl, AttributeType.ExtraArmor, subVal, num - subVal, add: false);
			}
			else
			{
				SetAttributeInternal(unitCtrl, AttributeType.ExtraArmor, 0, casterId, -num);
				Log(string.Empty, unitCtrl, AttributeType.ExtraArmor, subVal, 0f, add: false);
				EditorDebug.LogWarning("护盾值消耗完!");
			}
		}
		int num2 = Mathf.RoundToInt(ModifyAttributeHelper.RealSubChangeVal(unitCtrl.model.Armor, subVal));
		SetAttributeInternal(unitCtrl, AttributeType.Armor, (int)unitCtrl.model.Armor - num2, casterId, -num2);
		return num2;
	}

	private static void SetAttributeInternal(BaseUnitCtrl unitCtrl, AttributeType type, int newVal, int casterId, float changeVal, bool playVoice = true)
	{
		unitCtrl.model.SetDynamic(type, newVal);
		OnSyncAttributeChanged(unitCtrl, type, casterId, changeVal, playVoice);
	}

	private static void OnSyncAttributeChanged(BaseUnitCtrl unitCtrl, AttributeType type, int casterId, float changeVal, bool playVoice)
	{
		if (unitCtrl == null)
		{
			Debug.LogError("not find unit ctrl: " + unitCtrl.model.dynamicId);
		}
	}

	public static void Log(string skillName, BaseUnitCtrl target, AttributeType attr, float changeVal, float newVal, bool add)
	{
		if (HotApp.inst.IsEditor)
		{
			if (_sb == null)
			{
				_sb = new StringBuilder();
			}
			_sb.Clear();
			_sb.Append("【" + skillName + "】");
			_sb.Append(attr.ToString());
			_sb.Append(" ");
			_sb.Append((!add) ? "Down" : "Up");
			_sb.Append(", change:");
			_sb.Append(changeVal);
			_sb.Append(", new:");
			_sb.Append(newVal);
			LogStackManager.Log(target.gameObject, LogType.SkillController, _sb.ToString());
		}
	}
}
