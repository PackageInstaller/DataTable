using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class SBSectHomeUIUtil
{
	public enum ENSBSectRedMarkLocalCache
	{
		MemberList = 1,
		Mechanizm,
		Hall,
		Plaque,
		Report,
		SeasonId
	}

	private static string m_lastUserId;

	private static int m_lastReputationLevel;

	public static ConfigDataSelfBuildSectSeasonInfo GetCurSeasonConfig()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		int p = projectUPlayerContext.GamePlayer._0024zEe();
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(p);
	}

	public static int GetCurSeasonID()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024zEe();
	}

	public static bool IsOnSeason()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024WEe();
	}

	public static bool IsInReward()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024WEe())
		{
			return projectUPlayerContext.GamePlayer._0024xEe();
		}
		return false;
	}

	public static bool IsOffSeason()
	{
		if (!IsOnSeason())
		{
			return !IsInReward();
		}
		return false;
	}

	public static bool CheckFunctionOnSeason(GameFunctionType p1, bool p2 = true)
	{
		if (!CheckFunctionOpen(p1, p2))
		{
			return false;
		}
		bool result = IsOnSeason();
		bool flag = IsInReward();
		bool flag2 = IsOffSeason();
		if (flag & p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectSeasonReward);
			return result;
		}
		if (flag2 & p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectSeasonOff);
		}
		return result;
	}

	public static bool CheckFunctionIsOff(GameFunctionType p1, bool p2 = true)
	{
		if (!CheckFunctionOpen(p1, p2))
		{
			return true;
		}
		bool flag = IsOffSeason();
		if (flag & p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectSeasonOff);
		}
		return flag;
	}

	public static bool CheckRankOpen(bool p1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildSect, p1))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024jEe(out var p2))
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			return false;
		}
		return true;
	}

	public static bool CheckChuanGongOpen(bool p1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildShiTu, p1))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024lEe(out var p2);
		if (!flag & p1)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
		return flag;
	}

	public static bool CheckQiecuoOpen(bool p1 = true)
	{
		return CheckFunctionOnSeason(GameFunctionType.GameFunctionType_SelfBuildSect, p1);
	}

	public static bool CheckFunctionOpen(GameFunctionType p1, bool p2 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024dVD(p1, out var _))
		{
			if (p2)
			{
				CommonUtility.ShoGameFunctionOpenMessage(p1);
			}
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SelfBuildSect, p2))
		{
			return false;
		}
		return true;
	}

	public static string GetHallPrefabPath(int p1 = -10)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return string.Empty;
		}
		p1 = ((p1 == -10) ? projectUPlayerContext.GamePlayer._0024PEe() : p1);
		p1 = ((p1 == 0) ? GetHallPrefabDefaultId() : p1);
		ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(p1);
		if (configDataSelfBuildSectHomeStyleInfo == null)
		{
			return string.Empty;
		}
		return configDataSelfBuildSectHomeStyleInfo.HomePath;
	}

	public static string GetPlaquePrefabPath(int p1 = -10)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return string.Empty;
		}
		p1 = ((p1 == -10) ? projectUPlayerContext.GamePlayer._0024QEe() : p1);
		p1 = ((p1 == 0) ? GetPlaquePrefabDefaultId() : p1);
		ConfigDataSelfBuildSectPlaqueStyleInfo configDataSelfBuildSectPlaqueStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(p1);
		if (configDataSelfBuildSectPlaqueStyleInfo == null)
		{
			return string.Empty;
		}
		return configDataSelfBuildSectPlaqueStyleInfo.PlaquePath;
	}

	public static int GetPlaquePrefabDefaultId()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			if (item.Value.Locked < 1)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public static int GetHallPrefabDefaultId()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			if (item.Value.Locked < 1)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public static GameObject AttachHallPrefab(Transform p1, int p2 = -10, bool p3 = true)
	{
		if (null == p1)
		{
			return null;
		}
		return AttachAndCheck(GetHallPrefabPath(p2), p1);
	}

	public static GameObject AttachPlaquePrefab(Transform p1, int p2 = -10, bool p3 = true)
	{
		if (null == p1)
		{
			return null;
		}
		return AttachAndCheck(GetPlaquePrefabPath(p2), p1);
	}

	private static GameObject AttachAndCheck(string p1, Transform p2, bool p3 = true)
	{
		if (null == p2)
		{
			return null;
		}
		int num = p1.LastIndexOf("/");
		int num2 = p1.LastIndexOf(".");
		if (-1 == num || -1 == num2)
		{
			return null;
		}
		string value = p1.Substring(num + 1, num2 - num - 1) + "(Clone)";
		for (int num3 = p2.childCount - 1; num3 >= 0; num3--)
		{
			Transform child = p2.GetChild(num3);
			if (child.name.Contains("(Clone)"))
			{
				if (child.name.Equals(value))
				{
					return child.gameObject;
				}
				if (p3)
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
			}
		}
		return GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>(p1), p2);
	}

	public static void GetReputationInfo(out int p1, out int p2, out int p3)
	{
		p1 = (p2 = (p3 = 0));
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024Efe(out p1, out p2);
		p3 = p2;
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = GetCurSeasonConfig();
		if (curSeasonConfig != null)
		{
			ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(curSeasonConfig.ID);
			if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.MaxLevelReputationInfo != null && p1 >= sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level)
			{
				p2 = (p3 = sBSectReputationSeasonInfo.MaxLevelReputationInfo.Exp);
				p1 = sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level;
			}
			else if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap.ContainsKey(p1))
			{
				p3 = sBSectReputationSeasonInfo.ReputationLevelInfoMap.get_Item(p1).Exp;
			}
		}
	}

	public static bool CanGetReputationLevelReward(ConfigDataSBSectReputationInfo p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || p1 == null)
		{
			return false;
		}
		int num = projectUPlayerContext.GamePlayer._0024dfe();
		GetReputationInfo(out var p2, out var _, out var _);
		if (num < p1.Level)
		{
			return p1.Level <= p2;
		}
		return false;
	}

	public static void CheckAndPopReputationLevelUpTip()
	{
		int lastReputationLevel = GetLastReputationLevel();
		GetReputationInfo(out var p, out var _, out var _);
		UpdateLastReputationLevel();
		if (lastReputationLevel < p && lastReputationLevel < GetMaxReputationLevel())
		{
			SBSectReputationLevelUpUITask.StartUITask(lastReputationLevel);
		}
	}

	public static int GetLastReputationLevel()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return int.MaxValue;
		}
		if (m_lastUserId != projectUPlayerContext.GamePlayer._0024qkD())
		{
			return int.MaxValue;
		}
		return m_lastReputationLevel;
	}

	public static void UpdateLastReputationLevel()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			GetReputationInfo(out var p, out var _, out var _);
			m_lastUserId = projectUPlayerContext.GamePlayer._0024qkD();
			m_lastReputationLevel = p;
		}
	}

	public static int GetMaxReputationLevel()
	{
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = GetCurSeasonConfig();
		ConfigDataSBSectReputationSeasonInfo configDataSBSectReputationSeasonInfo = ((curSeasonConfig == null) ? null : ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(curSeasonConfig.ID));
		if (configDataSBSectReputationSeasonInfo == null || configDataSBSectReputationSeasonInfo.MaxLevelReputationInfo == null)
		{
			return 0;
		}
		return configDataSBSectReputationSeasonInfo.MaxLevelReputationInfo.Level;
	}

	public static ConfigDataSBSectReputationInfo LevelToReputationCnf(int p1)
	{
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(GetCurSeasonConfig()?.ID ?? 1);
		if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap.ContainsKey(p1))
		{
			return sBSectReputationSeasonInfo.ReputationLevelInfoMap.get_Item(p1);
		}
		return null;
	}

	public static void UpdateReputationIconInfo(Transform p1, ConfigDataSBSectReputationInfo p2)
	{
		if (!(null == p1) && p2 != null)
		{
			Transform transform = p1.Find("QuantityBg");
			Transform transform2 = p1.Find("TitleText");
			Transform transform3 = p1.Find("ValueText");
			CommonUIStateController commonUIStateController = ((null != transform) ? transform.GetComponent<CommonUIStateController>() : null);
			Text text = ((null != transform2) ? transform2.GetComponent<Text>() : null);
			Text text2 = ((null != transform3) ? transform3.GetComponent<Text>() : null);
			if (null != commonUIStateController)
			{
				commonUIStateController.SetToUIStateExtra(p2.Quality);
			}
			if (null != text)
			{
				text.text = ConfigDataUtils._0024Shb(p2.NameStrKey);
			}
			if (null != text2)
			{
				text2.text = ConfigDataUtils._0024Shb(p2.LevelNameStrKey);
			}
		}
	}

	public static void UpdateReputationIconInfo(Transform p1, int p2)
	{
		ConfigDataSBSectReputationInfo p3 = LevelToReputationCnf(p2);
		UpdateReputationIconInfo(p1, p3);
	}

	public static void UpdateRedMark()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null })
		{
			UpdateSeasonIdLocalData();
			UpdateHallRedMark();
			UpdateMemberListRedMark();
			UpdatePlaqueRedMark();
			UpdateMissionRedMark();
			UpdateReputationRedMark();
			UpdateBattleReportRedMark();
			SBSectMechanismUIUtil.UpdateRedPoint();
			SBSectAttackDefenseUtility.UpdateCityDefenseRedPoint();
			HuanShouUtils.UpdateRedPoint();
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_SBSECT, 0);
		}
	}

	public static void UpdateHallRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> enumerable = projectUPlayerContext.GamePlayer._0024qEe();
		projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3, out var p);
		foreach (int item in enumerable)
		{
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(item);
			bool flag = item == projectUPlayerContext.GamePlayer._0024PEe();
			flag |= p?.Contains(item) ?? false;
			flag |= configDataSelfBuildSectHomeStyleInfo != null && configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(projectUPlayerContext.GetCurrServerTime());
			string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_HALL_HALL_ITEM), item.ToString());
			Singleton<RedPointSystem>.Instance._0024WPb(p2, (!flag) ? 1 : 0);
		}
	}

	public static void UpdateMemberListRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelfBuildSect, 1, out var p) || p.IsNullOrEmpty())
		{
			ClearMemberListRedMark();
			return;
		}
		bool flag = false;
		if (CheckChuanGongOpen(p1: false))
		{
			foreach (ConfigDataSelfBuildSectTuDiInfo item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectTuDiInfoEx())
			{
				if (HasMemberListSlotRedMark(item.ID))
				{
					flag = true;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MEMBERLIST, flag ? 1 : 0);
	}

	public static void ClearMemberListRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		foreach (ConfigDataSelfBuildSectTuDiInfo item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectTuDiInfoEx())
		{
			if (HasMemberListSlotRedMark(item.ID))
			{
				projectUPlayerContext.GamePlayer._0024eAD(GameFunctionType.GameFunctionType_SelfBuildSect, 1, item.ID);
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MEMBERLIST, 0);
	}

	public static bool HasMemberListSlotRedMark(int p1)
	{
		if (GameStaticVar.gamePlayer._0024sEe(p1))
		{
			return !GameStaticVar.gamePlayer._0024EAD(GameFunctionType.GameFunctionType_SelfBuildSect, 1, p1);
		}
		return false;
	}

	public static void UpdateHallLocalData(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !projectUPlayerContext.GamePlayer._0024qEe().Contains(p1))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3, out var p2);
		if (p2 == null || !p2.Contains(p1))
		{
			if (p2 == null)
			{
				p2 = new List<int>();
			}
			p2.Add(p1);
			projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3);
			projectUPlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3, p2);
		}
	}

	public static void UpdatePlaqueRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> enumerable = projectUPlayerContext.GamePlayer._0024rEe();
		projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4, out var p);
		foreach (int item in enumerable)
		{
			bool flag = item == projectUPlayerContext.GamePlayer._0024QEe();
			flag |= p?.Contains(item) ?? false;
			string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_HALL_PLAQUE_ITEM), item.ToString());
			Singleton<RedPointSystem>.Instance._0024WPb(p2, (!flag) ? 1 : 0);
		}
	}

	public static void UpdatePlaqueLocalData(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !projectUPlayerContext.GamePlayer._0024rEe().Contains(p1))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4, out var p2);
		if (p2 == null || !p2.Contains(p1))
		{
			if (p2 == null)
			{
				p2 = new List<int>();
			}
			p2.Add(p1);
			projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4);
			projectUPlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4, p2);
		}
	}

	public static void UpdateMissionRedMark()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = GetCurSeasonConfig();
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		bool flag = !CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect, p2: false);
		int num = 0;
		if (curSeasonConfig != null)
		{
			foreach (int seasonMissionId in curSeasonConfig.SeasonMissionIds)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024oyD(seasonMissionId);
				if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
				{
					num++;
				}
			}
			foreach (int weeklyMissionId in curSeasonConfig.WeeklyMissionIds)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = projectUPlayerContext.GamePlayer._0024oyD(weeklyMissionId);
				if (iLBGamePlayerProcessingMissionBase2 != null && iLBGamePlayerProcessingMissionBase2._0024ije())
				{
					num++;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_REPUTATION_MISSION, ((num > 0) & flag) ? 1 : 0);
	}

	public static void UpdateReputationRedMark()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = !CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect, p2: false);
			int num = projectUPlayerContext.GamePlayer._0024dfe();
			GetReputationInfo(out var p, out var _, out var _);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_REPUTATION_LEVEL, ((p > num) & flag) ? 1 : 0);
		}
	}

	public static void UpdateSeasonIdLocalData()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int p = 0;
			projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_SelfBuildSect, 6, out p);
			int num = GetCurSeasonConfig()?.ID ?? 0;
			if (p != num && num != 0)
			{
				Debug.Log("UpdateSeasonIdLocalData clear all reddata");
				projectUPlayerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_SelfBuildSect);
				projectUPlayerContext.GamePlayer._0024aAD(GameFunctionType.GameFunctionType_SelfBuildSect);
				projectUPlayerContext.GamePlayer._0024cAD(GameFunctionType.GameFunctionType_SelfBuildSect);
				projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_SelfBuildSect, 6, num);
			}
		}
	}

	public static void UpdateBattleReportLocalData()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelfBuildSect, 5, out var p);
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024aBD();
		bool flag = dateTime == DateTime.MinValue;
		bool flag2 = false;
		if (p != null)
		{
			DateTime dateTime2 = new DateTime(p.get_Item(0), p.get_Item(1), p.get_Item(2), p.get_Item(3), p.get_Item(4), p.get_Item(5));
			DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
			if (dateTime2 == dateTime3)
			{
				flag2 = true;
			}
		}
		if (!(flag2 | flag))
		{
			if (p == null)
			{
				p = new List<int>();
			}
			p.Clear();
			p.Add(dateTime.Year);
			p.Add(dateTime.Month);
			p.Add(dateTime.Day);
			p.Add(dateTime.Hour);
			p.Add(dateTime.Minute);
			p.Add(dateTime.Second);
			projectUPlayerContext.GamePlayer._0024dAD(GameFunctionType.GameFunctionType_SelfBuildSect, 5);
			projectUPlayerContext.GamePlayer._0024CAD(GameFunctionType.GameFunctionType_SelfBuildSect, 5, p);
		}
	}

	public static void UpdateBattleReportRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelfBuildSect, 5, out var p);
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024aBD();
		bool flag = dateTime != DateTime.MinValue;
		if (p != null)
		{
			DateTime dateTime2 = new DateTime(p.get_Item(0), p.get_Item(1), p.get_Item(2), p.get_Item(3), p.get_Item(4), p.get_Item(5));
			DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
			if (dateTime2 >= dateTime3)
			{
				flag = false;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_REPORT, flag ? 1 : 0);
	}
}
