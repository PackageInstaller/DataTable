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
		if (activityInfo._0024JCe(currServerTime) && !activityInfo._0024iCe(currServerTime))
		{
			XiYouUnitShowInfo curXiYOuUnitInfo = GetCurXiYOuUnitInfo();
			if (curXiYOuUnitInfo != null && !GameStaticVar.gamePlayer._0024lUd(GameFunctionType.GameFunctionType_Xiyou, curXiYOuUnitInfo.m_lineSectionId))
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_XIYOU_story, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_XIYOU_story, 0);
			}
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_XIYOU_MISSION, XiYouRogueEnterUIUtil.IsMissionComplete() ? 1 : 0);
			XianJianChallengeUtils.UpdateChallengeRedPoint();
		}
	}

	public static void RecordStoryRedPoint()
	{
		XiYouUnitShowInfo curXiYOuUnitInfo = GetCurXiYOuUnitInfo();
		if (curXiYOuUnitInfo != null && !GameStaticVar.gamePlayer._0024lUd(GameFunctionType.GameFunctionType_Xiyou, curXiYOuUnitInfo.m_lineSectionId))
		{
			GameStaticVar.gamePlayer._0024mUd(GameFunctionType.GameFunctionType_Xiyou);
			GameStaticVar.gamePlayer._0024NUd(GameFunctionType.GameFunctionType_Xiyou, curXiYOuUnitInfo.m_lineSectionId);
		}
	}

	public static void EnterXiYouEntry(UIIntent _1, Action _1)
	{
		GetActivityInfo()._0024dCe();
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Xiyou))
		{
			return;
		}
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_XiYouShowPv);
		bool xiYouFirstEnter = LocalUserConfig.Instance.Data.XiYouFirstEnter;
		Action closeDelegate = () =>
		{
			XiYouEntryUITask.StartUITask(_1, () =>
			{
				if (_1 != null)
				{
					_1();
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

	public static bool IsActivityOpen(bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return false;
		}
		if (!activityInfo._0024hCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static SpineActor CreateSpine(string _1, GameObject _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			Debug.LogWarning("In CreateSpine, get spine error !!!");
			return null;
		}
		SpineActor orAddComponent = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(_1), _1.transform).GetOrAddComponent<SpineActor>();
		orAddComponent.Init();
		return orAddComponent;
	}

	public static bool IsActivityEnd(bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return true;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Xiyou, _1))
		{
			return true;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (!activityInfo._0024JCe(currServerTime) || activityInfo._0024ICe(currServerTime))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return true;
		}
		return false;
	}

	public static DateTime GetLeftOpenTime(ConfigDataUnrealSeaInfo _1)
	{
		if (_1.DaysSinceFuncOpen == 0)
		{
			return DateTime.Now;
		}
		DateTime dateTime = GetActivityInfo()._0024FCe();
		GameStaticVar.gamePlayer._0024Jpd();
		DateTime dateTime2 = dateTime.AddDays(_1.DaysSinceFuncOpen);
		GameStaticVar.gamePlayer._0024fDD(dateTime2);
		return dateTime2;
	}

	public static string GetFormatDateTime(DateTime _1, DateTime _1)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
		return _1.ToString(text) + "-" + _1.ToString(text);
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
		if (activityInfo == null || !ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(activityInfo._0024dCe(), out m_configDataUnrealSea))
		{
			return;
		}
		int startID = m_configDataUnrealSea.StartID;
		int endID = m_configDataUnrealSea.EndID;
		int  = 0;
		for (int i = startID; i <= endID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo != null)
			{
				m_confList.Add(configDataUnrealSeaInfo);
				bool flag = GameStaticVar.gamePlayer._0024yTD(activityInfo._0024dCe(), configDataUnrealSeaInfo.ID, out );
				bool flag2 = GameStaticVar.gamePlayer._0024xTD(configDataUnrealSeaInfo.ID);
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

	public static XiYouUnitShowInfo GetCurXiYOuUnitInfoById(ConfigDataUnrealSeaInfo _1, LineSectionInfo _1)
	{
		XiYouUnitShowInfo xiYouUnitShowInfo = new XiYouUnitShowInfo
		{
			m_isComplete = GameStaticVar.gamePlayer._0024GuD(_1.SectionType, _1.SectionId)
		};
		ConfigDataLoader.Instance.GetConfigDataUnrealSeaLineExtInfo(_1.ID);
		xiYouUnitShowInfo.m_belongSeaInfo = _1;
		InitUnitIfo(xiYouUnitShowInfo, _1);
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
		xiYouUnitShowInfo.m_isComplete = GameStaticVar.gamePlayer._0024xTD(getCurSeaInfo.ID);
		ConfigDataUnrealSeaLineExtInfo configDataUnrealSeaLineExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLineExtInfo(getCurSeaInfo.ID);
		xiYouUnitShowInfo.m_belongSeaInfo = getCurSeaInfo;
		foreach (LineSectionInfo lineSection in configDataUnrealSeaLineExtInfo.LineSections)
		{
			InitUnitIfo(xiYouUnitShowInfo, lineSection);
			if (!GameStaticVar.gamePlayer._0024GuD(lineSection.SectionType, lineSection.SectionId))
			{
				break;
			}
		}
		if (GameStaticVar.gamePlayer._0024xTD(m_lastUnrealseaConf.ID))
		{
			int sectionId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_XiYouShowCloseId);
			if (LocalUserConfig.Instance.Data.XiYouEnter > 0)
			{
				sectionId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_XiYouShowCloseSpId);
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

	private static void InitUnitIfo(XiYouUnitShowInfo _1, LineSectionInfo _1)
	{
		_1.m_lineSectionType = _1.SectionType;
		_1.m_lineSectionId = _1.SectionId;
		if (_1.m_lineSectionType == UnrealSeaLineSectionType.UnrealSeaLineSectionType_Dialog)
		{
			ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1.SectionId);
			ConfigDataUnrealSeaDialogSectionInfoXYEx configDataUnrealSeaDialogSectionInfoXYEx = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfoXYEx(_1.SectionId);
			_1.m_name = configDataUnrealSeaDialogSectionInfoXYEx.Name;
			_1.m_desc = configDataUnrealSeaDialogSectionInfoXYEx.Desc;
			int show = configDataUnrealSeaDialogSectionInfoXYEx.Show;
			_1.m_xiYouShowConf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouShow(show);
			_1.m_energy = 0;
		}
		else
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.SectionId);
			ConfigDataUnrealSeaBattleSectionInfoXYEx configDataUnrealSeaBattleSectionInfoXYEx = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfoXYEx(_1.SectionId);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			_1.m_name = configDataUnrealSeaBattleSectionInfo.Name;
			_1.m_desc = configDataUnrealSeaBattleSectionInfoXYEx.Desc;
			int show2 = configDataUnrealSeaBattleSectionInfoXYEx.Show;
			_1.m_xiYouShowConf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouShow(show2);
			_1.m_energy = configDataUnrealSeaLevelInfo.FirstEnergySuccess;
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
		int  = 0;
		foreach (ConfigDataUnrealSeaInfo item in confSeaInfos)
		{
			bool flag = GameStaticVar.gamePlayer._0024yTD(activityInfo._0024dCe(), item.ID, out );
			bool flag2 = GameStaticVar.gamePlayer._0024xTD(item.ID);
			if (!flag && !flag2)
			{
				result = item.ID;
			}
		}
		return result;
	}

	public static DramaSequenceAnimationWrap LoadXiYouDrama(ConfigDataUnrealSeaXiYouShow _1, Transform _1)
	{
		try
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(_1.ShowAsset);
			return ((_1 != null) ? UnityEngine.Object.Instantiate(asset, _1) : UnityEngine.Object.Instantiate(asset)).GetComponent<DramaSequenceAnimationWrap>();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}
}
