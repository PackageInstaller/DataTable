using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PlayerInitPropertyConfig : BeanBase
{
	public readonly int Id;

	public readonly string Note;

	public readonly string Po;

	public readonly int Level;

	public readonly int Exp;

	public readonly Dictionary<int, int> Arrtibute;

	public readonly int Health;

	public readonly int MaxHealth;

	public readonly int Armor;

	public readonly int MaxArmor;

	public readonly int RoleBeHurtRateCoe;

	public readonly int BeHurtTeamateDamageRate;

	public readonly int GetTreatmentRate;

	public readonly int DealMonsterDamageRate;

	public readonly int RecoveryInterval;

	public readonly int ShieldRecoveryAmount;

	public readonly int RecoveryCooldownAfterDamage;

	public const int __ID__ = 96333355;

	public PlayerInitPropertyConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Note = _buf.ReadString();
		Po = _buf.ReadString();
		Level = _buf.ReadInt();
		Exp = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Arrtibute = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Arrtibute.Add(key, value);
		}
		Health = _buf.ReadInt();
		MaxHealth = _buf.ReadInt();
		Armor = _buf.ReadInt();
		MaxArmor = _buf.ReadInt();
		RoleBeHurtRateCoe = _buf.ReadInt();
		BeHurtTeamateDamageRate = _buf.ReadInt();
		GetTreatmentRate = _buf.ReadInt();
		DealMonsterDamageRate = _buf.ReadInt();
		RecoveryInterval = _buf.ReadInt();
		ShieldRecoveryAmount = _buf.ReadInt();
		RecoveryCooldownAfterDamage = _buf.ReadInt();
	}

	public static PlayerInitPropertyConfig DeserializePlayerInitPropertyConfig(ByteBuf _buf)
	{
		return new PlayerInitPropertyConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 96333355;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Note:" + Note + ",po:" + Po + ",Level:" + Level + ",Exp:" + Exp + ",arrtibute:" + StringUtil.CollectionToString(Arrtibute) + ",health:" + Health + ",maxHealth:" + MaxHealth + ",armor:" + Armor + ",maxArmor:" + MaxArmor + ",RoleBeHurtRateCoe:" + RoleBeHurtRateCoe + ",beHurtTeamateDamageRate:" + BeHurtTeamateDamageRate + ",getTreatmentRate:" + GetTreatmentRate + ",DealMonsterDamageRate:" + DealMonsterDamageRate + ",RecoveryInterval:" + RecoveryInterval + ",ShieldRecoveryAmount:" + ShieldRecoveryAmount + ",RecoveryCooldownAfterDamage:" + RecoveryCooldownAfterDamage + ",}";
	}
}
