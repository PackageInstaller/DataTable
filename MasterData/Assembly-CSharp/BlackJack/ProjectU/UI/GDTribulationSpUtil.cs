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

	public static List<int> GetNewCharacterIds(int _1)
	{
		m_newCharacterIds.Clear();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null || configDataGDTribulationEntryInfo.SPCharSetupCfg == null)
		{
			return m_newCharacterIds;
		}
		int spCharRedPointIndex = GetSpCharRedPointIndex(_1);
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex, out var _2);
		for (int i = 0; i < configDataGDTribulationEntryInfo.SPCharSetupCfg.SPNewCharIds.Count; i++)
		{
			int item = configDataGDTribulationEntryInfo.SPCharSetupCfg.SPNewCharIds.get_Item(i);
			if (_2 == null || !_2.Contains(item))
			{
				m_newCharacterIds.Add(item);
			}
		}
		return m_newCharacterIds;
	}

	public static void SetCharRedMap(int _1, int _1)
	{
		int spCharRedPointIndex = GetSpCharRedPointIndex(_1);
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex, out var _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		if (!_2.Contains(_1))
		{
			_2.Add(_1);
		}
		GameStaticVar.gamePlayer._0024rUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex);
		GameStaticVar.gamePlayer._0024QUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, spCharRedPointIndex, _2);
	}

	public static int GetShowEmptyCount(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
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

	public static int GetShowCharacterCount(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1)?.SPCharSetupCfg.SPCharIds.Count ?? 0;
	}

	public static GDTribulationSPCharInfo GetSpCharacterInfo(int _1, int _1)
	{
		GDTribulationSPCharInfo value = null;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(_1);
		if (gDTribulationEntryInfo == null)
		{
			return value;
		}
		gDTribulationEntryInfo.SPCharInfos.TryGetValue(_1, out value);
		return value;
	}

	public static int GetSPCharacterCostPoint(int _1, int _1, bool _1 = true)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024tsd(_1);
		GDTribulationSPCharInfo spCharacterInfo = GetSpCharacterInfo(_1, _1);
		if (gDTribulationEntryInfo == null || spCharacterInfo == null)
		{
			return 0;
		}
		int treasureIdEquiped = spCharacterInfo.TreasureIdEquiped;
		int num = spCharacterInfo.Study3CActiveSkillIds.Count + spCharacterInfo.Study3CPassiveSkillIds.Count;
		int num2 = spCharacterInfo.UpInnerCosts;
		int num3 = 0;
		if ((treasureIdEquiped > 0) & _1)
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
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_GDTribulation);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(GameStaticVar.gamePlayer._0024Jpd()))
		{
			return int.MaxValue;
		}
		DateTime dateTime = UnnaturalTimeCalculator._0024RMb(GameStaticVar.gamePlayer._0024Jpd());
		DateTime dateTime2 = UnnaturalTimeCalculator._0024RMb(iLBOperationalActivityBase._0024FCe());
		return (dateTime - dateTime2).Days;
	}

	public static int GetSpCount(int _1)
	{
		if (_1 == 0)
		{
			return 0;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID);
		return GameStaticVar.gamePlayer._0024MOd(configDataGDTribulationEntryInfo.SPItemID, configDataItemInfo.ItemType);
	}

	public static bool IsTreasureUnlock(int _1)
	{
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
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

	public static bool IsTreasureCareerRight(int _1, int _1)
	{
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
		if (configDataGDTribulationTreasureInfo == null)
		{
			return false;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		bool result = configDataGDTribulationTreasureInfo.LimitCareers.Count == 0;
		if (configDataGDTribulationTreasureInfo.LimitCareers.Count > 0 && staticActor != null)
		{
			foreach (CareerType limitCareer in configDataGDTribulationTreasureInfo.LimitCareers)
			{
				if (limitCareer == staticActor._0024ibC())
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static bool IsNewTreasure(int _1, int _1)
	{
		List<int> _2 = null;
		int treasureRedPointIndex = GetTreasureRedPointIndex(_1);
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex, out _2);
		if (_2 != null)
		{
			return !_2.Contains(_1);
		}
		return true;
	}

	public static void SetTreasureRedMap(int _1, int _1)
	{
		List<int> _2 = null;
		int treasureRedPointIndex = GetTreasureRedPointIndex(_1);
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex, out _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		if (!_2.Contains(_1))
		{
			_2.Add(_1);
		}
		GameStaticVar.gamePlayer._0024rUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex);
		GameStaticVar.gamePlayer._0024QUd(GameFunctionType.GameFunctionType_GDTribulationSPChar, treasureRedPointIndex, _2);
	}

	public static void UpdateSpCharacterSpPoint(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		if (!LocalUserConfig.Instance.Data.GDTCharSpPointInfo.ContainsKey(_1))
		{
			LocalUserConfig.Instance.Data.GDTCharSpPointInfo.set_Item(_1, new Dictionary<int, int>());
		}
		foreach (int sPCharId in configDataGDTribulationEntryInfo.SPCharSetupCfg.SPCharIds)
		{
			int sPCharacterCostPoint = GetSPCharacterCostPoint(_1, sPCharId, _1: false);
			LocalUserConfig.Instance.Data.GDTCharSpPointInfo.get_Item(_1).set_Item(sPCharId, sPCharacterCostPoint);
		}
		LocalUserConfig.Instance.Save();
	}

	public static int GetSPCharsReturnSpPoint(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int sPCharId in configDataGDTribulationEntryInfo.SPCharSetupCfg.SPCharIds)
		{
			int sPCharacterCostPoint = GetSPCharacterCostPoint(_1, sPCharId, _1: false);
			int num2 = 0;
			int num3;
			if (LocalUserConfig.Instance.Data.GDTCharSpPointInfo.ContainsKey(_1))
			{
				num3 = (LocalUserConfig.Instance.Data.GDTCharSpPointInfo.get_Item(_1).ContainsKey(sPCharId) ? 1 : 0);
				if (num3 != 0)
				{
					num2 = LocalUserConfig.Instance.Data.GDTCharSpPointInfo.get_Item(_1).get_Item(sPCharId);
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

	private static int GetSpCharRedPointIndex(int _1)
	{
		return _1 * 100 + 2;
	}

	private static int GetTreasureRedPointIndex(int _1)
	{
		return _1 * 100 + 1;
	}
}
