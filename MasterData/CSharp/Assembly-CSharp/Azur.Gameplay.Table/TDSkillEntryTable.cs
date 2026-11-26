using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDSkillEntryTable : TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>
{
	private static Dictionary<(int, int), int> s_IDLevel2IndexMap;

	private static Dictionary<int, int> s_ID2MaxLevelMap;

	private static Dictionary<(int, int), TDSkillEntry> s_entryIdLevelCache;

	protected override string tableName => "skill_entry";

	protected override string fingerprint => "3113409525306f1f0fe3f678047bbda4";

	private static void TryInitIDLevel2IndexMap()
	{
		TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().EnsureDataParsed();
		if (s_IDLevel2IndexMap != null)
		{
			return;
		}
		s_IDLevel2IndexMap = new Dictionary<(int, int), int>();
		foreach (KeyValuePair<int, TDSkillEntry> item in TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance())
		{
			CreateIDLevel2IndexMap(item.Value.skillId, item.Value.skillLv, item.Value.subSkillId);
		}
	}

	private static void CreateIDLevel2IndexMap(int skillId, int skillLv, int index)
	{
		(int, int) key = (skillId, skillLv);
		s_IDLevel2IndexMap.set_Item(key, index);
	}

	public static int GetSkillIndex(int skillId, int skillLv)
	{
		TryInitIDLevel2IndexMap();
		return s_IDLevel2IndexMap.GetValueOrDefault((skillId, skillLv), 0);
	}

	public static string FormatSkillParamDisplay(string raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return raw ?? string.Empty;
		}
		string text = raw.Trim();
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return text;
		}
		if (result > 0.0 && result < 1.0)
		{
			return (result * 100.0).ToString("0.##", CultureInfo.InvariantCulture) + "%";
		}
		return text;
	}

	public static string FormatSkillParamForDescribe(string raw, Color? color = null)
	{
		string text = FormatSkillParamDisplay(raw);
		if (!color.HasValue || string.IsNullOrEmpty(text))
		{
			return text;
		}
		return "<color=#" + ColorUtility.ToHtmlStringRGBA(color.Value) + ">" + text + "</color>";
	}

	public static string GetSkillDescribe(TDSkillEntry tpl)
	{
		return BuildSkillDescribe(tpl, null);
	}

	public static string GetSkillDescribe(int id, Color c)
	{
		return GetSkillDescribe(TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetData(id), c);
	}

	public static string GetSkillDescribe(TDSkillEntry tpl, Color? c)
	{
		return BuildSkillDescribe(tpl, c);
	}

	private static string BuildSkillDescribe(TDSkillEntry tpl, Color? paramColor)
	{
		if (tpl.id == 0)
		{
			return string.Empty;
		}
		string text = tpl.skillDesc.value ?? string.Empty;
		text = text.Replace(" ", "\u00a0");
		List<LangString> skillParam = tpl.skillParam;
		if (skillParam == null || skillParam.Count == 0)
		{
			return text;
		}
		for (int i = 0; i < skillParam.Count; i++)
		{
			string text2 = "{" + i + "}";
			if (text.IndexOf(text2, StringComparison.Ordinal) < 0)
			{
				break;
			}
			string text3 = skillParam.get_Item(i)?.value;
			if (!string.IsNullOrEmpty(text3))
			{
				text = text.Replace(text2, FormatSkillParamForDescribe(text3, paramColor));
			}
		}
		return text;
	}

	public static TDSkillEntry GetTplBySkillEntryIdAndLv(int skillEntryId, int skillLv)
	{
		TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().EnsureDataParsed();
		if (s_entryIdLevelCache == null)
		{
			s_entryIdLevelCache = new Dictionary<(int, int), TDSkillEntry>();
		}
		(int, int) key = (skillEntryId, skillLv);
		if (s_entryIdLevelCache.TryGetValue(key, out var value))
		{
			return value;
		}
		foreach (KeyValuePair<int, TDSkillEntry> item in TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance())
		{
			TDSkillEntry value2 = item.Value;
			if (value2.skillEntryId == skillEntryId && value2.skillLv == skillLv)
			{
				s_entryIdLevelCache.set_Item(key, value2);
				return value2;
			}
		}
		s_entryIdLevelCache.set_Item(key, default(TDSkillEntry));
		return default;
	}

	public static TDSkillEntry GetTplBySkillIdAndLv(int skillId, int skillLv)
	{
		foreach (KeyValuePair<int, TDSkillEntry> item in TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance())
		{
			TDSkillEntry value = item.Value;
			if (value.skillId == skillId && value.skillLv == skillLv)
			{
				return value;
			}
		}
		return default;
	}

	public static List<TDSkillEntry> GetTplBySkillEntryId(int skillEntryId)
	{
		List<TDSkillEntry> list = new List<TDSkillEntry>();
		foreach (KeyValuePair<int, TDSkillEntry> item in TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance())
		{
			TDSkillEntry value = item.Value;
			if (value.skillEntryId == skillEntryId)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public static int GetMaxSkillLv(int skillEntryId)
	{
		TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().EnsureDataParsed();
		if (s_ID2MaxLevelMap != null && s_ID2MaxLevelMap.TryGetValue(skillEntryId, out var value))
		{
			return value;
		}
		value = 0;
		foreach (KeyValuePair<int, TDSkillEntry> item in TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetInstance().Reverse())
		{
			TDSkillEntry value2 = item.Value;
			if (value2.skillEntryId == skillEntryId && value2.skillLv > value)
			{
				value = value2.skillLv;
			}
		}
		if (s_ID2MaxLevelMap == null)
		{
			s_ID2MaxLevelMap = new Dictionary<int, int>();
		}
		s_ID2MaxLevelMap.set_Item(skillEntryId, value);
		return value;
	}

	protected override void ClearExtend()
	{
		s_IDLevel2IndexMap = null;
		s_ID2MaxLevelMap = null;
		s_entryIdLevelCache = null;
	}

	protected override TDSkillEntry OnGenData(TDSkillEntry data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "Id", 0 },
			{ "skillEntryId", 1 },
			{ "skillId", 2 },
			{ "subSkillId", 3 },
			{ "skillLv", 4 },
			{ "mainAttr", 5 },
			{ "icon", 6 },
			{ "skillType", 7 },
			{ "skillName", 8 },
			{ "skillCommonDesc", 9 },
			{ "skillDesc", 10 },
			{ "skillParam", 11 }
		};
	}
}
