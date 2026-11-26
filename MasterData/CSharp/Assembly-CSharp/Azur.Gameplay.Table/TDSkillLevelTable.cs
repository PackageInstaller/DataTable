using System;
using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDSkillLevelTable : TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>
{
	private Dictionary<long, string> m_SkillLevelIndex;

	protected override string tableName => "skill_level";

	protected override string fingerprint => "bb8af7f5e00c55df5f7222714db7b5c6";

	private static long MakeSkillLevelKey(int skillId, int level)
	{
		return ((long)skillId << 32) | (uint)level;
	}

	private void EnsureSkillLevelIndex()
	{
		if (m_SkillLevelIndex != null)
		{
			return;
		}
		EnsureDataParsed();
		Dictionary<long, string> dictionary = new Dictionary<long, string>(count);
		using (TableEnumerator tableEnumerator = GetEnumerator())
		{
			while (tableEnumerator.MoveNext())
			{
				TDSkillLevel value = tableEnumerator.Current.Value;
				long key = MakeSkillLevelKey(value.skillId, value.level);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, value.id);
				}
			}
		}
		m_SkillLevelIndex = dictionary;
	}

	public static TDSkillLevel GetSkillLevel(int skillId, int level)
	{
		TDSkillLevelTable instance = TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance();
		instance.EnsureSkillLevelIndex();
		if (instance.m_SkillLevelIndex.TryGetValue(MakeSkillLevelKey(skillId, level), out var value))
		{
			return TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetData(value.ToVString());
		}
		return default;
	}

	public static string GetIDBySkillAndLevel(int skillId, int level)
	{
		TDSkillLevelTable instance = TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance();
		instance.EnsureSkillLevelIndex();
		if (instance.m_SkillLevelIndex.TryGetValue(MakeSkillLevelKey(skillId, level), out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public static int GetMaxLevel(int skillId)
	{
		int num = 1;
		foreach (KeyValuePair<VString, TDSkillLevel> item in TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetInstance())
		{
			TDSkillLevel value = item.Value;
			if (skillId == value.skillId && value.level >= num && value.canUp != 0)
			{
				num = value.level;
			}
		}
		return num;
	}

	public static string GetSkillDescribe(TDSkillLevel tpl)
	{
		if (string.IsNullOrEmpty(tpl.id))
		{
			return string.Empty;
		}
		string text = tpl.skillDescribe.value ?? string.Empty;
		text = text.Replace(" ", "\u00a0");
		List<string> value = tpl.value;
		if (value == null || value.Count == 0)
		{
			return text;
		}
		for (int i = 0; i < value.Count; i++)
		{
			string text2 = "{" + i + "}";
			if (text.IndexOf(text2, StringComparison.Ordinal) < 0)
			{
				break;
			}
			string text3 = value.get_Item(i);
			if (!string.IsNullOrEmpty(text3))
			{
				text = text.Replace(text2, text3);
			}
		}
		return text;
	}

	public static string GetSkillDescribe(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return string.Empty;
		}
		return GetSkillDescribe(TDBaseTable<TDSkillLevelTable, TDSkillLevel, VString>.GetData(id.ToVString()));
	}

	protected override TDSkillLevel OnGenData(TDSkillLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
		{
			{ "id", 0 },
			{ "skillId", 1 },
			{ "level", 2 },
			{ "canUp", 3 },
			{ "gold", 4 },
			{ "item", 5 },
			{ "heroLevel", 6 },
			{ "heroRank", 7 },
			{ "subSkillId", 8 },
			{ "skillName", 9 },
			{ "coolDown", 10 },
			{ "spCost", 11 },
			{ "skillDescribe", 12 },
			{ "skillDescribeDetail", 13 },
			{ "name", 14 },
			{ "skillPowerName", 15 },
			{ "skillPower", 16 },
			{ "value", 17 },
			{ "skillSpecialDesc", 18 }
		};
	}
}
