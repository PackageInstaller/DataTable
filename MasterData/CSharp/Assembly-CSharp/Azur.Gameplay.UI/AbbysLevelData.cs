using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysLevelData : IStoreData<SCAbyssData>
{
	private struct AbyssRewardSortData
	{
		public RewardData reward;

		public int rarity;

		public int typeOrder;

		public int smallTypeOrder;
	}

	public Dictionary<AbyssModeType, List<AbbysStarRewardData>> starRewards = new Dictionary<AbyssModeType, List<AbbysStarRewardData>>();

	public Dictionary<AbyssModeType, List<AbbysStarRewardData>> starRewardsFinishDic = new Dictionary<AbyssModeType, List<AbbysStarRewardData>>();

	public Dictionary<AbyssModeType, List<AbbysLevelItemData>> levelInfo = new Dictionary<AbyssModeType, List<AbbysLevelItemData>>();

	public AbbysRotationModeBaseData rotationModeBaseData = new AbbysRotationModeBaseData();

	public Dictionary<int, bool> levelPlayUnlockAnimDic = new Dictionary<int, bool>();

	public List<AbbysChallengeData> lastRotationHeros = new List<AbbysChallengeData>();

	public AbyssModeType lastChallengeMode;

	private static List<List<string>> s_abyssRewardTypeOrder;

	public void Populate(SCAbyssData data)
	{
		if (data == null)
		{
			return;
		}
		starRewards.Clear();
		levelInfo.Clear();
		lastRotationHeros.Clear();
		SyncLevelInfo(AbyssModeType.AbyssModeNewer, data.newerModeInfoes);
		SyncLevelInfo(AbyssModeType.AbyssModePersistant, data.persistentModeInfoes);
		SyncLevelInfo(AbyssModeType.AbyssModeRotation, data.rotationModeInfoes);
		SyncStarRewardInfo(AbyssModeType.AbyssModeNewer, data.newerStarRewardInfo);
		SyncStarRewardInfo(AbyssModeType.AbyssModePersistant, data.persistentStarRewardInfo);
		SyncStarRewardInfo(AbyssModeType.AbyssModeRotation, data.rotationStarRewardInfo);
		rotationModeBaseData.rotation_id = data.rotationId;
		rotationModeBaseData.rotation_mode_end_time = data.rotationModeEndTime;
		lastChallengeMode = data.lastChallengeMode;
		if (data.lastRotationHeros != null)
		{
			for (int i = 0; i < data.lastRotationHeros.Count; i++)
			{
				AbbysChallengeData abbysChallengeData = new AbbysChallengeData();
				abbysChallengeData.Populate(data.lastRotationHeros.get_Item(i));
				abbysChallengeData.buffId = 0u;
				lastRotationHeros.Add(abbysChallengeData);
			}
		}
	}

	private static void InitAbyssRewardOrder()
	{
		if (s_abyssRewardTypeOrder != null)
		{
			return;
		}
		string text = TDGameTable.QueryString(ConstType.COMMON_REWARD_ORDER);
		if (string.IsNullOrEmpty(text))
		{
			s_abyssRewardTypeOrder = new List<List<string>>();
			return;
		}
		string[] array = text.Split(',');
		s_abyssRewardTypeOrder = new List<List<string>>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			if (array2.Length >= 2)
			{
				string[] array3 = array2[1].Split('|');
				List<string> list = new List<string>(array3.Length);
				for (int j = 0; j < array3.Length; j++)
				{
					list.Add(StringTool.Format("{0}_{1}", array2[0], array3[j]));
				}
				s_abyssRewardTypeOrder.Add(list);
			}
		}
	}

	public static List<RewardData> SortRewardsByRarity(List<RewardData> rewards)
	{
		if (rewards == null || rewards.Count < 2)
		{
			return rewards;
		}
		InitAbyssRewardOrder();
		List<AbyssRewardSortData> list = new List<AbyssRewardSortData>(rewards.Count);
		for (int i = 0; i < rewards.Count; i++)
		{
			RewardData rewardData = rewards.get_Item(i);
			int num = ((rewardData.itemType == 3) ? TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(rewardData.itemId).type : 0);
			string text = StringTool.Format("{0}_{1}", rewardData.itemType, num);
			string item = ((num == 0) ? text : StringTool.Format("{0}_0", rewardData.itemType));
			AbyssRewardSortData item2 = new AbyssRewardSortData
			{
				reward = rewardData,
				rarity = RewardUtil.GetRewardQuality(rewardData),
				typeOrder = int.MaxValue,
				smallTypeOrder = int.MaxValue
			};
			int typeOrder = int.MaxValue;
			for (int j = 0; j < s_abyssRewardTypeOrder.Count; j++)
			{
				List<string> list2 = s_abyssRewardTypeOrder.get_Item(j);
				int num2 = list2.IndexOf(text);
				if (num2 >= 0)
				{
					item2.typeOrder = j;
					item2.smallTypeOrder = num2;
				}
				if (list2.IndexOf(item) >= 0)
				{
					typeOrder = j;
				}
			}
			if (item2.typeOrder == int.MaxValue)
			{
				item2.typeOrder = typeOrder;
			}
			list.Add(item2);
		}
		list.Sort(CompareAbyssRewardByRarity);
		for (int k = 0; k < list.Count; k++)
		{
			rewards.set_Item(k, list.get_Item(k).reward);
		}
		return rewards;
	}

	private static int CompareAbyssRewardByRarity(AbyssRewardSortData a, AbyssRewardSortData b)
	{
		int num = b.rarity.CompareTo(a.rarity);
		if (num != 0)
		{
			return num;
		}
		num = a.typeOrder.CompareTo(b.typeOrder);
		if (num != 0)
		{
			return num;
		}
		num = a.smallTypeOrder.CompareTo(b.smallTypeOrder);
		if (num != 0)
		{
			return num;
		}
		return a.reward.itemId.CompareTo(b.reward.itemId);
	}

	public void GetStarRewardData(AbyssModeType mode, AbyssStarRewardInfo rewardInfo)
	{
		if (!starRewardsFinishDic.ContainsKey(mode))
		{
			starRewardsFinishDic.set_Item(mode, new List<AbbysStarRewardData>());
		}
		starRewardsFinishDic.get_Item(mode).Clear();
		if (!starRewards.ContainsKey(mode) || starRewards.get_Item(mode).Count == 0)
		{
			foreach (AbyssStarRewardNode rewardList in rewardInfo.rewardLists)
			{
				AbbysStarRewardData abbysStarRewardData = new AbbysStarRewardData();
				abbysStarRewardData.Populate(rewardList);
				starRewardsFinishDic.get_Item(mode).Add(abbysStarRewardData);
			}
			return;
		}
		for (int i = 0; i < rewardInfo.rewardLists.Count; i++)
		{
			if (i >= starRewards.get_Item(mode).Count)
			{
				AbbysStarRewardData abbysStarRewardData2 = new AbbysStarRewardData();
				abbysStarRewardData2.Populate(rewardInfo.rewardLists.get_Item(i));
				starRewardsFinishDic.get_Item(mode).Add(abbysStarRewardData2);
			}
		}
	}

	public void SyncStarRewardInfo(AbyssModeType mode, AbyssStarRewardInfo rewardInfo)
	{
		if (rewardInfo == null)
		{
			return;
		}
		GetStarRewardData(mode, rewardInfo);
		if (!starRewards.ContainsKey(mode))
		{
			starRewards.Add(mode, new List<AbbysStarRewardData>());
		}
		starRewards.get_Item(mode).Clear();
		foreach (AbyssStarRewardNode rewardList in rewardInfo.rewardLists)
		{
			AbbysStarRewardData abbysStarRewardData = new AbbysStarRewardData();
			abbysStarRewardData.Populate(rewardList);
			starRewards.get_Item(mode).Add(abbysStarRewardData);
		}
		starRewards.get_Item(mode).Sort((AbbysStarRewardData a, AbbysStarRewardData b) => a.starNum.CompareTo(b.starNum));
	}

	public void SyncLevelInfo(AbyssModeType mode, List<AbyssLevelInfo> levelList)
	{
		if (levelList == null)
		{
			return;
		}
		if (!levelInfo.ContainsKey(mode))
		{
			levelInfo.Add(mode, new List<AbbysLevelItemData>());
		}
		levelInfo.get_Item(mode).Clear();
		foreach (AbyssLevelInfo level in levelList)
		{
			AbbysLevelItemData abbysLevelItemData = new AbbysLevelItemData();
			abbysLevelItemData.Populate(level);
			levelInfo.get_Item(mode).Add(abbysLevelItemData);
		}
	}

	public void SyncSingleLevelInfo(AbyssModeType mode, AbyssLevelInfo info)
	{
		if (levelInfo == null || !levelInfo.ContainsKey(mode))
		{
			return;
		}
		foreach (AbbysLevelItemData item in levelInfo.get_Item(mode))
		{
			if (item.levelId == info.curLevel)
			{
				item.Populate(info);
				break;
			}
		}
	}

	public uint GetModeStarCount(AbyssModeType mode)
	{
		uint num = 0u;
		if (!levelInfo.ContainsKey(mode))
		{
			return num;
		}
		foreach (AbbysLevelItemData item in levelInfo.get_Item(mode))
		{
			num += item.maxStar;
		}
		return num;
	}

	public List<AbbysStarRewardData> OnGetStarRewardByModeType(AbyssModeType mode)
	{
		if (starRewards.ContainsKey(mode))
		{
			return starRewards.get_Item(mode);
		}
		return null;
	}

	public List<AbbysStarRewardData> OnGetCurStarRewardDataByModeType(AbyssModeType mode)
	{
		if (starRewardsFinishDic.ContainsKey(mode))
		{
			return starRewardsFinishDic.get_Item(mode);
		}
		return null;
	}

	public List<AbbysLevelItemData> OnGetModeInfoByModeType(AbyssModeType mode)
	{
		if (levelInfo.ContainsKey(mode))
		{
			return levelInfo.get_Item(mode);
		}
		return null;
	}

	public void SyncRotationInfo(SCAbyssGlobalView data)
	{
		if (data != null)
		{
			rotationModeBaseData.rotation_id = data.rotationId;
			rotationModeBaseData.rotation_mode_end_time = data.rotationModeEndTime;
			rotationModeBaseData.cur_level = data.curLevel;
			rotationModeBaseData.total_star = data.totalStar;
		}
	}

	public AbbysLevelItemData GetSingleLevelInfo(AbyssModeType mode, uint levelId)
	{
		if (levelId == 0)
		{
			return null;
		}
		if (levelInfo == null)
		{
			return null;
		}
		if (!levelInfo.ContainsKey(mode))
		{
			return null;
		}
		foreach (AbbysLevelItemData item in levelInfo.get_Item(mode))
		{
			if (item.levelId == levelId)
			{
				return item;
			}
		}
		return null;
	}

	public bool hasLevelPassed(int levelId)
	{
		if (levelId == 0)
		{
			return false;
		}
		if (levelInfo.Count == 0)
		{
			return false;
		}
		foreach (AbbysLevelItemData item in levelInfo.get_Item(AbyssModeType.AbyssModeNewer))
		{
			if (item.levelId == levelId)
			{
				return item.hasPass;
			}
		}
		foreach (AbbysLevelItemData item2 in levelInfo.get_Item(AbyssModeType.AbyssModePersistant))
		{
			if (item2.levelId == levelId)
			{
				return item2.hasPass;
			}
		}
		foreach (AbbysLevelItemData item3 in levelInfo.get_Item(AbyssModeType.AbyssModeRotation))
		{
			if (item3.levelId == levelId)
			{
				return item3.hasPass;
			}
		}
		return false;
	}
}
