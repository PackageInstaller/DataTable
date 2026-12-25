using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public static class WuDaoCupUtility
{
	private static int MaxProsperityLevel = -1;

	public const string PrefabRootPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/";

	public const string MainPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiMainUIPrefab.prefab";

	public const string DifficultySelectionPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiDifficultySelectionUIPrefab.prefab";

	public const string FightPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiFightUIPrefab.prefab";

	public const string ChallengePrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiChallengeUIPrefab.prefab";

	public const string ProsperityLevelUpPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiShengShiUIPrefab.prefab";

	public const string ChampionSetPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiLeiTaiUIPrefab.prefab";

	public const string RewardDetailPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuDaoHuiPrefab_ABS/WuDaoHuiShengShiRewardUIPrefab.prefab";

	public static bool IsFuncOpen(bool p1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_WuDaoCup, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WuDaoCup);
			}
			return false;
		}
		return true;
	}

	public static ConfigDataWuDaoCupEntryInfo GetOpenEntryConfig(int p1 = 0, bool p2 = false)
	{
		if (!IsFuncOpen(p2))
		{
			return null;
		}
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return null;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = null;
		if (p1 > 0)
		{
			configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(p1);
		}
		else
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_WuDaoCup);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
			{
				configDataWuDaoCupEntryInfo = gamePlayer._0024WyB(iLBOperationalActivityBase._0024eke());
			}
		}
		if (configDataWuDaoCupEntryInfo == null)
		{
			Dictionary<int, ConfigDataWuDaoCupEntryInfo> allConfigDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataWuDaoCupEntryInfo();
			if (allConfigDataWuDaoCupEntryInfo != null)
			{
				foreach (KeyValuePair<int, ConfigDataWuDaoCupEntryInfo> item in allConfigDataWuDaoCupEntryInfo)
				{
					ConfigDataWuDaoCupEntryInfo value = item.Value;
					if (value != null && gamePlayer._0024tyB(value.ID, out var _))
					{
						configDataWuDaoCupEntryInfo = value;
						break;
					}
				}
			}
		}
		if (configDataWuDaoCupEntryInfo == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return null;
		}
		if (!gamePlayer._0024tyB(configDataWuDaoCupEntryInfo.ID, out var p4))
		{
			if (p2)
			{
				CommonUtility.ShowErrorCodeStringInfo(p4);
			}
			return null;
		}
		return configDataWuDaoCupEntryInfo;
	}

	public static WuDaoCupEntryInfo GetPlayerEntryInfo(int p1)
	{
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return null;
		}
		IEnumerable<WuDaoCupEntryInfo> enumerable = gamePlayer._0024mlB();
		if (enumerable == null)
		{
			return null;
		}
		foreach (WuDaoCupEntryInfo item in enumerable)
		{
			if (item != null && item.EntryId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public static int GetCurrentDifficulty(int p1)
	{
		return GetPlayerEntryInfo(p1)?.CurrentDifficulty ?? 0;
	}

	public static int GetProsperityLevel(int p1)
	{
		return (GameStaticVar.gamePlayer as GamePlayer)?._0024llB(p1) ?? 1;
	}

	public static bool HasAnyProgress(int p1)
	{
		return GetPlayerEntryInfo(p1)?._0024rNb() ?? false;
	}

	public static int GetDefaultDifficulty(ConfigDataWuDaoCupEntryInfo p1)
	{
		if (p1 == null || p1.Difficulties == null || p1.Difficulties.Count == 0)
		{
			return 0;
		}
		int num = GameStaticVar.gamePlayer._0024wjD();
		int num2 = p1.Difficulties.get_Item(0);
		foreach (int difficulty in p1.Difficulties)
		{
			if (difficulty <= num && difficulty > num2)
			{
				num2 = difficulty;
			}
		}
		return num2;
	}

	public static bool IsChallengeUnlocked(int p1, ConfigDataWuDaoCupEntryInfo p2, ConfigDataWuDaoCupSectInfo p3 = null)
	{
		int currentDifficulty = GetCurrentDifficulty(p1);
		if (p2 == null || currentDifficulty <= 0)
		{
			return false;
		}
		RepeatedField<int> repeatedField = ((p3 != null && p3.PreSectIds != null && p3.PreSectIds.Count > 0) ? p3.PreSectIds : p2.SectIds);
		GamePlayer gamePlayer = GameStaticVar.gamePlayer as GamePlayer;
		foreach (int item in repeatedField)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(item);
			if (configDataWuDaoCupSectInfo != null && !configDataWuDaoCupSectInfo.IsChallenge && !gamePlayer._0024wyB(p1, item, currentDifficulty))
			{
				return false;
			}
		}
		return true;
	}

	public static WuDaoCupSectItemData BuildSectItemData(int p1, ConfigDataWuDaoCupEntryInfo p2, ConfigDataWuDaoCupSectInfo p3)
	{
		GamePlayer gamePlayer = GameStaticVar.gamePlayer as GamePlayer;
		WuDaoCupSectItemData wuDaoCupSectItemData = new WuDaoCupSectItemData();
		wuDaoCupSectItemData.EntryId = p1;
		wuDaoCupSectItemData.SectConfig = p3;
		wuDaoCupSectItemData.LevelConfig = gamePlayer._0024JlB(p1, p3.ID);
		wuDaoCupSectItemData.IsChallenge = p3.IsChallenge;
		wuDaoCupSectItemData.ChampionCharId = gamePlayer._0024klB(p1, p3.ID);
		wuDaoCupSectItemData.IsFinished = wuDaoCupSectItemData.LevelConfig == null || !gamePlayer._0024TyB(p1, wuDaoCupSectItemData.LevelConfig.ID, out var _);
		wuDaoCupSectItemData.IsLocked = p3.IsChallenge && !IsChallengeUnlocked(p1, p2, p3);
		ref WuDaoCupSectStatus status = ref wuDaoCupSectItemData.Status;
		WuDaoCupSectStatus wuDaoCupSectStatus;
		if (wuDaoCupSectItemData.IsLocked)
		{
			wuDaoCupSectStatus = WuDaoCupSectStatus.Locked;
		}
		else
		{
			wuDaoCupSectStatus = ((wuDaoCupSectItemData.ChampionCharId > 0) ? WuDaoCupSectStatus.ChampionSet : (wuDaoCupSectItemData.IsFinished ? WuDaoCupSectStatus.Finished : WuDaoCupSectStatus.NotStarted));
		}
		status = wuDaoCupSectStatus;
		wuDaoCupSectItemData.CanSweep = wuDaoCupSectItemData.LevelConfig != null && !p3.IsChallenge && gamePlayer._0024uyB(p1, wuDaoCupSectItemData.LevelConfig.ID, out var _);
		return wuDaoCupSectItemData;
	}

	public static bool IsCareerBanned(ConfigDataWuDaoCupSectInfo p1, CareerType p2)
	{
		if (p1 != null && p1.BannedCareers != null)
		{
			return p1.BannedCareers.Contains((int)p2);
		}
		return false;
	}
}
