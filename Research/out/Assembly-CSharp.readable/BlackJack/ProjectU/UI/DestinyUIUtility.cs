using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class DestinyUIUtility
{
	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public static ConfigDataCharacterStargazingInfo GetStarGazingInfoCfgByCharID(int p1)
	{
		return GetStarGazingInfoCfgByCharCfg(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1));
	}

	public static ConfigDataCharacterStargazingInfo GetStarGazingInfoCfgByCharCfg(ConfigDataCharacterInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p1.ID);
		}
		return null;
	}

	public static void UpdateAllRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024dqb(RedPointSystem.E_UIList.E_MAIN_DESTINY);
		int p = 0;
		if (!PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out p))
		{
			return;
		}
		foreach (CharInstanceInfo ownedCharacter in PlayerContext.GetOwnedCharacters())
		{
			if (UpdateRedPointState(ownedCharacter.m_charId, p2: false))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DESTINY, 1);
				break;
			}
		}
	}

	public static bool UpdateRedPointState(int p1, bool p2 = true)
	{
		bool flag = false;
		if (PlayerContext.GamePlayer._0024bOD(p1, out var _))
		{
			if (p2)
			{
				Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_DESTINY_FOOTPRINT, p1), 1);
			}
			flag = true;
		}
		if (!flag)
		{
			flag = UpdateAchieveRedPointState(p1, p2);
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DESTINY_TOASTRO, 0);
		return flag;
	}

	public static bool UpdateAchieveRedPointState(int p1, bool p2 = true)
	{
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(p1);
		if (configDataCharacterFootprintAchievementInfo == null)
		{
			return false;
		}
		IStaticActor staticActor = PlayerContext.GamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (configDataCharacterFootprintAchievementInfo.AchieveLevel > staticActor._0024WgC())
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < configDataCharacterFootprintAchievementInfo.AchievementGroups.Count; i++)
		{
			ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(configDataCharacterFootprintAchievementInfo.AchievementGroups.get_Item(i));
			bool flag = false;
			if (configDataFootprintAchievementGroupInfo == null)
			{
				break;
			}
			flag = CheckAchievRedPoint(configDataFootprintAchievementGroupInfo, staticActor);
			if (p2)
			{
				Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_DESTINY_FOOTPRINT, i), flag ? 1 : 0);
			}
			if (flag)
			{
				result = true;
			}
		}
		return result;
	}

	public static bool UpdateStarUpRedPointState(int p1)
	{
		bool flag = false;
		if (!PlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_CharacterStarUp, p1))
		{
			flag = CheckStargazingUpgrade(p1);
		}
		if (!flag)
		{
			IStaticActor staticActor = PlayerContext.GamePlayer._0024snD(p1);
			if (staticActor == null)
			{
				return false;
			}
			ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(p1);
			if (configDataCharacterStargazingLevelRewardInfo != null)
			{
				for (int i = 0; i < configDataCharacterStargazingLevelRewardInfo.RewardInfo.Count; i++)
				{
					if (!staticActor._0024zLd(configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(i).TotalLevel) && configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(i).TotalLevel <= staticActor._0024yLd())
					{
						flag = true;
						break;
					}
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DESTINY_TOASTRO, flag ? 1 : 0);
		return flag;
	}

	private static bool CheckAchievRedPoint(ConfigDataFootprintAchievementGroupInfo p1, IStaticActor p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (int achievement in p1.Achievements)
		{
			ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = p2._0024mLd(achievement);
			if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024GLd() && !iLBStaticActorProcessingAchievement._0024hLd())
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsAchComplete(ConfigDataCharacterAchievementInfo p1, IStaticActor p2)
	{
		if (p1 == null)
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = p2._0024mLd(p1.ID);
		if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024GLd())
		{
			return true;
		}
		return false;
	}

	public static void SaveTicketTipLocalData()
	{
		GameStaticVar.gamePlayer?._0024AAD(GameFunctionType.GameFunctionType_CharacterStargazingUI, 1001, 1);
	}

	public static bool IsSkipTicketTip()
	{
		int p;
		return GameStaticVar.gamePlayer?._0024BAD(GameFunctionType.GameFunctionType_CharacterStargazingUI, 1001, out p) ?? true;
	}

	private static bool CheckStargazingUpgrade(int p1)
	{
		IStaticActor staticActor = PlayerContext.GamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (GetStarGazingInfoCfgByCharID(p1) == null)
		{
			return false;
		}
		foreach (CharacterStargazingStepInfo item in staticActor._0024cOC())
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId);
			if (configDataCharacterStargazingStepInfo == null)
			{
				continue;
			}
			int p2 = 0;
			if (!staticActor._0024TLd(configDataCharacterStargazingStepInfo.ID, out p2))
			{
				continue;
			}
			int num = staticActor._0024wLd(configDataCharacterStargazingStepInfo.ID);
			ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024VLd(configDataCharacterStargazingStepInfo.ID, num + 1);
			if (configDataCharacterStargazingLevelInfo == null || configDataCharacterStargazingLevelInfo.Footprint > staticActor._0024NLd())
			{
				continue;
			}
			for (int i = 0; i < configDataCharacterStargazingLevelInfo.Materials.Count; i++)
			{
				if (configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemType == ItemType.ItemType_Currency)
				{
					if (configDataCharacterStargazingLevelInfo.Materials.get_Item(i).Count > PlayerContext.GamePlayer._0024ckD((CurrencyType)configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemId))
					{
						return false;
					}
				}
				else if (configDataCharacterStargazingLevelInfo.Materials.get_Item(i).Count > PlayerContext.GamePlayer._0024Sud(configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemId, configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemType))
				{
					return false;
				}
			}
			return true;
		}
		foreach (CharacterStargazingStepInfo item2 in staticActor._0024dOC())
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item2.StepId);
			if (configDataCharacterStargazingStepInfo2 == null)
			{
				continue;
			}
			int p3 = 0;
			if (!staticActor._0024Amd(configDataCharacterStargazingStepInfo2.ID, out p3))
			{
				continue;
			}
			int level = item2.Level;
			ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = staticActor._0024VLd(configDataCharacterStargazingStepInfo2.ID, level + 1);
			if (configDataCharacterStargazingLevelInfo2 == null || configDataCharacterStargazingLevelInfo2.Footprint > staticActor._0024NLd())
			{
				continue;
			}
			for (int j = 0; j < configDataCharacterStargazingLevelInfo2.Materials.Count; j++)
			{
				if (configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemType == ItemType.ItemType_Currency)
				{
					if (configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).Count > PlayerContext.GamePlayer._0024ckD((CurrencyType)configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemId))
					{
						return false;
					}
				}
				else if (configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).Count > PlayerContext.GamePlayer._0024Sud(configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemId, configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemType))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
