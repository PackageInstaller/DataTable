using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.UI.worldExplore;
using Lens.Gameplay.UI.worldExplore.ServerData;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal static class ExplorationRewardDataBuilder
{
	public static ExplorationRewardPageData Build(int sceneId, Action<ExplorationRewardCellData> onReceive)
	{
		(int, int, int) exploreInfo = GetExploreInfo(sceneId);
		int num;
		if (exploreInfo.Item1 > 0)
		{
			(num, _, _) = exploreInfo;
		}
		else
		{
			num = sceneId;
		}
		int mapId = num;
		ExplorationRewardPageData explorationRewardPageData = new ExplorationRewardPageData
		{
			SceneId = sceneId,
			MapId = mapId,
			CurrentLevel = Mathf.Max(0, exploreInfo.Item2),
			CurrentExp = Mathf.Max(0, exploreInfo.Item3)
		};
		FillMapInfo(explorationRewardPageData);
		foreach (TDExploreMapReward item in TDExploreMapRewardTable.GetRewardsByMapId(mapId))
		{
			bool flag = IsRewardReceived(item.id, mapId);
			ExplorationRewardCellData explorationRewardCellData = new ExplorationRewardCellData
			{
				Id = item.id,
				Level = item.exploreLevel,
				Exp = item.levelUpExp,
				Reward = item.reward,
				Scan = item.scan,
				SystemUnlock = item.systemUnlock,
				SystemUnlockIcon = ((item.systemUnlockIcon.Length != 0) ? item.systemUnlockIcon[0] : string.Empty),
				SystemUnlockText = item.systemUnlockText.ToString(),
				IsReceived = flag,
				CanReceive = (explorationRewardPageData.CurrentLevel >= item.exploreLevel && !flag),
				OnReceive = onReceive
			};
			FillRewardItems(explorationRewardCellData);
			explorationRewardPageData.Rewards.Add(explorationRewardCellData);
		}
		explorationRewardPageData.NextLevelExp = TDExploreMapRewardTable.GetNextLevelUpExpByMapId(explorationRewardPageData.MapId, explorationRewardPageData.CurrentLevel, explorationRewardPageData.CurrentExp);
		return explorationRewardPageData;
	}

	public static int ParseSceneId(UIOptions options)
	{
		if (options is ExplorationRewardPageOptions explorationRewardPageOptions)
		{
			return explorationRewardPageOptions.sceneId;
		}
		return 0;
	}

	private static (int mapId, int level, int exp) GetExploreInfo(int sceneId)
	{
		(int, int, int) result = (sceneId, 0, 0);
		ExplorationMapInfoData explorationMapInfoData = StoreManager.GetStore<WorldExploreStore>()?.GetExploreInfo(sceneId);
		if (explorationMapInfoData == null)
		{
			return result;
		}
		result.Item1 = ((explorationMapInfoData.mapId > 0) ? explorationMapInfoData.mapId : sceneId);
		result.Item2 = Mathf.Max(0, explorationMapInfoData.lv);
		result.Item3 = Mathf.Max(0, explorationMapInfoData.exp);
		return result;
	}

	private static void FillMapInfo(ExplorationRewardPageData data)
	{
		TDExploreMapGroup firstGroupByMapId = TDExploreMapGroupTable.GetFirstGroupByMapId(data.MapId);
		if (firstGroupByMapId.rowOffset > 0)
		{
			data.MapName = ((firstGroupByMapId.exploreGroupName == null) ? string.Empty : firstGroupByMapId.exploreGroupName.ToString());
			data.MapImage = firstGroupByMapId.prefabSetting[0];
			data.MapImageRVector2 = new Vector2(firstGroupByMapId.prefabSettingLocation.get_Item(0), firstGroupByMapId.prefabSettingLocation.get_Item(1));
			data.PanelDesc = ((firstGroupByMapId.panelDesc == null) ? string.Empty : firstGroupByMapId.panelDesc.ToString());
			data.ScanDesc = ((firstGroupByMapId.scanDesc == null) ? string.Empty : firstGroupByMapId.scanDesc.ToString());
		}
		else
		{
			TDWorldCity data2 = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(data.MapId, showErrorTips: false);
			if (data2.rowOffset > 0)
			{
				data.MapName = ((data2.city == null) ? string.Empty : data2.city.ToString());
				data.MapImage = data2.backgroundTexturePath;
			}
		}
	}

	private static void FillRewardItems(ExplorationRewardCellData cellData)
	{
		if (!string.IsNullOrEmpty(cellData.Reward))
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(cellData.Reward);
			for (int i = 0; i < list.Count; i++)
			{
				RewardData rewardData = list.get_Item(i);
				cellData.RewardItems.Add(new CellBasicItemParams
				{
					index = i,
					itemType = rewardData.itemType,
					itemId = rewardData.itemId,
					itemNum = rewardData.itemNum,
					hasGet = cellData.IsReceived
				});
			}
		}
	}

	private static bool IsRewardReceived(int rewardId, int mapId)
	{
		return StoreManager.GetStore<WorldExploreStore>()?.GetExploreGotId(rewardId, mapId) ?? false;
	}
}
