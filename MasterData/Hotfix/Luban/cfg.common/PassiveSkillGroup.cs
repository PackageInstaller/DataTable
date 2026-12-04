using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PassiveSkillGroup : BeanBase
{
	public readonly int Id;

	public readonly List<int> GroupSkill;

	public readonly int RankFactor;

	public readonly int GradeLevel;

	public readonly Dictionary<int, int> SkillGroupName;

	public readonly Dictionary<int, int> SkillGroupDescribe;

	public readonly Dictionary<int, int> SkillGroupDetailedDescribe;

	public readonly int BdType;

	public readonly int BdTypeDesc;

	public readonly string BdTypeColor;

	public readonly string SkillGroupIcon;

	public readonly List<int> ExclusiveGroup;

	public readonly int ExclusiveDeal;

	public readonly List<int> PrerequisiteGroup;

	public readonly int PreDeal;

	public readonly int PreWeight;

	public readonly int Equip;

	public readonly int[][] Condition;

	public readonly List<int> Item;

	public readonly int RoleBaseID;

	public readonly int SkillGroupIconID;

	public readonly int CdTime;

	public readonly int MainTypeTag;

	public readonly List<int> ShowTag;

	public readonly int ThrowType;

	public readonly Dictionary<int, int> CoWeightRate;

	public readonly Dictionary<int, int> EnemyWeightRate;

	public readonly Dictionary<int, int> RoleWeightRate;

	public readonly Dictionary<int, int> EnemyRoleWeightRate;

	public readonly int MaxWeightRate;

	public const int __ID__ = -646163502;

	public PassiveSkillGroup(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		GroupSkill = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			GroupSkill.Add(item);
		}
		RankFactor = _buf.ReadInt();
		GradeLevel = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillGroupName = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			SkillGroupName.Add(key, value);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillGroupDescribe = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			SkillGroupDescribe.Add(key2, value2);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillGroupDetailedDescribe = new Dictionary<int, int>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			SkillGroupDetailedDescribe.Add(key3, value3);
		}
		BdType = _buf.ReadInt();
		BdTypeDesc = _buf.ReadInt();
		BdTypeColor = _buf.ReadString();
		SkillGroupIcon = _buf.ReadString();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExclusiveGroup = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item2 = _buf.ReadInt();
			ExclusiveGroup.Add(item2);
		}
		ExclusiveDeal = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		PrerequisiteGroup = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item3 = _buf.ReadInt();
			PrerequisiteGroup.Add(item3);
		}
		PreDeal = _buf.ReadInt();
		PreWeight = _buf.ReadInt();
		Equip = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num7][];
		for (int num8 = 0; num8 < num7; num8++)
		{
			int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num9];
			for (int num10 = 0; num10 < num9; num10++)
			{
				int num11 = _buf.ReadInt();
				array[num10] = num11;
			}
			Condition[num8] = array;
		}
		int num12 = Math.Min(_buf.ReadSize(), _buf.Size);
		Item = new List<int>(num12);
		for (int num13 = 0; num13 < num12; num13++)
		{
			int item4 = _buf.ReadInt();
			Item.Add(item4);
		}
		RoleBaseID = _buf.ReadInt();
		SkillGroupIconID = _buf.ReadInt();
		CdTime = _buf.ReadInt();
		MainTypeTag = _buf.ReadInt();
		int num14 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShowTag = new List<int>(num14);
		for (int num15 = 0; num15 < num14; num15++)
		{
			int item5 = _buf.ReadInt();
			ShowTag.Add(item5);
		}
		ThrowType = _buf.ReadInt();
		int num16 = Math.Min(_buf.ReadSize(), _buf.Size);
		CoWeightRate = new Dictionary<int, int>(num16 * 3 / 2);
		for (int num17 = 0; num17 < num16; num17++)
		{
			int key4 = _buf.ReadInt();
			int value4 = _buf.ReadInt();
			CoWeightRate.Add(key4, value4);
		}
		int num18 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnemyWeightRate = new Dictionary<int, int>(num18 * 3 / 2);
		for (int num19 = 0; num19 < num18; num19++)
		{
			int key5 = _buf.ReadInt();
			int value5 = _buf.ReadInt();
			EnemyWeightRate.Add(key5, value5);
		}
		int num20 = Math.Min(_buf.ReadSize(), _buf.Size);
		RoleWeightRate = new Dictionary<int, int>(num20 * 3 / 2);
		for (int num21 = 0; num21 < num20; num21++)
		{
			int key6 = _buf.ReadInt();
			int value6 = _buf.ReadInt();
			RoleWeightRate.Add(key6, value6);
		}
		int num22 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnemyRoleWeightRate = new Dictionary<int, int>(num22 * 3 / 2);
		for (int num23 = 0; num23 < num22; num23++)
		{
			int key7 = _buf.ReadInt();
			int value7 = _buf.ReadInt();
			EnemyRoleWeightRate.Add(key7, value7);
		}
		MaxWeightRate = _buf.ReadInt();
	}

	public static PassiveSkillGroup DeserializePassiveSkillGroup(ByteBuf _buf)
	{
		return new PassiveSkillGroup(_buf);
	}

	public override int GetTypeId()
	{
		return -646163502;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",groupSkill:" + StringUtil.CollectionToString(GroupSkill) + ",rankFactor:" + RankFactor + ",gradeLevel:" + GradeLevel + ",skillGroupName:" + StringUtil.CollectionToString(SkillGroupName) + ",skillGroupDescribe:" + StringUtil.CollectionToString(SkillGroupDescribe) + ",skillGroupDetailedDescribe:" + StringUtil.CollectionToString(SkillGroupDetailedDescribe) + ",bdType:" + BdType + ",bdTypeDesc:" + BdTypeDesc + ",bdTypeColor:" + BdTypeColor + ",skillGroupIcon:" + SkillGroupIcon + ",exclusiveGroup:" + StringUtil.CollectionToString(ExclusiveGroup) + ",exclusiveDeal:" + ExclusiveDeal + ",prerequisiteGroup:" + StringUtil.CollectionToString(PrerequisiteGroup) + ",preDeal:" + PreDeal + ",preWeight:" + PreWeight + ",equip:" + Equip + ",Condition:" + StringUtil.CollectionToString(Condition) + ",item:" + StringUtil.CollectionToString(Item) + ",RoleBaseID:" + RoleBaseID + ",skillGroupIconID:" + SkillGroupIconID + ",cdTime:" + CdTime + ",mainTypeTag:" + MainTypeTag + ",showTag:" + StringUtil.CollectionToString(ShowTag) + ",throwType:" + ThrowType + ",coWeightRate:" + StringUtil.CollectionToString(CoWeightRate) + ",enemyWeightRate:" + StringUtil.CollectionToString(EnemyWeightRate) + ",roleWeightRate:" + StringUtil.CollectionToString(RoleWeightRate) + ",enemyRoleWeightRate:" + StringUtil.CollectionToString(EnemyRoleWeightRate) + ",maxWeightRate:" + MaxWeightRate + ",}";
	}
}
