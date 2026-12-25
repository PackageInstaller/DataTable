using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class GDTribulationMainType4Util
{
	public static GDTribulationMainType4SceneType GetOpenSceneType(int p1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1);
		if (configDataGDTribulationLevelInfo != null)
		{
			return GetSceneType(configDataGDTribulationLevelInfo);
		}
		return GDTribulationMainType4SceneType.QianShan;
	}

	public static GDTribulationMainType4SceneType GetDefaultOpenGroundSceneType(int p1)
	{
		GetProgressLevelIds(p1, out var p2, out var p3);
		if (TryGetGroundSceneType(p1, p3, p3: true, out var p4))
		{
			return p4;
		}
		if (TryGetGroundSceneType(p1, p2, p3: false, out var p5))
		{
			return p5;
		}
		if (!IsHouShanUnlocked(p1))
		{
			return GDTribulationMainType4SceneType.QianShan;
		}
		return GDTribulationMainType4SceneType.HouShan;
	}

	public static IEnumerable<int> GetSceneLevelIds(int p1, GDTribulationMainType4SceneType p2)
	{
		return EnumerateGroundLevelIdsForScene(p1, p2, p3: true);
	}

	public static int GetDefaultSelectLevelIdOfScene(int p1, GDTribulationMainType4SceneType p2)
	{
		int num = 0;
		int num2 = 0;
		foreach (int item in EnumerateGroundLevelIdsForScene(p1, p2, p3: false))
		{
			if (num <= 0)
			{
				num = item;
			}
			if (GDTribulationMainUtil.IsLevelUnlock(p1, item))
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

	public static bool IsHouShanUnlocked(int p1)
	{
		foreach (int item in EnumerateGroundLevelIdsForScene(p1, GDTribulationMainType4SceneType.HouShan, p3: false))
		{
			if (GDTribulationMainUtil.IsLevelUnlock(p1, item))
			{
				return true;
			}
		}
		return false;
	}

	public static int GetFirstBossLevelId(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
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

	public static bool IsBossUnlocked(int p1)
	{
		int firstBossLevelId = GetFirstBossLevelId(p1);
		if (firstBossLevelId > 0)
		{
			return GDTribulationMainUtil.IsLevelUnlock(p1, firstBossLevelId);
		}
		return false;
	}

	public static void GetProgressLevelIds(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = int.MaxValue;
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = null;
		foreach (int item in EnumerateGameplayLevelIds(p1))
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
			if (GDTribulationMainUtil.IsLevelPass(p1, item))
			{
				ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
				if (configDataGDTribulationLevelInfo3 == null || !IsBossSceneLevel(configDataGDTribulationLevelInfo3))
				{
					p2 = item;
				}
			}
			else if (p3 == int.MaxValue)
			{
				p3 = item;
			}
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo4 = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (configDataGDTribulationLevelInfo4 != null && IsBossSceneLevel(configDataGDTribulationLevelInfo4) && configDataGDTribulationLevelInfo != null)
		{
			p2 = configDataGDTribulationLevelInfo.ID;
			p3 = int.MaxValue;
		}
	}

	public static bool IsChallengeLevelNotCompleted(int p1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1);
		if (configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle || configDataGDTribulationLevelInfo.ChallengeBattleInfo == null || configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS == null || configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Count == 0)
		{
			return false;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1);
		int p2 = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Max((GDChallengeLevelInfo gDChallengeLevelInfo) => gDChallengeLevelInfo.Diff);
		if (gDTribulationLevelInfo != null)
		{
			return !gDTribulationLevelInfo._0024Gjb(p2);
		}
		return true;
	}

	private static IEnumerable<int> EnumerateGameplayLevelIds(int p1)
	{
		return EnumerateLevelIds(p1, p2: true, p3: false);
	}

	private static IEnumerable<int> EnumerateGroundLevelIdsForScene(int p1, GDTribulationMainType4SceneType p2, bool p3)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			yield break;
		}
		foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
			if (configDataGDTribulationLevelInfo != null && (configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_Dialog || p3) && GetSceneType(configDataGDTribulationLevelInfo) == p2)
			{
				yield return leveld;
			}
		}
	}

	private static GDTribulationMainType4SceneType GetSceneType(ConfigDataGDTribulationLevelInfo p1)
	{
		if (p1 == null)
		{
			return GDTribulationMainType4SceneType.QianShan;
		}
		if (p1.MapIndex == 2)
		{
			return GDTribulationMainType4SceneType.HouShan;
		}
		if (p1.MapIndex == 3 || p1.LevelType == GDTribulationLevelType.GDTribulationLevelType_BossBattle)
		{
			return GDTribulationMainType4SceneType.Boss;
		}
		return GDTribulationMainType4SceneType.QianShan;
	}

	private static bool IsBossSceneLevel(ConfigDataGDTribulationLevelInfo p1)
	{
		return GetSceneType(p1) == GDTribulationMainType4SceneType.Boss;
	}

	private static bool TryGetGroundSceneType(int p1, int p2, bool p3, out GDTribulationMainType4SceneType p4)
	{
		p4 = GDTribulationMainType4SceneType.QianShan;
		if (p2 <= 0 || p2 == int.MaxValue)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
		if (configDataGDTribulationLevelInfo == null || configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_Dialog || IsBossSceneLevel(configDataGDTribulationLevelInfo))
		{
			return false;
		}
		if (p3 && !GDTribulationMainUtil.IsLevelUnlock(p1, p2))
		{
			return false;
		}
		p4 = GetSceneType(configDataGDTribulationLevelInfo);
		if (p4 != GDTribulationMainType4SceneType.QianShan)
		{
			return p4 == GDTribulationMainType4SceneType.HouShan;
		}
		return true;
	}

	private static IEnumerable<int> EnumerateLevelIds(int p1, bool p2, bool p3)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			yield break;
		}
		foreach (int leveld in configDataGDTribulationEntryInfo.Levelds)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(leveld);
			if (configDataGDTribulationLevelInfo != null && (p3 || configDataGDTribulationLevelInfo.LevelType != GDTribulationLevelType.GDTribulationLevelType_Dialog) && (p2 || !IsBossSceneLevel(configDataGDTribulationLevelInfo)))
			{
				yield return leveld;
			}
		}
	}
}
