using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class XiYouUtils
{
	private static ConfigDataUnrealSeaSetting m_configDataUnrealSea = null;

	private static List<ConfigDataUnrealSeaInfo> m_confList = new List<ConfigDataUnrealSeaInfo>();

	private static ConfigDataUnrealSeaInfo m_curUnrealSeaConf = null;

	private static ConfigDataUnrealSeaInfo m_lastUnrealseaConf;

	public static void UpdateRedPoint()
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (activityInfo._0024Kke(currServerTime) && !activityInfo._0024jke(currServerTime))
		{
			XiYouUnitShowInfo curXiYOuUnitInfo = GetCurXiYOuUnitInfo();
			if (curXiYOuUnitInfo != null && !GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_Xiyou, curXiYOuUnitInfo.m_lineSectionId))
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_XIYOU_story, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_XIYOU_story, 0);
			}
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_XIYOU_MISSION, XiYouRogueEnterUIUtil.IsMissionComplete() ? 1 : 0);
			XianJianChallengeUtils.UpdateChallengeRedPoint();
		}
	}

	public static void RecordStoryRedPoint()
	{
		XiYouUnitShowInfo curXiYOuUnitInfo = GetCurXiYOuUnitInfo();
		if (curXiYOuUnitInfo != null && !GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_Xiyou, curXiYOuUnitInfo.m_lineSectionId))
		{
			GameStaticVar.gamePlayer._0024yaD(GameFunctionType.GameFunctionType_Xiyou);
			GameStaticVar.gamePlayer._0024ZaD(GameFunctionType.GameFunctionType_Xiyou, curXiYOuUnitInfo.m_lineSectionId);
		}
	}

	public static void EnterXiYouEntry(UIIntent p1, Action p2)
	{
		GetActivityInfo()._0024eke();
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Xiyou))
		{
			return;
		}
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_XiYouShowPv);
		bool xiYouFirstEnter = LocalUserConfig.Instance.Data.XiYouFirstEnter;
		Action closeDelegate = () =>
		{
			XiYouEntryUITask.StartUITask(p1, () =>
			{
				if (p2 != null)
				{
					p2();
				}
			});
		};
		LocalUserConfig.Instance.Data.XiYouFirstEnter = false;
		LocalUserConfig.Instance.Save();
		if (xiYouFirstEnter && num != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(num);
			if (configDataCutInVideo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					closeDelegate();
				});
				return;
			}
		}
		closeDelegate();
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_XiyouStory);
	}

	public static bool IsActivityOpen(bool p1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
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

	public static SpineActor CreateSpine(string p1, GameObject p2)
	{
		if (p2 == null || string.IsNullOrEmpty(p1))
		{
			Debug.LogWarning("In CreateSpine, get spine error !!!");
			return null;
		}
		SpineActor orAddComponent = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(p1), p2.transform).GetOrAddComponent<SpineActor>();
		orAddComponent.Init();
		return orAddComponent;
	}

	public static bool IsActivityEnd(bool p1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return true;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Xiyou, p1))
		{
			return true;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (!activityInfo._0024Kke(currServerTime) || activityInfo._0024Jke(currServerTime))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return true;
		}
		return false;
	}

	public static DateTime GetLeftOpenTime(ConfigDataUnrealSeaInfo p1)
	{
		if (p1.DaysSinceFuncOpen == 0)
		{
			return DateTime.Now;
		}
		DateTime dateTime = GetActivityInfo()._0024Gke();
		GameStaticVar.gamePlayer._0024PUd();
		DateTime dateTime2 = dateTime.AddDays(p1.DaysSinceFuncOpen);
		GameStaticVar.gamePlayer._0024FJD(dateTime2);
		return dateTime2;
	}

	public static string GetFormatDateTime(DateTime p1, DateTime p2)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
		return p1.ToString(text) + "-" + p2.ToString(text);
	}

	public static void ClearInfo()
	{
		m_confList.Clear();
		m_curUnrealSeaConf = null;
		m_configDataUnrealSea = null;
		m_lastUnrealseaConf = null;
	}

	public static void InitData()
	{
		m_curUnrealSeaConf = null;
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null || !ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(activityInfo._0024eke(), out m_configDataUnrealSea))
		{
			return;
		}
		int startID = m_configDataUnrealSea.StartID;
		int endID = m_configDataUnrealSea.EndID;
		int p = 0;
		for (int i = startID; i <= endID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo != null)
			{
				m_confList.Add(configDataUnrealSeaInfo);
				bool flag = GameStaticVar.gamePlayer._0024Rae(activityInfo._0024eke(), configDataUnrealSeaInfo.ID, out p);
				bool flag2 = GameStaticVar.gamePlayer._0024Qae(configDataUnrealSeaInfo.ID);
				if (flag && (!flag2 || i == endID))
				{
					m_curUnrealSeaConf = configDataUnrealSeaInfo;
				}
			}
		}
		m_lastUnrealseaConf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(endID);
	}

	public static ConfigDataUnrealSeaSetting GetConfSeaSetting()
	{
		if (m_configDataUnrealSea == null)
		{
			InitData();
		}
		return m_configDataUnrealSea;
	}

	public static List<ConfigDataUnrealSeaInfo> GetConfSeaInfos()
	{
		if (m_confList == null || m_confList.Count == 0)
		{
			InitData();
		}
		return m_confList;
	}

	public static ConfigDataUnrealSeaInfo GetGetCurSeaInfo()
	{
		if (m_confList == null || m_confList.Count == 0)
		{
			InitData();
		}
		return m_curUnrealSeaConf;
	}

	public static XiYouUnitShowInfo GetCurXiYOuUnitInfoById(ConfigDataUnrealSeaInfo p1, LineSectionInfo p2)
	{
		XiYouUnitShowInfo xiYouUnitShowInfo = new XiYouUnitShowInfo
		{
			m_isComplete = GameStaticVar.gamePlayer._0024aAe(p2.SectionType, p2.SectionId)
		};
		ConfigDataLoader.Instance.GetConfigDataUnrealSeaLineExtInfo(p1.ID);
		xiYouUnitShowInfo.m_belongSeaInfo = p1;
		InitUnitIfo(xiYouUnitShowInfo, p2);
		xiYouUnitShowInfo.m_isReview = true;
		return xiYouUnitShowInfo;
	}

	public static XiYouUnitShowInfo GetCurXiYOuUnitInfo()
	{
		ConfigDataUnrealSeaInfo getCurSeaInfo = GetGetCurSeaInfo();
		if (getCurSeaInfo == null)
		{
			return null;
		}
		XiYouUnitShowInfo xiYouUnitShowInfo = new XiYouUnitShowInfo();
		xiYouUnitShowInfo.m_isComplete = GameStaticVar.gamePlayer._0024Qae(getCurSeaInfo.ID);
		ConfigDataUnrealSeaLineExtInfo configDataUnrealSeaLineExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLineExtInfo(getCurSeaInfo.ID);
		xiYouUnitShowInfo.m_belongSeaInfo = getCurSeaInfo;
		foreach (LineSectionInfo lineSection in configDataUnrealSeaLineExtInfo.LineSections)
		{
			InitUnitIfo(xiYouUnitShowInfo, lineSection);
			if (!GameStaticVar.gamePlayer._0024aAe(lineSection.SectionType, lineSection.SectionId))
			{
				break;
			}
		}
		if (GameStaticVar.gamePlayer._0024Qae(m_lastUnrealseaConf.ID))
		{
			int sectionId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_XiYouShowCloseId);
			if (LocalUserConfig.Instance.Data.XiYouEnter > 0)
			{
				sectionId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_XiYouShowCloseSpId);
			}
			Debug.LogError("LocalUserConfig.Instance.Data.XiYouEnter is " + LocalUserConfig.Instance.Data.XiYouEnter);
			LineSectionInfo lineSectionInfo = new LineSectionInfo();
			lineSectionInfo.SectionId = sectionId;
			lineSectionInfo.SectionType = UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog;
			xiYouUnitShowInfo.m_isCaiDan = true;
			InitUnitIfo(xiYouUnitShowInfo, lineSectionInfo);
		}
		return xiYouUnitShowInfo;
	}

	private static void InitUnitIfo(XiYouUnitShowInfo p1, LineSectionInfo p2)
	{
		p1.m_lineSectionType = p2.SectionType;
		p1.m_lineSectionId = p2.SectionId;
		if (p1.m_lineSectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
		{
			ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p2.SectionId);
			ConfigDataUnrealSeaDialogSectionInfoXYEx configDataUnrealSeaDialogSectionInfoXYEx = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfoXYEx(p2.SectionId);
			p1.m_name = configDataUnrealSeaDialogSectionInfoXYEx.Name;
			p1.m_desc = configDataUnrealSeaDialogSectionInfoXYEx.Desc;
			int show = configDataUnrealSeaDialogSectionInfoXYEx.Show;
			p1.m_xiYouShowConf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouShow(show);
			p1.m_energy = 0;
		}
		else
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p2.SectionId);
			ConfigDataUnrealSeaBattleSectionInfoXYEx configDataUnrealSeaBattleSectionInfoXYEx = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfoXYEx(p2.SectionId);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			p1.m_name = configDataUnrealSeaBattleSectionInfo.Name;
			p1.m_desc = configDataUnrealSeaBattleSectionInfoXYEx.Desc;
			int show2 = configDataUnrealSeaBattleSectionInfoXYEx.Show;
			p1.m_xiYouShowConf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouShow(show2);
			p1.m_energy = configDataUnrealSeaLevelInfo.FirstEnergySuccess;
		}
	}

	public static int GetNextSeaInfoId()
	{
		List<ConfigDataUnrealSeaInfo> confSeaInfos = GetConfSeaInfos();
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return 0;
		}
		int result = 0;
		int p = 0;
		foreach (ConfigDataUnrealSeaInfo item in confSeaInfos)
		{
			bool flag = GameStaticVar.gamePlayer._0024Rae(activityInfo._0024eke(), item.ID, out p);
			bool flag2 = GameStaticVar.gamePlayer._0024Qae(item.ID);
			if (!flag && !flag2)
			{
				result = item.ID;
			}
		}
		return result;
	}

	public static DramaSequenceAnimationWrap LoadXiYouDrama(ConfigDataUnrealSeaXiYouShow p1, Transform p2)
	{
		try
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(p1.ShowAsset);
			return ((p2 != null) ? UnityEngine.Object.Instantiate(asset, p2) : UnityEngine.Object.Instantiate(asset)).GetComponent<DramaSequenceAnimationWrap>();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}
}
