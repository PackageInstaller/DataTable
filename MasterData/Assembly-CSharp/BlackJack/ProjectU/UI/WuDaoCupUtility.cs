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

	public static bool IsFuncOpen(bool _1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_WuDaoCup, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_WuDaoCup);
			}
			return false;
		}
		return true;
	}

	public static ConfigDataWuDaoCupEntryInfo GetOpenEntryConfig(int _1 = 0, bool _1 = false)
	{
		if (!IsFuncOpen(_1))
		{
			return null;
		}
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return null;
		}
		ConfigDataWuDaoCupEntryInfo configDataWuDaoCupEntryInfo = null;
		if (_1 > 0)
		{
			configDataWuDaoCupEntryInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupEntryInfo(_1);
		}
		else
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_WuDaoCup);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
			{
				configDataWuDaoCupEntryInfo = gamePlayer._0024lWB(iLBOperationalActivityBase._0024dCe());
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
					if (value != null && gamePlayer._0024HWB(value.ID, out var _))
					{
						configDataWuDaoCupEntryInfo = value;
						break;
					}
				}
			}
		}
		if (configDataWuDaoCupEntryInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return null;
		}
		if (!gamePlayer._0024HWB(configDataWuDaoCupEntryInfo.ID, out var _3))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_3);
			}
			return null;
		}
		return configDataWuDaoCupEntryInfo;
	}

	public static WuDaoCupEntryInfo GetPlayerEntryInfo(int _1)
	{
		if (!(GameStaticVar.gamePlayer is GamePlayer gamePlayer))
		{
			return null;
		}
		IEnumerable<WuDaoCupEntryInfo> enumerable = gamePlayer._0024EJB();
		if (enumerable == null)
		{
			return null;
		}
		foreach (WuDaoCupEntryInfo item in enumerable)
		{
			if (item != null && item.EntryId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static int GetCurrentDifficulty(int _1)
	{
		return GetPlayerEntryInfo(_1)?.CurrentDifficulty ?? 0;
	}

	public static int GetProsperityLevel(int _1)
	{
		return (GameStaticVar.gamePlayer as GamePlayer)?._0024DJB(_1) ?? 1;
	}

	public static bool HasAnyProgress(int _1)
	{
		return GetPlayerEntryInfo(_1)?._0024Hnb() ?? false;
	}

	public static int GetDefaultDifficulty(ConfigDataWuDaoCupEntryInfo _1)
	{
		if (_1 == null || _1.Difficulties == null || _1.Difficulties.Count == 0)
		{
			return 0;
		}
		int num = GameStaticVar.gamePlayer._0024VdD();
		int num2 = _1.Difficulties.get_Item(0);
		foreach (int difficulty in _1.Difficulties)
		{
			if (difficulty <= num && difficulty > num2)
			{
				num2 = difficulty;
			}
		}
		return num2;
	}

	public static bool IsChallengeUnlocked(int _1, ConfigDataWuDaoCupEntryInfo _1, ConfigDataWuDaoCupSectInfo _1 = null)
	{
		int currentDifficulty = GetCurrentDifficulty(_1);
		if (_1 == null || currentDifficulty <= 0)
		{
			return false;
		}
		RepeatedField<int> repeatedField = ((_1 != null && _1.PreSectIds != null && _1.PreSectIds.Count > 0) ? _1.PreSectIds : _1.SectIds);
		GamePlayer gamePlayer = GameStaticVar.gamePlayer as GamePlayer;
		foreach (int item in repeatedField)
		{
			ConfigDataWuDaoCupSectInfo configDataWuDaoCupSectInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupSectInfo(item);
			if (configDataWuDaoCupSectInfo != null && !configDataWuDaoCupSectInfo.IsChallenge && !gamePlayer._0024KWB(_1, item, currentDifficulty))
			{
				return false;
			}
		}
		return true;
	}

	public static WuDaoCupSectItemData BuildSectItemData(int _1, ConfigDataWuDaoCupEntryInfo _1, ConfigDataWuDaoCupSectInfo _1)
	{
		GamePlayer gamePlayer = GameStaticVar.gamePlayer as GamePlayer;
		WuDaoCupSectItemData wuDaoCupSectItemData = new WuDaoCupSectItemData();
		wuDaoCupSectItemData.EntryId = _1;
		wuDaoCupSectItemData.SectConfig = _1;
		wuDaoCupSectItemData.LevelConfig = gamePlayer._0024cJB(_1, _1.ID);
		wuDaoCupSectItemData.IsChallenge = _1.IsChallenge;
		wuDaoCupSectItemData.ChampionCharId = gamePlayer._0024CJB(_1, _1.ID);
		wuDaoCupSectItemData.IsFinished = wuDaoCupSectItemData.LevelConfig == null || !gamePlayer._0024iWB(_1, wuDaoCupSectItemData.LevelConfig.ID, out var _);
		wuDaoCupSectItemData.IsLocked = _1.IsChallenge && !IsChallengeUnlocked(_1, _1, _1);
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
		wuDaoCupSectItemData.CanSweep = wuDaoCupSectItemData.LevelConfig != null && !_1.IsChallenge && gamePlayer._0024IWB(_1, wuDaoCupSectItemData.LevelConfig.ID, out var _);
		return wuDaoCupSectItemData;
	}

	public static bool IsCareerBanned(ConfigDataWuDaoCupSectInfo _1, CareerType _1)
	{
		if (_1 != null && _1.BannedCareers != null)
		{
			return _1.BannedCareers.Contains((int)_1);
		}
		return false;
	}
}
