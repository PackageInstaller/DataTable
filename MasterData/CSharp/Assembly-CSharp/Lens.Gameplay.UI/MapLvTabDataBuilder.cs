using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public static class MapLvTabDataBuilder
{
	private static readonly string[] s_RomanByDifficultLv = new string[8] { "", "I", "II", "III", "IV", "V", "VI", "VII" };

	public static List<MapLvTabData> FromWorldDifficultyCityTable(int mapId, int currentDifficultLv)
	{
		List<TDWorldDifficultyCity> list = new List<TDWorldDifficultyCity>();
		foreach (KeyValuePair<int, TDWorldDifficultyCity> item in TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance())
		{
			TDWorldDifficultyCity value = item.Value;
			if (value.mapid == mapId)
			{
				list.Add(value);
			}
		}
		list.Sort((TDWorldDifficultyCity a, TDWorldDifficultyCity b) => a.difficultLv.CompareTo(b.difficultLv));
		List<MapLvTabData> list2 = new List<MapLvTabData>(list.Count);
		foreach (TDWorldDifficultyCity item2 in list)
		{
			int difficultLv = item2.difficultLv;
			string romanNumeral = RomanNumeralForDifficultLv(difficultLv);
			string title = item2.name.value ?? "";
			string desc = item2.desc.value ?? "";
			bool isUnlocked = string.IsNullOrEmpty(item2.condition) || WorldAdapter.CheckConditionIsComplete(item2.condition, isGroup: true);
			list2.Add(new MapLvTabData(difficultLv, romanNumeral, title, difficultLv == currentDifficultLv, 0, 0, null, difficultLv, desc, isUnlocked));
		}
		return list2;
	}

	public static int SelectListIndexForDifficultLv(IReadOnlyList<MapLvTabData> tabs, int difficultLv)
	{
		if (tabs == null || tabs.Count == 0)
		{
			return 0;
		}
		for (int i = 0; i < tabs.Count; i++)
		{
			if (tabs.get_Item(i).difficultLv == difficultLv)
			{
				return i;
			}
		}
		return 0;
	}

	public static bool TryGetFirstMapId(out int mapId)
	{
		using (TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.TableEnumerator tableEnumerator = TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance().GetEnumerator())
		{
			if (tableEnumerator.MoveNext())
			{
				mapId = tableEnumerator.Current.Value.mapid;
				return true;
			}
		}
		mapId = 0;
		return false;
	}

	public static string RomanNumeralForDifficultLv(int difficultLv)
	{
		if (difficultLv > 0 && difficultLv < s_RomanByDifficultLv.Length)
		{
			return s_RomanByDifficultLv[difficultLv];
		}
		if (difficultLv <= 0)
		{
			return "";
		}
		return difficultLv.ToString();
	}
}
