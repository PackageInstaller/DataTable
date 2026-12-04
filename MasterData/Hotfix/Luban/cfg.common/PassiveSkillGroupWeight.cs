using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PassiveSkillGroupWeight : BeanBase
{
	public readonly int Id;

	public readonly List<int> ExclusiveGroup;

	public readonly int ExclusiveDeal;

	public readonly List<int> PrerequisiteGroup;

	public readonly int PreDeal;

	public readonly int PreWeight;

	public readonly int Equip;

	public readonly Dictionary<int, int> CoWeightRate;

	public readonly Dictionary<int, int> EnemyWeightRate;

	public readonly Dictionary<int, int> RoleWeightRate;

	public readonly Dictionary<int, int> EnemyRoleWeightRate;

	public readonly int MaxWeightRate;

	public readonly Dictionary<int, int> CoRecommend;

	public readonly Dictionary<int, int> EnemyRecommend;

	public readonly Dictionary<int, int> RoleRecommend;

	public readonly Dictionary<int, int> EnemyRoleRecommend;

	public readonly int PreRecommendCoef;

	public readonly int MaxRecommend;

	public readonly List<int> InferiorBdForReplace;

	public readonly List<int> NeedBdForReplace;

	public const int __ID__ = 1891949802;

	public PassiveSkillGroupWeight(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ExclusiveGroup = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ExclusiveGroup.Add(item);
		}
		ExclusiveDeal = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		PrerequisiteGroup = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			PrerequisiteGroup.Add(item2);
		}
		PreDeal = _buf.ReadInt();
		PreWeight = _buf.ReadInt();
		Equip = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		CoWeightRate = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			CoWeightRate.Add(key, value);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnemyWeightRate = new Dictionary<int, int>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			EnemyWeightRate.Add(key2, value2);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		RoleWeightRate = new Dictionary<int, int>(num5 * 3 / 2);
		for (int m = 0; m < num5; m++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			RoleWeightRate.Add(key3, value3);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnemyRoleWeightRate = new Dictionary<int, int>(num6 * 3 / 2);
		for (int n = 0; n < num6; n++)
		{
			int key4 = _buf.ReadInt();
			int value4 = _buf.ReadInt();
			EnemyRoleWeightRate.Add(key4, value4);
		}
		MaxWeightRate = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		CoRecommend = new Dictionary<int, int>(num7 * 3 / 2);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int key5 = _buf.ReadInt();
			int value5 = _buf.ReadInt();
			CoRecommend.Add(key5, value5);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnemyRecommend = new Dictionary<int, int>(num9 * 3 / 2);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int key6 = _buf.ReadInt();
			int value6 = _buf.ReadInt();
			EnemyRecommend.Add(key6, value6);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		RoleRecommend = new Dictionary<int, int>(num11 * 3 / 2);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int key7 = _buf.ReadInt();
			int value7 = _buf.ReadInt();
			RoleRecommend.Add(key7, value7);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnemyRoleRecommend = new Dictionary<int, int>(num13 * 3 / 2);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int key8 = _buf.ReadInt();
			int value8 = _buf.ReadInt();
			EnemyRoleRecommend.Add(key8, value8);
		}
		PreRecommendCoef = _buf.ReadInt();
		MaxRecommend = _buf.ReadInt();
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		InferiorBdForReplace = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item3 = _buf.ReadInt();
			InferiorBdForReplace.Add(item3);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		NeedBdForReplace = new List<int>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int item4 = _buf.ReadInt();
			NeedBdForReplace.Add(item4);
		}
	}

	public static PassiveSkillGroupWeight DeserializePassiveSkillGroupWeight(ByteBuf _buf)
	{
		return new PassiveSkillGroupWeight(_buf);
	}

	public override int GetTypeId()
	{
		return 1891949802;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",exclusiveGroup:" + StringUtil.CollectionToString(ExclusiveGroup) + ",exclusiveDeal:" + ExclusiveDeal + ",prerequisiteGroup:" + StringUtil.CollectionToString(PrerequisiteGroup) + ",preDeal:" + PreDeal + ",preWeight:" + PreWeight + ",equip:" + Equip + ",coWeightRate:" + StringUtil.CollectionToString(CoWeightRate) + ",enemyWeightRate:" + StringUtil.CollectionToString(EnemyWeightRate) + ",roleWeightRate:" + StringUtil.CollectionToString(RoleWeightRate) + ",enemyRoleWeightRate:" + StringUtil.CollectionToString(EnemyRoleWeightRate) + ",maxWeightRate:" + MaxWeightRate + ",coRecommend:" + StringUtil.CollectionToString(CoRecommend) + ",enemyRecommend:" + StringUtil.CollectionToString(EnemyRecommend) + ",roleRecommend:" + StringUtil.CollectionToString(RoleRecommend) + ",enemyRoleRecommend:" + StringUtil.CollectionToString(EnemyRoleRecommend) + ",preRecommendCoef:" + PreRecommendCoef + ",maxRecommend:" + MaxRecommend + ",inferiorBdForReplace:" + StringUtil.CollectionToString(InferiorBdForReplace) + ",needBdForReplace:" + StringUtil.CollectionToString(NeedBdForReplace) + ",}";
	}
}
