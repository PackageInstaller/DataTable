using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class GDTribulationMainType4Util
{
	public static GDTribulationMainType4SceneType GetOpenSceneType(int _1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo != null)
		{
			return GetSceneType(configDataGDTribulationLevelInfo);
		}
		return GDTribulationMainType4SceneType.QianShan;
	}

	public static GDTribulationMainType4SceneType GetDefaultOpenGroundSceneType(int _1)
	{
		GetProgressLevelIds(_1, out var _2, out var _3);
		if (TryGetGroundSceneType(_1, _3, _1: true, out var _4))
		{
			return _4;
		}
		if (TryGetGroundSceneType(_1, _2, _1: false, out var _5))
		{
			return _5;
		}
		if (!IsHouShanUnlocked(_1))
		{
			return GDTribulationMainType4SceneType.QianShan;
		}
		return GDTribulationMainType4SceneType.HouShan;
	}

	public static IEnumerable<int> GetSceneLevelIds(int _1, GDTribulationMainType4SceneType _1)
	{
		return EnumerateGroundLevelIdsForScene(_1, _1, _1: true);
	}

	public static int GetDefaultSelectLevelIdOfScene(int _1, GDTribulationMainType4SceneType _1)
	{
		int num = 0;
		int num2 = 0;
		foreach (int item in EnumerateGroundLevelIdsForScene(_1, _1, _1: false))
		{
			if (num <= 0)
			{
				num = item;
			}
			if (GDTribulationMainUtil.IsLevelUnlock(_1, item))
			{
				num2 = item;
			}
		}
		if (num2 > 0)
		{
			return num2;
		}
		return num;
	}

	public static bool IsHouShanUnlocked(int _1)
	{
		foreach (int item in EnumerateGroundLevelIdsForScene(_1, GDTribulationMainType4SceneType.HouShan, _1: false))
		{
			if (GDTribulationMainUtil.IsLevelUnlock(_1, item))
			{
				return true;
			}
		}
		return false;
	}

	public static int GetFirstBossLevelId(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return 0;
		}
		if (configDataGDTribulationEntryInfo.BossBattleLevelIds != null && configDataGDTribulationEntryInfo.BossBattleLevelIds.Count > 0)
		{
			return configDataGDTribulationEntryInfo.BossBattleLevelIds.get_Item(0);
		}
		foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
			if (configDataGDTribulationLevelInfo != null && GetSceneType(configDataGDTribulationLevelInfo) == GDTribulationMainType4SceneType.Boss && configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_Dialog)
			{
				return leveld;
			}
		}
		return 0;
	}

	public static bool IsBossUnlocked(int _1)
	{
		int firstBossLevelId = GetFirstBossLevelId(_1);
		if (firstBossLevelId > 0)
		{
			return GDTribulationMainUtil.IsLevelUnlock(_1, firstBossLevelId);
		}
		return false;
	}

	public static void GetProgressLevelIds(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = int.MaxValue;
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = null;
		foreach (int item in EnumerateGameplayLevelIds(_1))
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(item);
			if (configDataGDTribulationLevelInfo2 == null)
			{
				continue;
			}
			if (configDataGDTribulationLevelInfo == null && IsBossSceneLevel(configDataGDTribulationLevelInfo2))
			{
				configDataGDTribulationLevelInfo = configDataGDTribulationLevelInfo2;
			}
			if (GDTribulationMainUtil.IsLevelPass(_1, item))
			{
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
				if (configDataGDTribulationLevelInfo3 == null || !IsBossSceneLevel(configDataGDTribulationLevelInfo3))
				{
					_1 = item;
				}
			}
			else if (_1 == int.MaxValue)
			{
				_1 = item;
			}
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo4 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo4 != null && IsBossSceneLevel(configDataGDTribulationLevelInfo4) && configDataGDTribulationLevelInfo != null)
		{
			_1 = configDataGDTribulationLevelInfo.ID;
			_1 = int.MaxValue;
		}
	}

	public static bool IsChallengeLevelNotCompleted(int _1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle || configDataGDTribulationLevelInfo.ChallengeBattleInfo == null || configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS == null || configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Count == 0)
		{
			return false;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(_1);
		int num = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Max((GDChallengeLevelInfo gDChallengeLevelInfo) => gDChallengeLevelInfo.Diff);
		if (gDTribulationLevelInfo != null)
		{
			return !gDTribulationLevelInfo._0024yib(num);
		}
		return true;
	}

	private static IEnumerable<int> EnumerateGameplayLevelIds(int _1)
	{
		return EnumerateLevelIds(_1, true, false);
	}

	private static IEnumerable<int> EnumerateGroundLevelIdsForScene(int _1, GDTribulationMainType4SceneType _1, bool _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			yield break;
		}
		foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
			if (configDataGDTribulationLevelInfo != null && (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_Dialog || _1) && GetSceneType(configDataGDTribulationLevelInfo) == _1)
			{
				yield return leveld;
			}
		}
	}

	private static GDTribulationMainType4SceneType GetSceneType(ConfigDataGDTribulationLevelInfo _1)
	{
		if (_1 == null)
		{
			return GDTribulationMainType4SceneType.QianShan;
		}
		if (_1.MapIndex == 2)
		{
			return GDTribulationMainType4SceneType.HouShan;
		}
		if (_1.MapIndex == 3 || _1.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			return GDTribulationMainType4SceneType.Boss;
		}
		return GDTribulationMainType4SceneType.QianShan;
	}

	private static bool IsBossSceneLevel(ConfigDataGDTribulationLevelInfo _1)
	{
		return GetSceneType(_1) == GDTribulationMainType4SceneType.Boss;
	}

	private static bool TryGetGroundSceneType(int _1, int _1, bool _1, out GDTribulationMainType4SceneType _1)
	{
		_1 = GDTribulationMainType4SceneType.QianShan;
		if (_1 <= 0 || _1 == int.MaxValue)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog || IsBossSceneLevel(configDataGDTribulationLevelInfo))
		{
			return false;
		}
		if (_1 && !GDTribulationMainUtil.IsLevelUnlock(_1, _1))
		{
			return false;
		}
		_1 = GetSceneType(configDataGDTribulationLevelInfo);
		if (_1 != GDTribulationMainType4SceneType.QianShan)
		{
			return _1 == GDTribulationMainType4SceneType.HouShan;
		}
		return true;
	}

	private static IEnumerable<int> EnumerateLevelIds(int _1, bool _1, bool _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			yield break;
		}
		foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
			if (configDataGDTribulationLevelInfo != null && (_1 || configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_Dialog) && (_1 || !IsBossSceneLevel(configDataGDTribulationLevelInfo)))
			{
				yield return leveld;
			}
		}
	}
}
