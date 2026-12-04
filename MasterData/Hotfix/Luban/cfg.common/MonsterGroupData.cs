using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class MonsterGroupData : BeanBase
{
	public readonly int Id;

	public readonly List<int> MonsterID;

	public readonly List<int> EntryGroupID;

	public readonly List<int> MonsterNum;

	public readonly List<int> MonsterAttrConfig;

	public readonly List<int> MonsterPassiveSkillConfig;

	public readonly List<List<int>> DropItemGroupConfig;

	public readonly List<Dictionary<int, int>> HpDropItemGroupConfig;

	public const int __ID__ = 1206370770;

	public MonsterGroupData(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterID = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			MonsterID.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		EntryGroupID = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			EntryGroupID.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterNum = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			MonsterNum.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterAttrConfig = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			MonsterAttrConfig.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterPassiveSkillConfig = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			MonsterPassiveSkillConfig.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		DropItemGroupConfig = new List<List<int>>(num6);
		for (int n = 0; n < num6; n++)
		{
			int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list = new List<int>(num7);
			for (int num8 = 0; num8 < num7; num8++)
			{
				int item6 = _buf.ReadInt();
				list.Add(item6);
			}
			DropItemGroupConfig.Add(list);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		HpDropItemGroupConfig = new List<Dictionary<int, int>>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
			Dictionary<int, int> dictionary = new Dictionary<int, int>(num11 * 3 / 2);
			for (int num12 = 0; num12 < num11; num12++)
			{
				int key = _buf.ReadInt();
				int value = _buf.ReadInt();
				dictionary.Add(key, value);
			}
			HpDropItemGroupConfig.Add(dictionary);
		}
	}

	public static MonsterGroupData DeserializeMonsterGroupData(ByteBuf _buf)
	{
		return new MonsterGroupData(_buf);
	}

	public override int GetTypeId()
	{
		return 1206370770;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",monsterID:" + StringUtil.CollectionToString(MonsterID) + ",entryGroupID:" + StringUtil.CollectionToString(EntryGroupID) + ",monsterNum:" + StringUtil.CollectionToString(MonsterNum) + ",monsterAttrConfig:" + StringUtil.CollectionToString(MonsterAttrConfig) + ",monsterPassiveSkillConfig:" + StringUtil.CollectionToString(MonsterPassiveSkillConfig) + ",dropItemGroupConfig:" + StringUtil.CollectionToString(DropItemGroupConfig) + ",hpDropItemGroupConfig:" + StringUtil.CollectionToString(HpDropItemGroupConfig) + ",}";
	}
}
