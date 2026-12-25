using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class GDTribulationSpUtil
{
	private static List<int> m_newCharacterIds = new List<int>();

	public static List<int> GetNewCharacterIds(int p1)
	{
		m_newCharacterIds.Clear();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null || configDataGDTribulationEntryInfo.SPCharSetupCfg == null)
		{
			return m_newCharacterIds;
		}
		int spCharRedPointIndex = GetSpCharRedPointIndex(p1);
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex, out var p2);
		for (int i = 0; i < configDataGDTribulationEntryInfo.SPCharSetupCfg.SPNewCharIds.Count; i++)
		{
			int item = configDataGDTribulationEntryInfo.SPCharSetupCfg.SPNewCharIds.get_Item(i);
			if (p2 == null || !p2.Contains(item))
			{
				m_newCharacterIds.Add(item);
			}
		}
		return m_newCharacterIds;
	}

	public static void SetCharRedMap(int p1, int p2)
	{
		int spCharRedPointIndex = GetSpCharRedPointIndex(p1);
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex, out var p3);
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		if (!p3.Contains(p2))
		{
			p3.Add(p2);
		}
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex, p3);
	}

	public static int GetShowEmptyCount(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null || configDataGDTribulationEntryInfo.SPCharSetupCfg == null)
		{
			return 0;
		}
		int activityPassDay = GetActivityPassDay();
		int i;
		for (i = 0; i < configDataGDTribulationEntryInfo.SPCharSetupCfg.SPEmptyCount.Count; i++)
		{
			SPEmptyVersionInfo sPEmptyVersionInfo = configDataGDTribulationEntryInfo.SPCharSetupCfg.SPEmptyCount.get_Item(i);
			if (activityPassDay < sPEmptyVersionInfo.Day)
			{
				break;
			}
		}
		i = Mathf.Max(0, i - 1);
		if (configDataGDTribulationEntryInfo.SPCharSetupCfg.SPEmptyCount.Count <= i)
		{
			return 0;
		}
		return configDataGDTribulationEntryInfo.SPCharSetupCfg.SPEmptyCount.get_Item(i).Count;
	}

	public static int GetShowCharacterCount(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1)?.SPCharSetupCfg.SPCharIds.Count ?? 0;
	}

	public static GDTribulationSPCharInfo GetSpCharacterInfo(int p1, int p2)
	{
		GDTribulationSPCharInfo value = null;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		if (gDTribulationEntryInfo == null)
		{
			return value;
		}
		gDTribulationEntryInfo.SPCharInfos.TryGetValue(p2, out value);
		return value;
	}

	public static int GetSPCharacterCostPoint(int p1, int p2, bool p3 = true)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		GDTribulationSPCharInfo spCharacterInfo = GetSpCharacterInfo(p1, p2);
		if (gDTribulationEntryInfo == null || spCharacterInfo == null)
		{
			return 0;
		}
		int treasureIdEquiped = spCharacterInfo.TreasureIdEquiped;
		int num = spCharacterInfo.Study3CActiveSkillIds.Count + spCharacterInfo.Study3CPassiveSkillIds.Count;
		int num2 = spCharacterInfo.UpInnerCosts;
		int num3 = 0;
		if ((treasureIdEquiped > 0) & p3)
		{
			num3 += ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(treasureIdEquiped)?.EquipNeedSp ?? 0;
		}
		if (num > 0)
		{
			int num4 = gDTribulationEntryInfo.Config.SPCharSetupCfg.Study3CNeedSp * num;
			num3 += num4;
		}
		if (num2 > 0)
		{
			ConfigDataGDTribulationSPCharSetupInfo sPCharSetupCfg = gDTribulationEntryInfo.Config.SPCharSetupCfg;
			int num5 = 20;
			while (num2 > 0 && num5 > 0)
			{
				int needSPPoints = sPCharSetupCfg.GetNeedSPPoints(num2);
				num3 += needSPPoints;
				num2--;
				num5--;
			}
		}
		return num3;
	}

	public static int GetActivityPassDay()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulation);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(GameStaticVar.gamePlayer._0024PUd()))
		{
			return int.MaxValue;
		}
		DateTime dateTime = UnnaturalTimeCalculator._0024bNb(GameStaticVar.gamePlayer._0024PUd());
		DateTime dateTime2 = UnnaturalTimeCalculator._0024bNb(iLBOperationalActivityBase._0024Gke());
		return (dateTime - dateTime2).Days;
	}

	public static int GetSpCount(int p1)
	{
		if (p1 == 0)
		{
			return 0;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID);
		return GameStaticVar.gamePlayer._0024Sud(configDataGDTribulationEntryInfo.SPItemID, configDataItemInfo.ItemType);
	}

	public static bool IsTreasureUnlock(int p1)
	{
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p1);
		if (configDataGDTribulationTreasureInfo == null)
		{
			return false;
		}
		foreach (int limitAchievementId in configDataGDTribulationTreasureInfo.LimitAchievementIds)
		{
			if (!AchievementUtility.IsAchievementCompleted(limitAchievementId))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsTreasureCareerRight(int p1, int p2)
	{
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p1);
		if (configDataGDTribulationTreasureInfo == null)
		{
			return false;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		bool result = configDataGDTribulationTreasureInfo.LimitCareers.Count == 0;
		if (configDataGDTribulationTreasureInfo.LimitCareers.Count > 0 && staticActor != null)
		{
			foreach (CareerType limitCareer in configDataGDTribulationTreasureInfo.LimitCareers)
			{
				if (limitCareer == staticActor._0024ZgC())
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static bool IsNewTreasure(int p1, int p2)
	{
		List<int> p3 = null;
		int treasureRedPointIndex = GetTreasureRedPointIndex(p1);
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex, out p3);
		if (p3 != null)
		{
			return !p3.Contains(p2);
		}
		return true;
	}

	public static void SetTreasureRedMap(int p1, int p2)
	{
		List<int> p3 = null;
		int treasureRedPointIndex = GetTreasureRedPointIndex(p1);
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex, out p3);
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		if (!p3.Contains(p2))
		{
			p3.Add(p2);
		}
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex, p3);
	}

	public static void UpdateSpCharacterSpPoint(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		if (!LocalUserConfig.Instance.Data.GDTCharSpPointInfo.ContainsKey(p1))
		{
			LocalUserConfig.Instance.Data.GDTCharSpPointInfo.set_Item(p1, new Dictionary<int, int>());
		}
		foreach (int sPCharId in configDataGDTribulationEntryInfo.SPCharSetupCfg.SPCharIds)
		{
			int sPCharacterCostPoint = GetSPCharacterCostPoint(p1, sPCharId, p3: false);
			LocalUserConfig.Instance.Data.GDTCharSpPointInfo.get_Item(p1).set_Item(sPCharId, sPCharacterCostPoint);
		}
		LocalUserConfig.Instance.Save();
	}

	public static int GetSPCharsReturnSpPoint(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int sPCharId in configDataGDTribulationEntryInfo.SPCharSetupCfg.SPCharIds)
		{
			int sPCharacterCostPoint = GetSPCharacterCostPoint(p1, sPCharId, p3: false);
			int num2 = 0;
			int num3;
			if (LocalUserConfig.Instance.Data.GDTCharSpPointInfo.ContainsKey(p1))
			{
				num3 = (LocalUserConfig.Instance.Data.GDTCharSpPointInfo.get_Item(p1).ContainsKey(sPCharId) ? 1 : 0);
				if (num3 != 0)
				{
					num2 = LocalUserConfig.Instance.Data.GDTCharSpPointInfo.get_Item(p1).get_Item(sPCharId);
				}
			}
			else
			{
				num3 = 0;
			}
			if (num3 != 0 && num2 > sPCharacterCostPoint)
			{
				num += num2 - sPCharacterCostPoint;
			}
		}
		return num;
	}

	private static int GetSpCharRedPointIndex(int p1)
	{
		return p1 * 100 + 2;
	}

	private static int GetTreasureRedPointIndex(int p1)
	{
		return p1 * 100 + 1;
	}
}
