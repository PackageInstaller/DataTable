using System.Collections.Generic;

public class PreviewUnit : IBattleDataClear
{
	public int DynamicId;

	public bool IsDead;

	public int OldArmor;

	public int OldHp;

	public int CurrentArmor;

	public int CurrentHp;

	public bool IsAttackBack;

	public int RepairChangePercent;

	public int RepairChangeValue;

	public int SetRepairValue;

	public bool DamageOnlyHp;

	public bool DamageOnlyArmor;

	public bool IgnoreDefense;

	public bool IgnoreDodge;

	public bool IsDodge;

	public bool BeDodge;

	public bool IsImmune;

	public bool IgnoreIntervene;

	public bool IsTraverse = true;

	public bool IgnoreArmorSub;

	public int IgnoreDefensePercent;

	public int DamageChangePercent;

	public int DamageChangeValue;

	public int MaxDamage;

	public int SetCalcDefense = -1;

	public int TargetDefenseChangePercent;

	public int TargetDefenseChangeValue;

	public bool ShowTransferTimeline = true;

	public int TransferPercent;

	public string TimeLineString = "SkillAppend_1a";

	public BaseUnitCtrl TransferTarget;

	public List<StatusData> DamageAppendBuff = new List<StatusData>();

	public Dictionary<AttributeType, float> SetAttributeInfo = new Dictionary<AttributeType, float>();

	public Dictionary<AttributeType, float> AttributeDic = new Dictionary<AttributeType, float>();

	public int ArmorAndHp
	{
		get
		{
			return CurrentArmor + CurrentHp;
		}
		set
		{
		}
	}

	public void Init(Dictionary<AttributeType, float> attriDic)
	{
		DynamicId = -1;
		AttributeDic.Clear();
		foreach (KeyValuePair<AttributeType, float> item in attriDic)
		{
			AttributeDic.Add(item.Key, item.Value);
		}
	}

	public void Init(BaseUnitCtrl unit)
	{
		BaseUnitModel model = unit.model;
		OldArmor = model.Armor;
		OldHp = model.Hp;
		CurrentArmor = model.Armor;
		CurrentHp = model.Hp;
		AttributeDic.Clear();
		AttributeDic.Add(AttributeType.Hp, (int)model.Hp);
		AttributeDic.Add(AttributeType.MaxHp, (int)model.MaxHp);
		AttributeDic.Add(AttributeType.Armor, (int)model.Armor);
		AttributeDic.Add(AttributeType.MaxArmor, (int)model.MaxArmor);
		AttributeDic.Add(AttributeType.ForcePercent, (int)model.MainWeaponForcePercent);
		AttributeDic.Add(AttributeType.WeaponForce, (int)model.WeaponForce);
		AttributeDic.Add(AttributeType.SecondWeaponForce, (int)model.SecondWeaponForce);
		AttributeDic.Add(AttributeType.Destroy, (int)model.Destroy);
		AttributeDic.Add(AttributeType.SecondDestroy, (int)model.SecondDestroy);
		AttributeDic.Add(AttributeType.Crit, model.Crit);
		AttributeDic.Add(AttributeType.Causal, (int)model.Causal);
		AttributeDic.Add(AttributeType.FireCtrl, (int)model.FireCtrl);
		AttributeDic.Add(AttributeType.SecondFireCtrl, (int)model.SecondFireCtrl);
		AttributeDic.Add(AttributeType.MotorValue, (int)model.MotorValue);
		AttributeDic.Add(AttributeType.Defense, (int)model.Defense);
		DynamicId = model.dynamicId;
		ArmorAndHp = (int)model.Hp + (int)model.Armor;
	}

	public void RefreshAttribute(BaseUnitCtrl unit)
	{
		ClearDamageAttribute();
		ClearRepairAttribute();
		AttributeDic.Clear();
		BaseUnitModel model = unit.model;
		AttributeDic.Add(AttributeType.MaxHp, (int)model.MaxHp);
		AttributeDic.Add(AttributeType.MaxArmor, (int)model.MaxArmor);
		AttributeDic.Add(AttributeType.Hp, (int)model.Hp);
		AttributeDic.Add(AttributeType.Armor, (int)model.Armor);
		AttributeDic.Add(AttributeType.ForcePercent, (int)model.MainWeaponForcePercent);
		AttributeDic.Add(AttributeType.WeaponForce, (int)model.WeaponForce);
		AttributeDic.Add(AttributeType.SecondWeaponForce, (int)model.SecondWeaponForce);
		AttributeDic.Add(AttributeType.Destroy, (int)model.Destroy);
		AttributeDic.Add(AttributeType.SecondDestroy, (int)model.SecondDestroy);
		AttributeDic.Add(AttributeType.Crit, model.Crit);
		AttributeDic.Add(AttributeType.Causal, (int)model.Causal);
		AttributeDic.Add(AttributeType.FireCtrl, (int)model.FireCtrl);
		AttributeDic.Add(AttributeType.SecondFireCtrl, (int)model.SecondFireCtrl);
		AttributeDic.Add(AttributeType.MotorValue, (int)model.MotorValue);
		AttributeDic.Add(AttributeType.Defense, (int)model.Defense);
	}

	public void RefreshAttribute(Dictionary<AttributeType, float> attriDic)
	{
		ClearDamageAttribute();
		ClearRepairAttribute();
		AttributeDic.Clear();
		foreach (KeyValuePair<AttributeType, float> item in attriDic)
		{
			AttributeDic.Add(item.Key, item.Value);
		}
	}

	public void SetAttribute(AttributeType type, float value)
	{
		if (AttributeDic.ContainsKey(type))
		{
			AttributeDic.set_Item(type, value);
		}
		else
		{
			AttributeDic.Add(type, value);
		}
	}

	public void ClearDamageAttribute()
	{
		TimeLineString = "SkillAppend_1a";
		DamageOnlyHp = false;
		DamageOnlyArmor = false;
		IgnoreDefense = false;
		IgnoreDodge = false;
		IsDodge = false;
		BeDodge = false;
		IsImmune = false;
		IgnoreIntervene = false;
		IsTraverse = true;
		IgnoreArmorSub = false;
		IgnoreDefensePercent = 0;
		DamageChangePercent = 0;
		DamageChangeValue = 0;
		MaxDamage = 0;
		SetCalcDefense = -1;
		TargetDefenseChangePercent = 0;
		TargetDefenseChangeValue = 0;
		ShowTransferTimeline = true;
		TransferPercent = 0;
		TransferTarget = null;
		DamageAppendBuff.Clear();
		SetAttributeInfo.Clear();
		AttributeDic.Clear();
	}

	public void ClearRepairAttribute()
	{
		RepairChangePercent = 0;
		RepairChangeValue = 0;
		SetRepairValue = 0;
		SetAttributeInfo.Clear();
		AttributeDic.Clear();
	}

	public void Clear()
	{
		DynamicId = -1;
		ArmorAndHp = 0;
		IsDead = false;
		OldArmor = 0;
		OldHp = 0;
		CurrentArmor = 0;
		CurrentHp = 0;
		IsAttackBack = false;
		ClearDamageAttribute();
		ClearRepairAttribute();
	}

	public void UpdateCurrentArmorAndHp(int newArmor, int newHp)
	{
		CurrentArmor = newArmor;
		CurrentHp = newHp;
	}
}
