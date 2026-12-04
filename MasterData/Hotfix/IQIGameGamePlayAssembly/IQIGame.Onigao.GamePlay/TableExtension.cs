using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public static class TableExtension
{
	public static int CountList(this TbCfgEquipSkin tbCfg, int itemCid)
	{
		if (tbCfg.itemIdList.TryGetValue(itemCid, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public static CfgEquipSkin GetCfg(this TbCfgEquipSkin tbCfg, int itemCid, int index)
	{
		if (tbCfg.itemIdList.TryGetValue(itemCid, out var value))
		{
			if (index >= value.Count)
			{
				return null;
			}
			return tbCfg.Get(value.get_Item(index));
		}
		LogGame.LogWarning($"没有找到CfgEquipSkin itemCid = {itemCid}, index = {index}");
		return null;
	}

	public static IReadOnlyList<int> GetCfgs(this TbCfgEquipSkin tbCfg, int itemCid)
	{
		if (tbCfg.itemIdList.TryGetValue(itemCid, out var value))
		{
			return value;
		}
		return null;
	}

	public static CfgEquipStar MaxCfg(this TbCfgEquipStar tbCfg, int itemCid)
	{
		if (tbCfg.itemIdStarMap.TryGetValue(itemCid, out var value))
		{
			int num = -1;
			int num2 = -1;
			foreach (KeyValuePair<int, int> item in value)
			{
				if (num < item.Key)
				{
					num = item.Key;
					num2 = item.Value;
				}
			}
			if (num2 != -1)
			{
				return tbCfg.Get(num2);
			}
		}
		return null;
	}

	public static CfgEquipStar GetCfg(this TbCfgEquipStar tbCfg, int itemCid, int star)
	{
		if (tbCfg.itemIdStarMap.TryGetValue(itemCid, out var value) && value.TryGetValue(star, out var value2))
		{
			return tbCfg.Get(value2);
		}
		LogGame.LogWarning($"没有找到CfgEquipStar itemCid = {itemCid}, star = {star}");
		return null;
	}

	public static CfgSkillLevel MaxCfg(this TbCfgSkillLevel tbCfg, int skillCid)
	{
		if (tbCfg.skillIdLvMap.TryGetValue(skillCid, out var value))
		{
			int num = -1;
			int num2 = -1;
			foreach (KeyValuePair<int, int> item in value)
			{
				if (num < item.Key)
				{
					num = item.Key;
					num2 = item.Value;
				}
			}
			if (num2 != -1)
			{
				return tbCfg.Get(num2);
			}
		}
		return null;
	}

	public static CfgSkillLevel GetCfg(this TbCfgSkillLevel tbCfg, int skillCid, int skillLv, bool getLv1IfNotFound = false)
	{
		if (tbCfg.skillIdLvMap.TryGetValue(skillCid, out var value) && value.TryGetValue(skillLv, out var value2))
		{
			return tbCfg.Get(value2);
		}
		LogGame.LogError($"没有找到CfgSkillLevel skillId = {skillCid}, skillLv = {skillLv}");
		if (getLv1IfNotFound)
		{
			return tbCfg.GetCfg(skillCid, 1);
		}
		return null;
	}

	public static CfgHeroStar MaxCfg(this TbCfgHeroStar tbCfg, int heroCid)
	{
		if (tbCfg.heroIdStarMap.TryGetValue(heroCid, out var value))
		{
			int num = -1;
			int num2 = -1;
			foreach (KeyValuePair<int, int> item in value)
			{
				if (num < item.Key)
				{
					num = item.Key;
					num2 = item.Value;
				}
			}
			if (num2 != -1)
			{
				return tbCfg.Get(num2);
			}
		}
		return null;
	}

	public static CfgHeroStar GetCfg(this TbCfgHeroStar tbCfg, int heroCid, int star)
	{
		if (tbCfg.heroIdStarMap.TryGetValue(heroCid, out var value) && value.TryGetValue(star, out var value2))
		{
			return tbCfg.Get(value2);
		}
		LogGame.LogWarning($"没有找到CfgHeroStar heroCid = {heroCid}, star = {star}");
		return null;
	}

	public static int GetDefaultBigStar(this CfgHero cfgHero)
	{
		return TableCenter.heroStar.GetCfg(cfgHero.Id, cfgHero.DefaultStar)?.BigStar ?? 0;
	}

	public static int GetEquivalentQuality(this CfgHero cfgHero)
	{
		return cfgHero.GetDefaultBigStar() + 2;
	}

	public static IReadOnlyList<int> GetCfgIdDictByBigStar(this TbCfgHeroStar tbCfg, int heroCid, int bigStar)
	{
		if (tbCfg.heroIdBigStarIdList.TryGetValue(heroCid, out var value) && value.TryGetValue(bigStar, out var value2))
		{
			return value2;
		}
		LogGame.LogWarning($"没有找到BigStar配置 heroCid = {heroCid}, bigStar = {bigStar}");
		return null;
	}

	public static CfgHeroAwaken MaxCfg(this TbCfgHeroAwaken tbCfg, int heroCid)
	{
		if (tbCfg.heroIdAwakenLvMap.TryGetValue(heroCid, out var value))
		{
			int num = -1;
			int num2 = -1;
			foreach (KeyValuePair<int, int> item in value)
			{
				if (num < item.Key)
				{
					num = item.Key;
					num2 = item.Value;
				}
			}
			if (num2 != -1)
			{
				return tbCfg.Get(num2);
			}
		}
		return null;
	}

	public static CfgHeroAwaken GetCfg(this TbCfgHeroAwaken tbCfg, int heroCid, int awakenLv)
	{
		if (tbCfg.heroIdAwakenLvMap.TryGetValue(heroCid, out var value) && value.TryGetValue(awakenLv, out var value2))
		{
			return tbCfg.Get(value2);
		}
		LogGame.LogWarning($"没有找到CfgHeroAwaken heroCid = {heroCid}, awakenLv = {awakenLv}");
		return null;
	}

	public static CfgPortablePart GetCfgByItemIdAndPartId(this TbCfgPortablePart tbCfg, int itemId, int partId)
	{
		if (tbCfg.portablItemPartMap.TryGetValue(itemId, out var value) && value.TryGetValue(partId, out var value2))
		{
			return tbCfg.Get(value2);
		}
		LogGame.LogWarning($"没有找到CfgPortablePart itemId = {itemId}, partId = {partId}");
		return null;
	}

	public static IReadOnlyList<int> GetMallMainTypes(this TbCfgMallType tbCfg, MallOriginalType originalType)
	{
		if (tbCfg.MallFuncTypeMap.TryGetValue(originalType, out var value))
		{
			List<int> list = ListPool<int>.Get();
			foreach (int key in value.Keys)
			{
				if (!list.Contains(key))
				{
					list.Add(key);
				}
			}
			int[] result = list.ToArray();
			ListPool<int>.Put(list);
			return result;
		}
		return Array.Empty<int>();
	}

	public static IReadOnlyList<int> GetMallSubTypeCids(this TbCfgMallType tbCfg, MallOriginalType originalType, int mainType)
	{
		if (tbCfg.MallFuncTypeMap.TryGetValue(originalType, out var value) && value.TryGetValue(mainType, out var value2))
		{
			return value2;
		}
		return Array.Empty<int>();
	}

	public static IReadOnlyList<int> GetCids(this TbCfgHeroFateTrajectory tbCfg, int heroCid, int group)
	{
		if (tbCfg.heroIdGroupIdList.TryGetValue(heroCid, out var value) && value.TryGetValue(group, out var value2))
		{
			return value2;
		}
		return Array.Empty<int>();
	}

	public static CfgHeroFateTrajectory GetCfg(this TbCfgHeroFateTrajectory tbCfg, int heroCid, int stage)
	{
		if (tbCfg.heroIdStageMap.TryGetValue(heroCid, out var value) && value.TryGetValue(stage, out var value2))
		{
			return tbCfg.Get(value2);
		}
		LogGame.LogWarning($"没有找到CfgHeroFateTrajectoryn heroCid = {heroCid}, stage = {stage}");
		return null;
	}

	public static int MaxStage(this TbCfgHeroFateTrajectory tbCfg, int heroCid)
	{
		if (tbCfg.heroIdStageMap.TryGetValue(heroCid, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public static CfgGift GetByItemId(this TbCfgGift tbCfg, int itemID)
	{
		if (tbCfg.itemIdMap.TryGetValue(itemID, out var value))
		{
			return tbCfg.Get(value);
		}
		return null;
	}

	public static IReadOnlyList<CfgDatingEvents> GetEventsBySoulPlace(this TbCfgDatingEvents tbCfg, int soulId, int placeId)
	{
		if (tbCfg == null || !tbCfg.DatingSoulPlaceList.TryGetValue(soulId, out var value) || !value.TryGetValue(placeId, out var value2))
		{
			return Array.Empty<CfgDatingEvents>();
		}
		List<CfgDatingEvents> list = new List<CfgDatingEvents>(value2.Count);
		foreach (int item in value2)
		{
			CfgDatingEvents withoutError = tbCfg.GetWithoutError(item);
			if (withoutError != null)
			{
				list.Add(withoutError);
			}
		}
		return list;
	}

	public static IReadOnlyList<CfgRankRewards> GetRewardsByRankId(this TbCfgRankRewards tbCfg, int rankId)
	{
		if (tbCfg == null || !tbCfg.rankIdList.TryGetValue(rankId, out var value))
		{
			return Array.Empty<CfgRankRewards>();
		}
		List<CfgRankRewards> list = new List<CfgRankRewards>(value.Count);
		foreach (int item in value)
		{
			CfgRankRewards withoutError = tbCfg.GetWithoutError(item);
			if (withoutError != null)
			{
				list.Add(withoutError);
			}
		}
		list.Sort(CompareRankRewards);
		return list;
	}

	private static int CompareRankRewards(CfgRankRewards a, CfgRankRewards b)
	{
		int num = a.RankType.CompareTo(b.RankType);
		if (num != 0)
		{
			return num;
		}
		int num2 = a.RankLowerLimit.CompareTo(b.RankLowerLimit);
		if (num2 != 0)
		{
			return num2;
		}
		return a.RankUpperLimit.CompareTo(b.RankUpperLimit);
	}

	public static int GetParent(this CfgQuest quest)
	{
		if (TableCenter.quest.child2ParentMap.TryGetValue(quest.Id, out var value))
		{
			return value;
		}
		return 0;
	}

	public static int GetSkillCd(this CfgSkill cfgSkill, int lv)
	{
		IReadOnlyList<int> coolDown = cfgSkill.CoolDown;
		if (coolDown.Count <= 0)
		{
			return 0;
		}
		if (coolDown.Count < 2)
		{
			return coolDown.get_Item(0);
		}
		int num = 0;
		int result = 0;
		for (int i = 0; i < coolDown.Count - 1; i += 2)
		{
			if (coolDown.get_Item(i) <= lv && num < coolDown.get_Item(i))
			{
				result = coolDown.get_Item(i + 1);
			}
			else if (coolDown.get_Item(i) > lv)
			{
				break;
			}
		}
		return result;
	}

	public static int GetActualSaveId(this CfgEntityAnimAction cfgEntityAnimAction)
	{
		if (cfgEntityAnimAction.SaveId == 0)
		{
			return cfgEntityAnimAction.Id;
		}
		if (cfgEntityAnimAction.SaveId == -1)
		{
			return 0;
		}
		return cfgEntityAnimAction.SaveId;
	}
}
