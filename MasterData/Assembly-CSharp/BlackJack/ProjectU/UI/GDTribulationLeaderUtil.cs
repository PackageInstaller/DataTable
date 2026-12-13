using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class GDTribulationLeaderUtil
{
	public static bool HasNewUnlockSkillMark(int _1, int _1)
	{
		if (!LeaderIsUnlocked(_1, _1))
		{
			return false;
		}
		EnsureDefaultLeaderMarkRead(_1);
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulationLeader, _1, out var _2);
		IEnumerable<int> unlockedSkillIds = GetUnlockedSkillIds(_1);
		if (unlockedSkillIds == null || !unlockedSkillIds.Any())
		{
			return false;
		}
		foreach (int item in unlockedSkillIds)
		{
			if (_2 == null || !_2.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAnyNewUnlockSkillMark(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsSupportLeader() || configDataGDTribulationEntryInfo.LeaderIds == null)
		{
			return false;
		}
		EnsureDefaultLeaderMarkRead(_1);
		foreach (int leaderId in configDataGDTribulationEntryInfo.LeaderIds)
		{
			if (HasNewUnlockSkillMark(_1, leaderId))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetNewUnlockSkillMarkRead(int _1, int _1)
	{
		if (LeaderIsUnlocked(_1, _1))
		{
			SaveUnlockedSkillSnapshot(_1);
		}
	}

	private static void EnsureDefaultLeaderMarkRead(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo != null && configDataGDTribulationEntryInfo.DefaultLeaderId > 0 && LeaderIsUnlocked(_1, configDataGDTribulationEntryInfo.DefaultLeaderId) && (!GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulationLeader, configDataGDTribulationEntryInfo.DefaultLeaderId, out var _2) || _2 == null))
		{
			SaveUnlockedSkillSnapshot(configDataGDTribulationEntryInfo.DefaultLeaderId);
		}
	}

	private static void SaveUnlockedSkillSnapshot(int _1)
	{
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulationLeader, _1);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulationLeader, _1, GetUnlockedSkillIds(_1).ToList());
	}

	private static bool LeaderIsUnlocked(int _1, int _1)
	{
		if (_1 <= 0)
		{
			return false;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsSupportLeader() || configDataGDTribulationEntryInfo.LeaderIds == null || !configDataGDTribulationEntryInfo.LeaderIds.Contains(_1))
		{
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(_1);
		if (configDataGDTribulationLeaderInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024qmD(configDataGDTribulationLeaderInfo.CharId) != null;
	}

	private static IEnumerable<int> GetUnlockedSkillIds(int _1)
	{
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(_1);
		if (configDataGDTribulationLeaderInfo == null || configDataGDTribulationLeaderInfo.SkillIds == null)
		{
			yield break;
		}
		foreach (int skillId in configDataGDTribulationLeaderInfo.SkillIds)
		{
			if (GameStaticVar.gamePlayer._0024FUD(skillId))
			{
				yield return skillId;
			}
		}
	}
}
