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
		int num = projectUPlayerContext.GamePlayer._0024QDe();
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectSeasonInfo(num);
	}

	public static int GetCurSeasonID()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024QDe();
	}

	public static bool IsOnSeason()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024oDe();
	}

	public static bool IsInReward()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024oDe())
		{
			return projectUPlayerContext.GamePlayer._0024ODe();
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

	public static bool CheckFunctionOnSeason(GameFunctionType _1, bool _1 = true)
	{
		if (!CheckFunctionOpen(_1, _1))
		{
			return false;
		}
		bool result = IsOnSeason();
		bool flag = IsInReward();
		bool flag2 = IsOffSeason();
		if (flag & _1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectSeasonReward);
			return result;
		}
		if (flag2 & _1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectSeasonOff);
		}
		return result;
	}

	public static bool CheckFunctionIsOff(GameFunctionType _1, bool _1 = true)
	{
		if (!CheckFunctionOpen(_1, _1))
		{
			return true;
		}
		bool flag = IsOffSeason();
		if (flag & _1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SBSectSeasonOff);
		}
		return flag;
	}

	public static bool CheckRankOpen(bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildSect, _1))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024ADe(out var _2))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return false;
		}
		return true;
	}

	public static bool CheckChuanGongOpen(bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildShiTu, _1))
		{
			return false;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024CDe(out var _2);
		if (!flag & _1)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	public static bool CheckQiecuoOpen(bool _1 = true)
	{
		return CheckFunctionOnSeason(GameFunctionType.GameFunctionType_SelfBuildSect, _1);
	}

	public static bool CheckFunctionOpen(GameFunctionType _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024bUD(_1, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(_1);
			}
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SelfBuildSect, _1))
		{
			return false;
		}
		return true;
	}

	public static string GetHallPrefabPath(int _1 = -10)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return string.Empty;
		}
		_1 = ((_1 == -10) ? projectUPlayerContext.GamePlayer._0024hDe() : _1);
		_1 = ((_1 == 0) ? GetHallPrefabDefaultId() : _1);
		ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(_1);
		if (configDataSelfBuildSectHomeStyleInfo == null)
		{
			return string.Empty;
		}
		return configDataSelfBuildSectHomeStyleInfo.HomePath;
	}

	public static string GetPlaquePrefabPath(int _1 = -10)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return string.Empty;
		}
		_1 = ((_1 == -10) ? projectUPlayerContext.GamePlayer._0024iDe() : _1);
		_1 = ((_1 == 0) ? GetPlaquePrefabDefaultId() : _1);
		ConfigDataSelfBuildSectPlaqueStyleInfo configDataSelfBuildSectPlaqueStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(_1);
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

	public static GameObject AttachHallPrefab(Transform _1, int _1 = -10, bool _1 = true)
	{
		if (null == _1)
		{
			return null;
		}
		return AttachAndCheck(GetHallPrefabPath(_1), _1);
	}

	public static GameObject AttachPlaquePrefab(Transform _1, int _1 = -10, bool _1 = true)
	{
		if (null == _1)
		{
			return null;
		}
		return AttachAndCheck(GetPlaquePrefabPath(_1), _1);
	}

	private static GameObject AttachAndCheck(string _1, Transform _1, bool _1 = true)
	{
		if (null == _1)
		{
			return null;
		}
		int num = _1.LastIndexOf("/");
		int num2 = _1.LastIndexOf(".");
		if (-1 == num || -1 == num2)
		{
			return null;
		}
		string value = _1.Substring(num + 1, num2 - num - 1) + "(Clone)";
		for (int num3 = _1.childCount - 1; num3 >= 0; num3--)
		{
			Transform child = _1.GetChild(num3);
			if (child.name.Contains("(Clone)"))
			{
				if (child.name.Equals(value))
				{
					return child.gameObject;
				}
				if (_1)
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
			}
		}
		return GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>(_1), _1);
	}

	public static void GetReputationInfo(out int _1, out int _1, out int _1)
	{
		_1 = (_1 = (_1 = 0));
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024wDe(out _1, out _1);
		_1 = _1;
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = GetCurSeasonConfig();
		if (curSeasonConfig != null)
		{
			ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(curSeasonConfig.ID);
			if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.MaxLevelReputationInfo != null && _1 >= sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level)
			{
				_1 = (_1 = sBSectReputationSeasonInfo.MaxLevelReputationInfo.Exp);
				_1 = sBSectReputationSeasonInfo.MaxLevelReputationInfo.Level;
			}
			else if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap.ContainsKey(_1))
			{
				_1 = sBSectReputationSeasonInfo.ReputationLevelInfoMap.get_Item(_1).Exp;
			}
		}
	}

	public static bool CanGetReputationLevelReward(ConfigDataSBSectReputationInfo _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || _1 == null)
		{
			return false;
		}
		int num = projectUPlayerContext.GamePlayer._0024UDe();
		GetReputationInfo(out var _2, out var _, out var _);
		if (num < _1.Level)
		{
			return _1.Level <= _2;
		}
		return false;
	}

	public static void CheckAndPopReputationLevelUpTip()
	{
		int lastReputationLevel = GetLastReputationLevel();
		GetReputationInfo(out var , out var _, out var _);
		UpdateLastReputationLevel();
		if (lastReputationLevel <  && lastReputationLevel < GetMaxReputationLevel())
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
		if (m_lastUserId != projectUPlayerContext.GamePlayer._0024ojD())
		{
			return int.MaxValue;
		}
		return m_lastReputationLevel;
	}

	public static void UpdateLastReputationLevel()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			GetReputationInfo(out var , out var _, out var _);
			m_lastUserId = projectUPlayerContext.GamePlayer._0024ojD();
			m_lastReputationLevel = ;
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

	public static ConfigDataSBSectReputationInfo LevelToReputationCnf(int _1)
	{
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(GetCurSeasonConfig()?.ID ?? 1);
		if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap.ContainsKey(_1))
		{
			return sBSectReputationSeasonInfo.ReputationLevelInfoMap.get_Item(_1);
		}
		return null;
	}

	public static void UpdateReputationIconInfo(Transform _1, ConfigDataSBSectReputationInfo _1)
	{
		if (!(null == _1) && _1 != null)
		{
			Transform transform = _1.Find("QuantityBg");
			Transform transform2 = _1.Find("TitleText");
			Transform transform3 = _1.Find("ValueText");
			CommonUIStateController commonUIStateController = ((null != transform) ? transform.GetComponent<CommonUIStateController>() : null);
			Text text = ((null != transform2) ? transform2.GetComponent<Text>() : null);
			Text text2 = ((null != transform3) ? transform3.GetComponent<Text>() : null);
			if (null != commonUIStateController)
			{
				commonUIStateController.SetToUIStateExtra(_1.Quality);
			}
			if (null != text)
			{
				text.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
			}
			if (null != text2)
			{
				text2.text = ConfigDataUtils._0024MGb(_1.LevelNameStrKey);
			}
		}
	}

	public static void UpdateReputationIconInfo(Transform _1, int _1)
	{
		ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = LevelToReputationCnf(_1);
		UpdateReputationIconInfo(_1, configDataSBSectReputationInfo);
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
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_SBSECT, 0);
		}
	}

	public static void UpdateHallRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> enumerable = projectUPlayerContext.GamePlayer._0024HDe();
		projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3, out var );
		foreach (int item in enumerable)
		{
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(item);
			bool flag = item == projectUPlayerContext.GamePlayer._0024hDe();
			flag |= ?.Contains(item) ?? false;
			flag |= configDataSelfBuildSectHomeStyleInfo != null && configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(projectUPlayerContext.GetCurrServerTime());
			string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_HALL_HALL_ITEM), item.ToString());
			Singleton<RedPointSystem>.Instance._0024ppb(text, (!flag) ? 1 : 0);
		}
	}

	public static void UpdateMemberListRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_SelfBuildSect, 1, out var ) || .IsNullOrEmpty())
		{
			ClearMemberListRedMark();
			return;
		}
		bool flag = false;
		if (CheckChuanGongOpen(_1: false))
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
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MEMBERLIST, flag ? 1 : 0);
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
				projectUPlayerContext.GamePlayer._0024cZd(GameFunctionType.GameFunctionType_SelfBuildSect, 1, item.ID);
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MEMBERLIST, 0);
	}

	public static bool HasMemberListSlotRedMark(int _1)
	{
		if (GameStaticVar.gamePlayer._0024JDe(_1))
		{
			return !GameStaticVar.gamePlayer._0024CZd(GameFunctionType.GameFunctionType_SelfBuildSect, 1, _1);
		}
		return false;
	}

	public static void UpdateHallLocalData(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !projectUPlayerContext.GamePlayer._0024HDe().Contains(_1))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3, out var _2);
		if (_2 == null || !_2.Contains(_1))
		{
			if (_2 == null)
			{
				_2 = new List<int>();
			}
			_2.Add(_1);
			projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3);
			projectUPlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 3, _2);
		}
	}

	public static void UpdatePlaqueRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		IEnumerable<int> enumerable = projectUPlayerContext.GamePlayer._0024IDe();
		projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4, out var );
		foreach (int item in enumerable)
		{
			bool flag = item == projectUPlayerContext.GamePlayer._0024iDe();
			flag |= ?.Contains(item) ?? false;
			string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_HALL_PLAQUE_ITEM), item.ToString());
			Singleton<RedPointSystem>.Instance._0024ppb(text, (!flag) ? 1 : 0);
		}
	}

	public static void UpdatePlaqueLocalData(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !projectUPlayerContext.GamePlayer._0024IDe().Contains(_1))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4, out var _2);
		if (_2 == null || !_2.Contains(_1))
		{
			if (_2 == null)
			{
				_2 = new List<int>();
			}
			_2.Add(_1);
			projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4);
			projectUPlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_SelfBuildPlaque, 4, _2);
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
		bool flag = !CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect, _1: false);
		int num = 0;
		if (curSeasonConfig != null)
		{
			foreach (int seasonMissionId in curSeasonConfig.SeasonMissionIds)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(seasonMissionId);
				if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
				{
					num++;
				}
			}
			foreach (int weeklyMissionId in curSeasonConfig.WeeklyMissionIds)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2 = projectUPlayerContext.GamePlayer._0024mxD(weeklyMissionId);
				if (iLBGamePlayerProcessingMissionBase2 != null && iLBGamePlayerProcessingMissionBase2._0024tHe())
				{
					num++;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_REPUTATION_MISSION, ((num > 0) & flag) ? 1 : 0);
	}

	public static void UpdateReputationRedMark()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = !CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect, _1: false);
			int num = projectUPlayerContext.GamePlayer._0024UDe();
			GetReputationInfo(out var , out var _, out var _);
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_REPUTATION_LEVEL, (( > num) & flag) ? 1 : 0);
		}
	}

	public static void UpdateSeasonIdLocalData()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int  = 0;
			projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_SelfBuildSect, 6, out );
			int num = GetCurSeasonConfig()?.ID ?? 0;
			if ( != num && num != 0)
			{
				Debug.Log("UpdateSeasonIdLocalData clear all reddata");
				projectUPlayerContext.GamePlayer._0024wzd(GameFunctionType.GameFunctionType_SelfBuildSect);
				projectUPlayerContext.GamePlayer._0024yzd(GameFunctionType.GameFunctionType_SelfBuildSect);
				projectUPlayerContext.GamePlayer._0024aZd(GameFunctionType.GameFunctionType_SelfBuildSect);
				projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_SelfBuildSect, 6, num);
			}
		}
	}

	public static void UpdateBattleReportLocalData()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_SelfBuildSect, 5, out var );
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024yaD();
		bool flag = dateTime == DateTime.MinValue;
		bool flag2 = false;
		if ( != null)
		{
			DateTime dateTime2 = new DateTime(.get_Item(0), .get_Item(1), .get_Item(2), .get_Item(3), .get_Item(4), .get_Item(5));
			DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
			if (dateTime2 == dateTime3)
			{
				flag2 = true;
			}
		}
		if (!(flag2 | flag))
		{
			if ( == null)
			{
				 = new List<int>();
			}
			.Clear();
			.Add(dateTime.Year);
			.Add(dateTime.Month);
			.Add(dateTime.Day);
			.Add(dateTime.Hour);
			.Add(dateTime.Minute);
			.Add(dateTime.Second);
			projectUPlayerContext.GamePlayer._0024bZd(GameFunctionType.GameFunctionType_SelfBuildSect, 5);
			projectUPlayerContext.GamePlayer._0024AZd(GameFunctionType.GameFunctionType_SelfBuildSect, 5, );
		}
	}

	public static void UpdateBattleReportRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		projectUPlayerContext.GamePlayer._0024BZd(GameFunctionType.GameFunctionType_SelfBuildSect, 5, out var );
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024yaD();
		bool flag = dateTime != DateTime.MinValue;
		if ( != null)
		{
			DateTime dateTime2 = new DateTime(.get_Item(0), .get_Item(1), .get_Item(2), .get_Item(3), .get_Item(4), .get_Item(5));
			DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
			if (dateTime2 >= dateTime3)
			{
				flag = false;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_REPORT, flag ? 1 : 0);
	}
}
