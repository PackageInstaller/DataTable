using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class GDTribulationLeaderUtil
{
	public static bool HasNewUnlockSkillMark(int p1, int p2)
	{
		if (!LeaderIsUnlocked(p1, p2))
		{
			return false;
		}
		EnsureDefaultLeaderMarkRead(p1);
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulationLeader, p2, out var p3);
		IEnumerable<int> unlockedSkillIds = GetUnlockedSkillIds(p2);
		if (unlockedSkillIds == null || !unlockedSkillIds.Any())
		{
			return false;
		}
		foreach (int item in unlockedSkillIds)
		{
			if (p3 == null || !p3.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAnyNewUnlockSkillMark(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsSupportLeader() || configDataGDTribulationEntryInfo.LeaderIds == null)
		{
			return false;
		}
		EnsureDefaultLeaderMarkRead(p1);
		foreach (int leaderId in configDataGDTribulationEntryInfo.LeaderIds)
		{
			if (HasNewUnlockSkillMark(p1, leaderId))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetNewUnlockSkillMarkRead(int p1, int p2)
	{
		if (LeaderIsUnlocked(p1, p2))
		{
			SaveUnlockedSkillSnapshot(p2);
		}
	}

	private static void EnsureDefaultLeaderMarkRead(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo != null && configDataGDTribulationEntryInfo.DefaultLeaderId > 0 && LeaderIsUnlocked(p1, configDataGDTribulationEntryInfo.DefaultLeaderId) && (!GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulationLeader, configDataGDTribulationEntryInfo.DefaultLeaderId, out var p2) || p2 == null))
		{
			SaveUnlockedSkillSnapshot(configDataGDTribulationEntryInfo.DefaultLeaderId);
		}
	}

	private static void SaveUnlockedSkillSnapshot(int p1)
	{
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulationLeader, p1);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulationLeader, p1, GetUnlockedSkillIds(p1).ToList());
	}

	private static bool LeaderIsUnlocked(int p1, int p2)
	{
		if (p2 <= 0)
		{
			return false;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsSupportLeader() || configDataGDTribulationEntryInfo.LeaderIds == null || !configDataGDTribulationEntryInfo.LeaderIds.Contains(p2))
		{
			return false;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(p2);
		if (configDataGDTribulationLeaderInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024snD(configDataGDTribulationLeaderInfo.CharId) != null;
	}

	private static IEnumerable<int> GetUnlockedSkillIds(int p1)
	{
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(p1);
		if (configDataGDTribulationLeaderInfo == null || configDataGDTribulationLeaderInfo.SkillIds == null)
		{
			yield break;
		}
		foreach (int skillId in configDataGDTribulationLeaderInfo.SkillIds)
		{
			if (GameStaticVar.gamePlayer._0024HVD(skillId))
			{
				yield return skillId;
			}
		}
	}
}
