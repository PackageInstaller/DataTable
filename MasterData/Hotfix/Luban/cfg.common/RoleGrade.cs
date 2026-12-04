using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class RoleGrade : BeanBase
{
	public readonly int Id;

	public readonly int RoleId;

	public readonly int Grade;

	public readonly int MaxHealth;

	public readonly int MaxArmor;

	public readonly int SkillLevel;

	public readonly Dictionary<int, int> Costs;

	public readonly int Affection;

	public readonly int[][] Condition;

	public readonly int BdCard;

	public readonly int ClipAmmoCountRate;

	public readonly int ReloadSpeedRate;

	public readonly int ReloadSpeedRateShow;

	public readonly int WeaponArmorDamageRate;

	public readonly int WeaponWeaknessDamageRate;

	public readonly Dictionary<int, int> GradeReward;

	public readonly Dictionary<int, int> KeyRewardPreview;

	public const int __ID__ = -1435984738;

	public RoleGrade(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		RoleId = _buf.ReadInt();
		Grade = _buf.ReadInt();
		MaxHealth = _buf.ReadInt();
		MaxArmor = _buf.ReadInt();
		SkillLevel = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Costs = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Costs.Add(key, value);
		}
		Affection = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num2][];
		for (int j = 0; j < num2; j++)
		{
			int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num3];
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array[k] = num4;
			}
			Condition[j] = array;
		}
		BdCard = _buf.ReadInt();
		ClipAmmoCountRate = _buf.ReadInt();
		ReloadSpeedRate = _buf.ReadInt();
		ReloadSpeedRateShow = _buf.ReadInt();
		WeaponArmorDamageRate = _buf.ReadInt();
		WeaponWeaknessDamageRate = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		GradeReward = new Dictionary<int, int>(num5 * 3 / 2);
		for (int l = 0; l < num5; l++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			GradeReward.Add(key2, value2);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		KeyRewardPreview = new Dictionary<int, int>(num6 * 3 / 2);
		for (int m = 0; m < num6; m++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			KeyRewardPreview.Add(key3, value3);
		}
	}

	public static RoleGrade DeserializeRoleGrade(ByteBuf _buf)
	{
		return new RoleGrade(_buf);
	}

	public override int GetTypeId()
	{
		return -1435984738;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",RoleId:" + RoleId + ",Grade:" + Grade + ",maxHealth:" + MaxHealth + ",maxArmor:" + MaxArmor + ",SkillLevel:" + SkillLevel + ",Costs:" + StringUtil.CollectionToString(Costs) + ",Affection:" + Affection + ",Condition:" + StringUtil.CollectionToString(Condition) + ",BdCard:" + BdCard + ",ClipAmmoCountRate:" + ClipAmmoCountRate + ",ReloadSpeedRate:" + ReloadSpeedRate + ",ReloadSpeedRateShow:" + ReloadSpeedRateShow + ",WeaponArmorDamageRate:" + WeaponArmorDamageRate + ",WeaponWeaknessDamageRate:" + WeaponWeaknessDamageRate + ",GradeReward:" + StringUtil.CollectionToString(GradeReward) + ",KeyRewardPreview:" + StringUtil.CollectionToString(KeyRewardPreview) + ",}";
	}
}
