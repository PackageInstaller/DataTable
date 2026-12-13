using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public static class DunHuangHelper
{
	private enum ERedpointType
	{
		ChapterCheck = 10001,
		CompletedLevel = 1002
	}

	private static List<ConfigDataUnrealSeaInfo> m_unrealSeaInfos;

	public static int BelongBigMuralId(this ConfigDataDunHuangMuralPaintInfo _1)
	{
		foreach (ConfigDataDunHuangMuralInfo value in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralInfo().Values)
		{
			if (value.PaintList.Contains(_1.ID))
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static int IndexInActivity(this ConfigDataDunHuangMuralPaintInfo _1, int _1)
	{
		int num = 0;
		foreach (ConfigDataDunHuangMuralInfo value in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralInfo().Values)
		{
			if (value.ActivityId == _1)
			{
				if (value.PaintList.Contains(_1.ID))
				{
					num += value.PaintList.IndexOf(_1.ID);
					break;
				}
				num += value.PaintList.Count;
			}
		}
		return num;
	}

	public static FillColorWallPaintingUIController.MuralAreaPos GetMuralState(this ConfigDataDunHuangMuralPaintInfo _1)
	{
		return _1.PrefabLabel switch
		{
			"BlockUp" => FillColorWallPaintingUIController.MuralAreaPos.Up, 
			"BlockD" => FillColorWallPaintingUIController.MuralAreaPos.Down, 
			"Block" => FillColorWallPaintingUIController.MuralAreaPos.Up, 
			_ => FillColorWallPaintingUIController.MuralAreaPos.All, 
		};
	}

	public static Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>> GetMuralRegionInfoDic()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in GetMuralInfoIdsByActivity(GetDunHuangActivityId()))
		{
			foreach (int paint in ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(item).PaintList)
			{
				hashSet.Add(paint);
			}
		}
		Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>> dictionary = new Dictionary<int, List<ConfigDataDunHuangMuralRegionInfo>>();
		foreach (ConfigDataDunHuangMuralRegionInfo value in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralRegionInfo().Values)
		{
			if (hashSet.Contains(value.BelongPaint))
			{
				if (!dictionary.ContainsKey(value.BelongPaint))
				{
					dictionary.Add(value.BelongPaint, new List<ConfigDataDunHuangMuralRegionInfo>());
				}
				dictionary.get_Item(value.BelongPaint).Add(value);
			}
		}
		return dictionary;
	}

	public static bool HasFillColorHistory(int _1, out List<DunHuangMuralRegionInfo> _1)
	{
		_1 = GameStaticVar.gamePlayer._0024LQD(_1);
		if (_1.Count == 0)
		{
			return false;
		}
		foreach (DunHuangMuralRegionInfo item in _1)
		{
			DunHuangPaintColorRGBInfo currentColor = item.CurrentColor;
			if (currentColor.P1 != 255 || currentColor.P2 != 255 || currentColor.P3 != 255 || currentColor.P4 != 0)
			{
				return true;
			}
		}
		return false;
	}

	public static DunHuangMuralRegionInfo GetMuralRegionInfo(int _1, int _1)
	{
		if (!HasFillColorHistory(_1, out var _2))
		{
			return null;
		}
		foreach (DunHuangMuralRegionInfo item in _2)
		{
			if (item.RegionId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static bool CanPaintMuralArea(int _1)
	{
		Debug.Log($"CanPaintMuralArea muralAreaId:{_1}");
		int _2;
		return GameStaticVar.gamePlayer._0024lQD(_1, _1: true, out _2);
	}

	public static int MaxColorCountInFillColorGame()
	{
		Dictionary<int, ConfigDataDunHuangMuralPaintInfo> allConfigDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralPaintInfo();
		int num = 0;
		foreach (ConfigDataDunHuangMuralPaintInfo value in allConfigDataDunHuangMuralPaintInfo.Values)
		{
			num = Math.Max(value.NeedColorInfos.Count, num);
		}
		return num;
	}

	public static bool IsColorUnlock(int _1)
	{
		return GameStaticVar.gamePlayer._0024KQD(_1);
	}

	public static bool IsButtonDown()
	{
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Began)
			{
				return true;
			}
		}
		else if (Input.GetMouseButtonDown(0))
		{
			return true;
		}
		return false;
	}

	public static bool IsClickTargetRegion(out Vector2 _1, string _1)
	{
		EventSystem current = EventSystem.current;
		PointerEventData pointerEventData = new PointerEventData(current);
		if (Input.touchCount > 0)
		{
			pointerEventData.position = Input.GetTouch(0).position;
		}
		else
		{
			pointerEventData.position = Input.mousePosition;
		}
		_1 = pointerEventData.position;
		List<RaycastResult> list = new List<RaycastResult>();
		current.RaycastAll(pointerEventData, list);
		if (list.Count == 0)
		{
			return false;
		}
		if (list.get_Item(0).gameObject.GetComponent<ButtonEx>() != null)
		{
			return false;
		}
		foreach (RaycastResult item in list)
		{
			if (item.gameObject.name == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static Vector2 GetPaintingPos()
	{
		if (Input.touchCount > 0)
		{
			return Input.GetTouch(0).position;
		}
		return Input.mousePosition;
	}

	public static bool IsButtonUp()
	{
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Ended)
			{
				return true;
			}
		}
		else if (Input.GetMouseButtonUp(0))
		{
			return true;
		}
		return false;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_DunHuang);
	}

	public static bool IsActivityOpen(bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DunHuang, _1))
		{
			return false;
		}
		if (!activityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static List<ConfigDataUnrealSeaInfo> GetConfList(ref ConfigDataUnrealSeaSetting _1)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return null;
		}
		if (m_unrealSeaInfos == null)
		{
			m_unrealSeaInfos = new List<ConfigDataUnrealSeaInfo>();
		}
		m_unrealSeaInfos.Clear();
		if (ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(activityInfo._0024pIe(), out _1))
		{
			int startID = _1.StartID;
			int endID = _1.EndID;
			for (int i = startID; i <= endID; i++)
			{
				ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
				if (configDataUnrealSeaInfo != null)
				{
					m_unrealSeaInfos.Add(configDataUnrealSeaInfo);
				}
			}
		}
		return m_unrealSeaInfos;
	}

	public static void UpdateRedPoint()
	{
		if (IsActivityOpen())
		{
			XianJianChallengeUtils.UpdateChallengeRedPoint();
			UpdateDunHuangMissionRedPoint();
			UpdateDunHuangPaintMuralRedPoint();
			UpdateDunHuangCardRedPoint();
		}
	}

	private static void UpdateDunHuangMissionRedPoint()
	{
		ConfigDataUnrealSeaSetting  = null;
		if (GetConfList(ref ) == null)
		{
			Debug.LogError("UpdateRedPoint confAll==null");
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG_MISSION), HasChapterListRedPoint() ? 1 : 0);
		}
	}

	private static void UpdateDunHuangCardRedPoint()
	{
		bool flag = false;
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo != null && activityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024QIe();
			int num = ((configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
			flag = GameStaticVar.gamePlayer._0024dxD(num, out var _);
		}
		Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG_CARD), flag ? 1 : 0);
	}

	public static void UpdateDunHuangPaintMuralRedPoint()
	{
		Dictionary<int, ConfigDataDunHuangMuralPaintInfo> allConfigDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralPaintInfo();
		int dunHuangActivityId = GetDunHuangActivityId();
		IEnumerable<int> dunHuangMuralIdsByActivity = ConfigDataLoader.Instance.GetDunHuangMuralIdsByActivity(dunHuangActivityId);
		foreach (ConfigDataDunHuangMuralPaintInfo value in allConfigDataDunHuangMuralPaintInfo.Values)
		{
			if (dunHuangMuralIdsByActivity.Contains(value.BelongBigMuralId()))
			{
				int num = value.IndexInActivity(dunHuangActivityId);
				bool flag = GameStaticVar.gamePlayer._0024lQD(value.ID, _1: false, out var _) && (LocalUserConfig.Instance.Data.DunHuangEnteredMuralAreaIds == null || !Enumerable.Contains(LocalUserConfig.Instance.Data.DunHuangEnteredMuralAreaIds, value.ID));
				string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG_PAINTMURAL_ID), num + 1);
				Debug.Log($"UpdateDunHuangPaintMuralRedPoint needRedPoint:{flag} redPointName:{text}");
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
			}
		}
	}

	public static void OnDunHuangMuralAreaBtnClick(int _1)
	{
		if (GameStaticVar.gamePlayer._0024lQD(_1, _1: false, out var _))
		{
			Debug.Log($"OnDunHuangMuralAreaBtnClick muralAreaId:{_1}");
			LocalUserConfig.Instance.AddEnteredDunHuangMuralArea(_1);
			UpdateDunHuangPaintMuralRedPoint();
		}
	}

	public static bool HasChapterListRedPoint()
	{
		int  = 0;
		int _2 = 0;
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_DunHuang, 10001, out _2);
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_DunHuang, 1002, out );
		if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo() == null)
		{
			return false;
		}
		ConfigDataUnrealSeaSetting _3 = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref _3);
		int _4 = 0;
		if (confList == null)
		{
			Debug.LogError("SetChapterListCheckedToday confAll==null");
			return false;
		}
		foreach (ConfigDataUnrealSeaInfo item in confList)
		{
			if (item.DaysSinceFuncOpen <= 0)
			{
				continue;
			}
			bool flag = GameStaticVar.gamePlayer._0024PzD(GetActivityInfo()._0024pIe(), item.ID, out _4);
			if (!GameStaticVar.gamePlayer._0024OzD(item.ID) & flag)
			{
				if ( == item.ID)
				{
					return _2 != GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
				}
				return true;
			}
		}
		return false;
	}

	public static void SetChapterListRedPoint()
	{
		GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_DunHuang, 10001);
		GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_DunHuang, 10001, GameStaticVar.playerContext.GetCurrServerTime().DayOfYear);
		ConfigDataUnrealSeaSetting  = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref );
		int _2 = 0;
		if (confList == null)
		{
			Debug.LogError("SetChapterListCheckedToday confAll==null");
			return;
		}
		foreach (ConfigDataUnrealSeaInfo item in confList)
		{
			if (item.DaysSinceFuncOpen > 0)
			{
				bool flag = GameStaticVar.gamePlayer._0024PzD(GetActivityInfo()._0024pIe(), item.ID, out _2);
				if (!GameStaticVar.gamePlayer._0024OzD(item.ID) & flag)
				{
					GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_DunHuang, 1002);
					GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_DunHuang, 1002, item.ID);
					return;
				}
			}
		}
		GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_DunHuang, 1002, .EndID);
	}

	public static int GetFirstUnlockedLevel()
	{
		ConfigDataUnrealSeaSetting  = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref );
		if ( != null && confList != null && confList.Count > 0)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = confList.get_Item(0);
			int _2 = 0;
			foreach (ConfigDataUnrealSeaInfo item in confList)
			{
				if (!GameStaticVar.gamePlayer._0024PzD(GetActivityInfo()._0024pIe(), item.ID, out _2))
				{
					break;
				}
				configDataUnrealSeaInfo = item;
			}
			return configDataUnrealSeaInfo?.ID ?? 0;
		}
		return 0;
	}

	public static ConfigDataUnrealSeaInfo GetUnrealSeaInfo(int _1, int _1)
	{
		ConfigDataUnrealSeaSetting _2 = null;
		GetConfList(ref _2);
		if (_2 == null)
		{
			Debug.LogError("confSeaSetting=null");
			return null;
		}
		int num = _2.StartID + (_1 - 1);
		try
		{
			return ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(num);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}

	public static bool GetIndexByUnrealSeaInfoId(int _1, out int _1, out int _1)
	{
		_1 = 1;
		_1 = 1;
		ConfigDataUnrealSeaSetting _2 = null;
		GetConfList(ref _2);
		if (_2 == null)
		{
			Debug.LogError("confSeaSetting=null");
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		ConfigDataDunHuangUIComplement configDataDunHuangUIComplement = ConfigDataLoader.Instance.GetConfigDataDunHuangUIComplement(_1);
		if (configDataUnrealSeaInfo == null)
		{
			Debug.LogError($"GetConfigDataUnrealSeaInfo = null {_1}");
			return false;
		}
		if (configDataDunHuangUIComplement == null)
		{
			Debug.LogError($"GetConfigDataDunHuangUIComplement = null {_1}");
			return false;
		}
		_1 = _1 - _2.StartID + 1;
		_1 = configDataDunHuangUIComplement.ChpaterIndex;
		return true;
	}

	public static ConfigDataDunHuangUIComplement GetDunHuangUIConfig(int _1, int _1)
	{
		ConfigDataUnrealSeaInfo unrealSeaInfo = GetUnrealSeaInfo(_1, _1);
		if (unrealSeaInfo == null)
		{
			Debug.LogError("unrealSeaConfig==null");
			return null;
		}
		ConfigDataDunHuangUIComplement configDataDunHuangUIComplement = ConfigDataLoader.Instance.GetConfigDataDunHuangUIComplement(unrealSeaInfo.ID);
		if (configDataDunHuangUIComplement == null)
		{
			Debug.LogError("uiConfig==null");
			return null;
		}
		return configDataDunHuangUIComplement;
	}

	public static int GetFirstStageIndexByChapterIndex(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataUnrealSeaSetting _2 = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref _2);
		for (int i = 0; i < confList.Count; i++)
		{
			int iD = confList.get_Item(i).ID;
			ConfigDataDunHuangUIComplement configDataDunHuangUIComplement = ConfigDataLoader.Instance.GetConfigDataDunHuangUIComplement(iD);
			if (configDataDunHuangUIComplement.ChpaterIndex == _1)
			{
				_1 = configDataDunHuangUIComplement.ID;
				return i + 1;
			}
		}
		return 1;
	}

	public static bool CanShowShareMuralBtn()
	{
		foreach (int item in GetMuralInfoIdsByActivity(GetDunHuangActivityId()))
		{
			foreach (int paint in ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(item).PaintList)
			{
				if (HasMuralAreaFillColor(ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(paint).ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasMuralAreaFillColor(int _1)
	{
		if (!GameStaticVar.gamePlayer._0024lQD(_1, _1: false, out var _))
		{
			return false;
		}
		if (!HasFillColorHistory(_1, out var _3))
		{
			return false;
		}
		foreach (DunHuangMuralRegionInfo item in _3)
		{
			if (item.CurrentColor.P1 != 255 || item.CurrentColor.P2 != 255 || item.CurrentColor.P3 != 255)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasBigMuralUnlocked(int _1)
	{
		foreach (int paint in ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(_1).PaintList)
		{
			if (!GameStaticVar.gamePlayer._0024lQD(paint, _1: false, out var _2))
			{
				DebugUtility._0024qdb("HasBigMuralUnlocked, errCode:{0}", _2);
				return false;
			}
		}
		return true;
	}

	public static bool HasBigMuralUnlockedAndFillColor(int _1)
	{
		if (!HasBigMuralUnlocked(_1))
		{
			return false;
		}
		foreach (int paint in ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(_1).PaintList)
		{
			if (HasMuralAreaFillColor(paint))
			{
				return true;
			}
		}
		return false;
	}

	public static int GetFirstColorId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1)?.NeedColorInfos.get_Item(0) ?? 0;
	}

	public static bool IsAllDunHuangStagesComplete()
	{
		ConfigDataUnrealSeaSetting  = null;
		GetConfList(ref );
		if ( != null && GameStaticVar.gamePlayer._0024OzD(.EndID))
		{
			return true;
		}
		return false;
	}

	public static bool HasAnyMuralShared(int _1 = 0)
	{
		return GameStaticVar.gamePlayer._0024nQD(_1);
	}

	public static ConfigDataMailInfo GetDunHuangShareMailInfo()
	{
		KeyValuePair<int, ConfigDataDunHuangMuralInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralInfo().First();
		return ConfigDataLoader.Instance.GetConfigDataMailInfo(keyValuePair.Value.ShareMail);
	}

	public static int GetDunHuangActivityId()
	{
		return GetActivityInfo()?._0024pIe() ?? 0;
	}

	public static List<int> GetMuralInfoIdsByActivity(int _1)
	{
		if (!(ConfigDataLoader.Instance.GetDunHuangMuralIdsByActivity(_1) is List<int> result))
		{
			return new List<int>();
		}
		return result;
	}

	public static ConfigDataDunHuangMuralPaintInfo GetPaintInfoByAreaIndex(int _1, int _1)
	{
		List<int> muralInfoIdsByActivity = GetMuralInfoIdsByActivity(_1);
		int num = 0;
		switch (_1)
		{
		case 1:
			num = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(0)).PaintList.get_Item(0);
			break;
		case 2:
			num = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(0)).PaintList.get_Item(1);
			break;
		case 3:
			num = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(1)).PaintList.get_Item(0);
			break;
		case 4:
			num = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(1)).PaintList.get_Item(1);
			break;
		case 5:
			num = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(2)).PaintList.get_Item(0);
			break;
		}
		return ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(num);
	}
}
