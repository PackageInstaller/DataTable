using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class DestinyUIUtility
{
	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public static ConfigDataCharacterStargazingInfo GetStarGazingInfoCfgByCharID(int _1)
	{
		return GetStarGazingInfoCfgByCharCfg(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1));
	}

	public static ConfigDataCharacterStargazingInfo GetStarGazingInfoCfgByCharCfg(ConfigDataCharacterInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1.ID);
		}
		return null;
	}

	public static void UpdateAllRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024Vpb(RedPointSystem.E_UIList.E_MAIN_DESTINY);
		int  = 0;
		if (!PlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out ))
		{
			return;
		}
		foreach (CharInstanceInfo ownedCharacter in PlayerContext.GetOwnedCharacters())
		{
			if (UpdateRedPointState(ownedCharacter.m_charId, _1: false))
			{
				Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_DESTINY, 1);
				break;
			}
		}
	}

	public static bool UpdateRedPointState(int _1, bool _1 = true)
	{
		bool flag = false;
		if (PlayerContext.GamePlayer._0024znD(_1, out var _))
		{
			if (_1)
			{
				Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_DESTINY_FOOTPRINT, _1), 1);
			}
			flag = true;
		}
		if (!flag)
		{
			flag = UpdateAchieveRedPointState(_1, _1);
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_DESTINY_TOASTRO, 0);
		return flag;
	}

	public static bool UpdateAchieveRedPointState(int _1, bool _1 = true)
	{
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(_1);
		if (configDataCharacterFootprintAchievementInfo == null)
		{
			return false;
		}
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (configDataCharacterFootprintAchievementInfo.AchieveLevel > staticActor._0024bFC())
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
			if (_1)
			{
				Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_DESTINY_FOOTPRINT, i), flag ? 1 : 0);
			}
			if (flag)
			{
				result = true;
			}
		}
		return result;
	}

	public static bool UpdateStarUpRedPointState(int _1)
	{
		bool flag = false;
		if (!PlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_CharacterStarUp, _1))
		{
			flag = CheckStargazingUpgrade(_1);
		}
		if (!flag)
		{
			IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(_1);
			if (staticActor == null)
			{
				return false;
			}
			ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(_1);
			if (configDataCharacterStargazingLevelRewardInfo != null)
			{
				for (int i = 0; i < configDataCharacterStargazingLevelRewardInfo.RewardInfo.Count; i++)
				{
					if (!staticActor._0024xKd(configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(i).TotalLevel) && configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(i).TotalLevel <= staticActor._0024wKd())
					{
						flag = true;
						break;
					}
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_DESTINY_TOASTRO, flag ? 1 : 0);
		return flag;
	}

	private static bool CheckAchievRedPoint(ConfigDataFootprintAchievementGroupInfo _1, IStaticActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (int achievement in _1.Achievements)
		{
			ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _1._0024kKd(achievement);
			if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024EKd() && !iLBStaticActorProcessingAchievement._0024fKd())
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsAchComplete(ConfigDataCharacterAchievementInfo _1, IStaticActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _1._0024kKd(_1.ID);
		if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024EKd())
		{
			return true;
		}
		return false;
	}

	public static void SaveTicketTipLocalData()
	{
		GameStaticVar.gamePlayer?._0024Yzd(GameFunctionType.GameFunctionType_CharacterStargazingUI, 1001, 1);
	}

	public static bool IsSkipTicketTip()
	{
		int ;
		return GameStaticVar.gamePlayer?._0024Zzd(GameFunctionType.GameFunctionType_CharacterStargazingUI, 1001, out ) ?? true;
	}

	private static bool CheckStargazingUpgrade(int _1)
	{
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (GetStarGazingInfoCfgByCharID(_1) == null)
		{
			return false;
		}
		foreach (CharacterStargazingStepInfo item in staticActor._0024DNC())
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId);
			if (configDataCharacterStargazingStepInfo == null)
			{
				continue;
			}
			int _2 = 0;
			if (!staticActor._0024RKd(configDataCharacterStargazingStepInfo.ID, out _2))
			{
				continue;
			}
			int num = staticActor._0024uKd(configDataCharacterStargazingStepInfo.ID);
			ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024TKd(configDataCharacterStargazingStepInfo.ID, num + 1);
			if (configDataCharacterStargazingLevelInfo == null || configDataCharacterStargazingLevelInfo.Footprint > staticActor._0024LKd())
			{
				continue;
			}
			for (int i = 0; i < configDataCharacterStargazingLevelInfo.Materials.Count; i++)
			{
				if (configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemType == ItemType.ItemType_Currency)
				{
					if (configDataCharacterStargazingLevelInfo.Materials.get_Item(i).Count > PlayerContext.GamePlayer._0024ajD((CurrencyType)configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemId))
					{
						return false;
					}
				}
				else if (configDataCharacterStargazingLevelInfo.Materials.get_Item(i).Count > PlayerContext.GamePlayer._0024Qtd(configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemId, configDataCharacterStargazingLevelInfo.Materials.get_Item(i).ItemType))
				{
					return false;
				}
			}
			return true;
		}
		foreach (CharacterStargazingStepInfo item2 in staticActor._0024ENC())
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item2.StepId);
			if (configDataCharacterStargazingStepInfo2 == null)
			{
				continue;
			}
			int _3 = 0;
			if (!staticActor._0024YKd(configDataCharacterStargazingStepInfo2.ID, out _3))
			{
				continue;
			}
			int level = item2.Level;
			ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = staticActor._0024TKd(configDataCharacterStargazingStepInfo2.ID, level + 1);
			if (configDataCharacterStargazingLevelInfo2 == null || configDataCharacterStargazingLevelInfo2.Footprint > staticActor._0024LKd())
			{
				continue;
			}
			for (int j = 0; j < configDataCharacterStargazingLevelInfo2.Materials.Count; j++)
			{
				if (configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemType == ItemType.ItemType_Currency)
				{
					if (configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).Count > PlayerContext.GamePlayer._0024ajD((CurrencyType)configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemId))
					{
						return false;
					}
				}
				else if (configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).Count > PlayerContext.GamePlayer._0024Qtd(configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemId, configDataCharacterStargazingLevelInfo2.Materials.get_Item(j).ItemType))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
