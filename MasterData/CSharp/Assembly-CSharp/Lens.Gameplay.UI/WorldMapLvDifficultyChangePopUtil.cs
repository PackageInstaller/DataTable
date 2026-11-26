using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI;

public static class WorldMapLvDifficultyChangePopUtil
{
	public struct ViewData
	{
		public MapLvTabData FromTabPreview;

		public MapLvTabData ToTabPreview;

		public MapLvCompareRowViewData Enemy;

		public MapLvCompareRowViewData Potential;

		public MapLvCompareRowViewData Factor;

		public MapLvCompareRowViewData Ecology;
	}

	public static bool TryBuild(int mapId, int fromDifficultLv, int toDifficultLv, out ViewData view)
	{
		view = default;
		if (mapId <= 0)
		{
			return false;
		}
		if (!WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(mapId, fromDifficultLv, out var row))
		{
			return false;
		}
		if (!WorldMapLvDifficultyContentUtil.TryGetDifficultyRow(mapId, toDifficultLv, out var row2))
		{
			return false;
		}
		List<MapLvTabData> list = MapLvTabDataBuilder.FromWorldDifficultyCityTable(mapId, toDifficultLv);
		MapLvTabData t = null;
		MapLvTabData t2 = null;
		foreach (MapLvTabData item in list)
		{
			if (item.difficultLv == fromDifficultLv)
			{
				t = item;
			}
			if (item.difficultLv == toDifficultLv)
			{
				t2 = item;
			}
		}
		view.FromTabPreview = CloneTabWithoutCurrentBadge(t);
		view.ToTabPreview = CloneTabWithoutCurrentBadge(t2);
		BuildEnemy(row, row2, out view.Enemy);
		BuildPotential(row, row2, out view.Potential);
		BuildFactor(row, row2, toDifficultLv, out view.Factor);
		BuildEcology(row, row2, toDifficultLv, out view.Ecology);
		return true;
	}

	private static MapLvTabData CloneTabWithoutCurrentBadge(MapLvTabData t)
	{
		if (t == null)
		{
			return null;
		}
		return new MapLvTabData(t.index, t.romanNumeral, t.title, isCurrent: false, t.enemyLevelMin, t.enemyLevelMax, t.potentialLimitInfo, t.difficultLv, t.desc, t.isUnlocked);
	}

	private static void BuildEnemy(TDWorldDifficultyCity from, TDWorldDifficultyCity to, out MapLvCompareRowViewData row)
	{
		string text = to.desc.value ?? string.Empty;
		string a = from.desc.value ?? string.Empty;
		row = new MapLvCompareRowViewData
		{
			ValueText = text,
			IconPath = null,
			Arrow = ((!string.Equals(a, text, StringComparison.Ordinal)) ? MapLvCompareRowArrow.Up : MapLvCompareRowArrow.None)
		};
	}

	private static void BuildPotential(TDWorldDifficultyCity from, TDWorldDifficultyCity to, out MapLvCompareRowViewData row)
	{
		string langValue = from.petAbilityTop[0];
		string text = to.petAbilityTop[0];
		int num = WorldMapLvDifficultyContentUtil.PetAbilityRank(langValue);
		int num2 = WorldMapLvDifficultyContentUtil.PetAbilityRank(text);
		row = new MapLvCompareRowViewData
		{
			ValueText = null,
			IconPath = text,
			Arrow = ((num2 > num) ? MapLvCompareRowArrow.Up : ((num2 < num) ? MapLvCompareRowArrow.Down : MapLvCompareRowArrow.None))
		};
	}

	private static void BuildFactor(TDWorldDifficultyCity from, TDWorldDifficultyCity to, int toLv, out MapLvCompareRowViewData row)
	{
		HashSet<int> hashSet = WorldMapLvDifficultyContentUtil.CollectGeneIdsFromDnaPoolList(from.dnaPoolList);
		HashSet<int> hashSet2 = WorldMapLvDifficultyContentUtil.CollectGeneIdsFromDnaPoolList(to.dnaPoolList);
		bool flag = false;
		foreach (int item in hashSet2)
		{
			if (!hashSet.Contains(item))
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		foreach (int item2 in hashSet)
		{
			if (!hashSet2.Contains(item2))
			{
				flag2 = true;
				break;
			}
		}
		MapLvTabDataBuilder.RomanNumeralForDifficultLv(toLv);
		row = new MapLvCompareRowViewData
		{
			ValueText = null,
			IconPath = null,
			Arrow = (flag ? MapLvCompareRowArrow.Up : (flag2 ? MapLvCompareRowArrow.Down : MapLvCompareRowArrow.None))
		};
	}

	private static void BuildEcology(TDWorldDifficultyCity from, TDWorldDifficultyCity to, int toLv, out MapLvCompareRowViewData row)
	{
		List<int> list = WorldMapLvDifficultyContentUtil.ReadAddPetIds(from);
		List<int> list2 = WorldMapLvDifficultyContentUtil.ReadAddPetIds(to);
		HashSet<int> hashSet = new HashSet<int>(list);
		HashSet<int> hashSet2 = new HashSet<int>(list2);
		bool flag = false;
		foreach (int item in list2)
		{
			if (!hashSet.Contains(item))
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		foreach (int item2 in list)
		{
			if (!hashSet2.Contains(item2))
			{
				flag2 = true;
				break;
			}
		}
		MapLvTabDataBuilder.RomanNumeralForDifficultLv(toLv);
		row = new MapLvCompareRowViewData
		{
			ValueText = null,
			IconPath = null,
			Arrow = (flag ? MapLvCompareRowArrow.Up : (flag2 ? MapLvCompareRowArrow.Down : MapLvCompareRowArrow.None))
		};
	}
}
