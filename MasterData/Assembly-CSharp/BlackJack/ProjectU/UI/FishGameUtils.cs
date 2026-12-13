using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class FishGameUtils
{
	public const string rarity_SSR = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFishImage_ABS/diaoyu_16.png@diaoyu_16";

	public const string rarity_SR = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFishImage_ABS/diaoyu_17.png@diaoyu_17";

	public const string rarity_R = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFishImage_ABS/diaoyu_18.png@diaoyu_18";

	public const string DiaoYuPrefab = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/diaoyu_ABS/Chunjie_diaoyu_Graphic_Prefab.prefab";

	public const string ShuiBoPrefab = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/diaoyu_ABS/Chunjie_shuibo_bg_Graphic_Prefab.prefab";

	public static int GetCurrentGameId()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			return projectUPlayerContext.GamePlayer._0024AuD();
		}
		return 0;
	}

	public static Sprite GetFishSpriteByRarity(Rarity _1)
	{
		string text = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFishImage_ABS/diaoyu_18.png@diaoyu_18";
		switch (_1)
		{
		case Rarity.Rarity_SSR:
			text = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFishImage_ABS/diaoyu_16.png@diaoyu_16";
			break;
		case Rarity.Rarity_SR:
			text = "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFishImage_ABS/diaoyu_17.png@diaoyu_17";
			break;
		}
		return AssetUtility.GetSprite(text);
	}

	public static int FishSortFunction(int _1, int _1)
	{
		ConfigDataFishInfo configDataFishInfo = ConfigDataLoader.Instance.GetConfigDataFishInfo(_1);
		ConfigDataFishInfo configDataFishInfo2 = ConfigDataLoader.Instance.GetConfigDataFishInfo(_1);
		if (configDataFishInfo == null || configDataFishInfo2 == null)
		{
			return -1;
		}
		if (configDataFishInfo.Rarity != configDataFishInfo2.Rarity)
		{
			return configDataFishInfo2.Rarity - configDataFishInfo.Rarity;
		}
		if (configDataFishInfo.Score != configDataFishInfo2.Score)
		{
			return configDataFishInfo2.Score - configDataFishInfo.Score;
		}
		return configDataFishInfo2.ID - configDataFishInfo.ID;
	}

	public static void UpdateRedPoint()
	{
		bool flag = IsActivityAchievementShowRedPoint();
		if (!FestivalUtility.CheckActivityOpenBetweenStartAndRewardEnd(OperationalActivityType.OperationalActivityType_Fish, _1: false))
		{
			Singleton<RedPointSystem>.Instance._0024Vpb(RedPointSystem.E_UIList.E_MAIN_FishGame);
			return;
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_FishGame_ACH, flag ? 1 : 0);
		ConfigDataFishGameInfo configDataFishGameInfo = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(GetCurrentGameId());
		for (int i = 0; i < configDataFishGameInfo.InitGroupInfoId.Count; i++)
		{
			int num = configDataFishGameInfo.InitGroupInfoId.get_Item(i);
			bool flag2 = GameStaticVar.gamePlayer._0024Wwd(num);
			int  = 0;
			bool flag3 = GameStaticVar.gamePlayer._0024auD(num, 0, EnumerableEmptyRefs.EmptyListInts, out );
			bool flag4 = LocalUserConfig.Instance.Data.FishLevelIds != null && !LocalUserConfig.Instance.Data.FishLevelIds.Contains(num);
			if (!flag2 & flag3 & flag4)
			{
				string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FishGame_LEVEL_ID), num);
				Singleton<RedPointSystem>.Instance._0024ppb(text, 1);
			}
			else
			{
				string text2 = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FishGame_LEVEL_ID), num);
				Singleton<RedPointSystem>.Instance._0024ppb(text2, 0);
			}
		}
	}

	public static bool IsActivityAchievementShowRedPoint()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataFishGameInfo configDataFishGameInfo = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(GetCurrentGameId());
		if (configDataFishGameInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		foreach (int task in configDataFishGameInfo.TaskList)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(task);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024RHe() != null && iLBGamePlayerProcessingMissionBase._0024tHe())
			{
				return true;
			}
		}
		return false;
	}
}
