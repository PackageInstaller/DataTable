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

	public static int BelongBigMuralId(this ConfigDataDunHuangMuralPaintInfo p1)
	{
		foreach (ConfigDataDunHuangMuralInfo value in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralInfo().Values)
		{
			if (value.PaintList.Contains(p1.ID))
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static int IndexInActivity(this ConfigDataDunHuangMuralPaintInfo p1, int p2)
	{
		int num = 0;
		foreach (ConfigDataDunHuangMuralInfo value in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralInfo().Values)
		{
			if (value.ActivityId == p2)
			{
				if (value.PaintList.Contains(p1.ID))
				{
					num += value.PaintList.IndexOf(p1.ID);
					break;
				}
				num += value.PaintList.Count;
			}
		}
		return num;
	}

	public static FillColorWallPaintingUIController.MuralAreaPos GetMuralState(this ConfigDataDunHuangMuralPaintInfo p1)
	{
		return p1.PrefabLabel switch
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

	public static bool HasFillColorHistory(int p1, out List<DunHuangMuralRegionInfo> p2)
	{
		p2 = GameStaticVar.gamePlayer._0024NRD(p1);
		if (p2.Count == 0)
		{
			return false;
		}
		foreach (DunHuangMuralRegionInfo item in p2)
		{
			DunHuangPaintColorRGBInfo currentColor = item.CurrentColor;
			if (currentColor.P1 != 255 || currentColor.P2 != 255 || currentColor.P3 != 255 || currentColor.P4 != 0)
			{
				return true;
			}
		}
		return false;
	}

	public static DunHuangMuralRegionInfo GetMuralRegionInfo(int p1, int p2)
	{
		if (!HasFillColorHistory(p1, out var p3))
		{
			return null;
		}
		foreach (DunHuangMuralRegionInfo item in p3)
		{
			if (item.RegionId == p2)
			{
				return item;
			}
		}
		return null;
	}

	public static bool CanPaintMuralArea(int p1)
	{
		Debug.Log($"CanPaintMuralArea muralAreaId:{p1}");
		int p2;
		return GameStaticVar.gamePlayer._0024nRD(p1, p2: true, out p2);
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

	public static bool IsColorUnlock(int p1)
	{
		return GameStaticVar.gamePlayer._0024MRD(p1);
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

	public static bool IsClickTargetRegion(out Vector2 p1, string p2)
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
		p1 = pointerEventData.position;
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
			if (item.gameObject.name == p2)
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

	public static bool IsActivityOpen(bool p1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DunHuang, p1))
		{
			return false;
		}
		if (!activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static List<ConfigDataUnrealSeaInfo> GetConfList(ref ConfigDataUnrealSeaSetting p1)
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
		if (ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(activityInfo._0024eke(), out p1))
		{
			int startID = p1.StartID;
			int endID = p1.EndID;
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
		ConfigDataUnrealSeaSetting p = null;
		if (GetConfList(ref p) == null)
		{
			Debug.LogError("UpdateRedPoint confAll==null");
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG_MISSION), HasChapterListRedPoint() ? 1 : 0);
		}
	}

	private static void UpdateDunHuangCardRedPoint()
	{
		bool flag = false;
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo != null && activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024Fke();
			int p = ((configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
			flag = GameStaticVar.gamePlayer._0024fyD(p, out var _);
		}
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG_CARD), flag ? 1 : 0);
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
				bool flag = GameStaticVar.gamePlayer._0024nRD(value.ID, p2: false, out var _) && (LocalUserConfig.Instance.Data.DunHuangEnteredMuralAreaIds == null || !Enumerable.Contains(LocalUserConfig.Instance.Data.DunHuangEnteredMuralAreaIds, value.ID));
				string text = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG_PAINTMURAL_ID), num + 1);
				Debug.Log($"UpdateDunHuangPaintMuralRedPoint needRedPoint:{flag} redPointName:{text}");
				Singleton<RedPointSystem>.Instance._0024WPb(text, flag ? 1 : 0);
			}
		}
	}

	public static void OnDunHuangMuralAreaBtnClick(int p1)
	{
		if (GameStaticVar.gamePlayer._0024nRD(p1, p2: false, out var _))
		{
			Debug.Log($"OnDunHuangMuralAreaBtnClick muralAreaId:{p1}");
			LocalUserConfig.Instance.AddEnteredDunHuangMuralArea(p1);
			UpdateDunHuangPaintMuralRedPoint();
		}
	}

	public static bool HasChapterListRedPoint()
	{
		int p = 0;
		int p2 = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_DunHuang, 10001, out p2);
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_DunHuang, 1002, out p);
		if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p) == null)
		{
			return false;
		}
		ConfigDataUnrealSeaSetting p3 = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref p3);
		int p4 = 0;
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
			bool flag = GameStaticVar.gamePlayer._0024Rae(GetActivityInfo()._0024eke(), item.ID, out p4);
			if (!GameStaticVar.gamePlayer._0024Qae(item.ID) & flag)
			{
				if (p == item.ID)
				{
					return p2 != GameStaticVar.playerContext.GetCurrServerTime().DayOfYear;
				}
				return true;
			}
		}
		return false;
	}

	public static void SetChapterListRedPoint()
	{
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_DunHuang, 10001);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_DunHuang, 10001, GameStaticVar.playerContext.GetCurrServerTime().DayOfYear);
		ConfigDataUnrealSeaSetting p = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref p);
		int p2 = 0;
		if (confList == null)
		{
			Debug.LogError("SetChapterListCheckedToday confAll==null");
			return;
		}
		foreach (ConfigDataUnrealSeaInfo item in confList)
		{
			if (item.DaysSinceFuncOpen > 0)
			{
				bool flag = GameStaticVar.gamePlayer._0024Rae(GetActivityInfo()._0024eke(), item.ID, out p2);
				if (!GameStaticVar.gamePlayer._0024Qae(item.ID) & flag)
				{
					GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_DunHuang, 1002);
					GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_DunHuang, 1002, item.ID);
					return;
				}
			}
		}
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_DunHuang, 1002, p.EndID);
	}

	public static int GetFirstUnlockedLevel()
	{
		ConfigDataUnrealSeaSetting p = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref p);
		if (p != null && confList != null && confList.Count > 0)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = confList.get_Item(0);
			int p2 = 0;
			foreach (ConfigDataUnrealSeaInfo item in confList)
			{
				if (!GameStaticVar.gamePlayer._0024Rae(GetActivityInfo()._0024eke(), item.ID, out p2))
				{
					break;
				}
				configDataUnrealSeaInfo = item;
			}
			return configDataUnrealSeaInfo?.ID ?? 0;
		}
		return 0;
	}

	public static ConfigDataUnrealSeaInfo GetUnrealSeaInfo(int p1, int p2)
	{
		ConfigDataUnrealSeaSetting p3 = null;
		GetConfList(ref p3);
		if (p3 == null)
		{
			Debug.LogError("confSeaSetting=null");
			return null;
		}
		int p4 = p3.StartID + (p2 - 1);
		try
		{
			return ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p4);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}

	public static bool GetIndexByUnrealSeaInfoId(int p1, out int p2, out int p3)
	{
		p2 = 1;
		p3 = 1;
		ConfigDataUnrealSeaSetting p4 = null;
		GetConfList(ref p4);
		if (p4 == null)
		{
			Debug.LogError("confSeaSetting=null");
			return false;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		ConfigDataDunHuangUIComplement configDataDunHuangUIComplement = ConfigDataLoader.Instance.GetConfigDataDunHuangUIComplement(p1);
		if (configDataUnrealSeaInfo == null)
		{
			Debug.LogError($"GetConfigDataUnrealSeaInfo = null {p1}");
			return false;
		}
		if (configDataDunHuangUIComplement == null)
		{
			Debug.LogError($"GetConfigDataDunHuangUIComplement = null {p1}");
			return false;
		}
		p3 = p1 - p4.StartID + 1;
		p2 = configDataDunHuangUIComplement.ChpaterIndex;
		return true;
	}

	public static ConfigDataDunHuangUIComplement GetDunHuangUIConfig(int p1, int p2)
	{
		ConfigDataUnrealSeaInfo unrealSeaInfo = GetUnrealSeaInfo(p1, p2);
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

	public static int GetFirstStageIndexByChapterIndex(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataUnrealSeaSetting p3 = null;
		List<ConfigDataUnrealSeaInfo> confList = GetConfList(ref p3);
		for (int i = 0; i < confList.Count; i++)
		{
			int iD = confList.get_Item(i).ID;
			ConfigDataDunHuangUIComplement configDataDunHuangUIComplement = ConfigDataLoader.Instance.GetConfigDataDunHuangUIComplement(iD);
			if (configDataDunHuangUIComplement.ChpaterIndex == p1)
			{
				p2 = configDataDunHuangUIComplement.ID;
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

	public static bool HasMuralAreaFillColor(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024nRD(p1, p2: false, out var _))
		{
			return false;
		}
		if (!HasFillColorHistory(p1, out var p3))
		{
			return false;
		}
		foreach (DunHuangMuralRegionInfo item in p3)
		{
			if (item.CurrentColor.P1 != 255 || item.CurrentColor.P2 != 255 || item.CurrentColor.P3 != 255)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasBigMuralUnlocked(int p1)
	{
		foreach (int paint in ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(p1).PaintList)
		{
			if (!GameStaticVar.gamePlayer._0024nRD(paint, p2: false, out var p2))
			{
				DebugUtility._0024VDb("HasBigMuralUnlocked, errCode:{0}", p2);
				return false;
			}
		}
		return true;
	}

	public static bool HasBigMuralUnlockedAndFillColor(int p1)
	{
		if (!HasBigMuralUnlocked(p1))
		{
			return false;
		}
		foreach (int paint in ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(p1).PaintList)
		{
			if (HasMuralAreaFillColor(paint))
			{
				return true;
			}
		}
		return false;
	}

	public static int GetFirstColorId(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1)?.NeedColorInfos.get_Item(0) ?? 0;
	}

	public static bool IsAllDunHuangStagesComplete()
	{
		ConfigDataUnrealSeaSetting p = null;
		GetConfList(ref p);
		if (p != null && GameStaticVar.gamePlayer._0024Qae(p.EndID))
		{
			return true;
		}
		return false;
	}

	public static bool HasAnyMuralShared(int p1 = 0)
	{
		return GameStaticVar.gamePlayer._0024pRD(p1);
	}

	public static ConfigDataMailInfo GetDunHuangShareMailInfo()
	{
		KeyValuePair<int, ConfigDataDunHuangMuralInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralInfo().First();
		return ConfigDataLoader.Instance.GetConfigDataMailInfo(keyValuePair.Value.ShareMail);
	}

	public static int GetDunHuangActivityId()
	{
		return GetActivityInfo()?._0024eke() ?? 0;
	}

	public static List<int> GetMuralInfoIdsByActivity(int p1)
	{
		if (!(ConfigDataLoader.Instance.GetDunHuangMuralIdsByActivity(p1) is List<int> result))
		{
			return new List<int>();
		}
		return result;
	}

	public static ConfigDataDunHuangMuralPaintInfo GetPaintInfoByAreaIndex(int p1, int p2)
	{
		List<int> muralInfoIdsByActivity = GetMuralInfoIdsByActivity(p1);
		int p3 = 0;
		switch (p2)
		{
		case 1:
			p3 = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(0)).PaintList.get_Item(0);
			break;
		case 2:
			p3 = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(0)).PaintList.get_Item(1);
			break;
		case 3:
			p3 = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(1)).PaintList.get_Item(0);
			break;
		case 4:
			p3 = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(1)).PaintList.get_Item(1);
			break;
		case 5:
			p3 = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(muralInfoIdsByActivity.get_Item(2)).PaintList.get_Item(0);
			break;
		}
		return ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p3);
	}
}
