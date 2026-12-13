using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaCatalogueUICtrl_V2 : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_cfgItem;

	public List<UnRealSeaItemUICtrl_V2> mItems = new List<UnRealSeaItemUICtrl_V2>(3);

	private UnRealSeaUIController_V2 mRootCtrl;

	[AutoBind("./ListScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemObj;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Content;

	[AutoBind("./ListScrollView", AutoBindAttribute.InitState.NotInit, true)]
	public ScrollRect m_ListScroll;

	[AutoBind("./ListScrollView/Viewport/Content/Item1/ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj1;

	[AutoBind("./ListScrollView/Viewport/Content/Item2/ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj2;

	[AutoBind("./ListScrollView/Viewport/Content/Item3/ChapterButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj3;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimePeriold;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void ClearItem()
	{
		m_cfgItem = null;
	}

	public void Show(int _1 = 0)
	{
		ClearItem();
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		for (int i = mRootCtrl.m_belongtask.m_Cfg.StartID; i <= mRootCtrl.m_belongtask.m_Cfg.EndID; i++)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i));
		}
		if (mItems.Count == 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				UnRealSeaItemUICtrl_V2 unRealSeaItemUICtrl_V = null;
				if (j == 0)
				{
					unRealSeaItemUICtrl_V = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl_V2>(m_DetailObj1);
				}
				else if (j == 1)
				{
					unRealSeaItemUICtrl_V = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl_V2>(m_DetailObj2);
				}
				else
				{
					if (j != 2)
					{
						break;
					}
					unRealSeaItemUICtrl_V = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl_V2>(m_DetailObj3);
				}
				if (unRealSeaItemUICtrl_V != null)
				{
					mItems.Add(unRealSeaItemUICtrl_V);
					unRealSeaItemUICtrl_V.onSelect = OnSelectItem;
				}
			}
		}
		for (int k = 0; k < list.Count && k < mItems.Count; k++)
		{
			bool flag = PlayerContext.GamePlayer._0024yTD(mRootCtrl.m_belongtask.m_Cfg.ActivityID, list.get_Item(k).ID, out var _);
			int num = 0;
			int num2 = 0;
			if (!flag)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024eTD(mRootCtrl.m_belongtask.m_Cfg.ActivityID);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = PlayerContext.GetCurrServerTime();
					DateTime dateTime = iLBOperationalActivityBase._0024FCe();
					if (list.get_Item(k).DaysSinceFuncOpen > 0)
					{
						DateTime dateTime2 = dateTime.AddDays(list.get_Item(k).DaysSinceFuncOpen);
						if (currServerTime.Date < dateTime2.Date)
						{
							num = (dateTime2.Date - currServerTime.Date).Days;
						}
						else
						{
							dateTime2 = PlayerContext.GamePlayer._0024fDD(dateTime2);
							num2 = (int)Mathf.Ceil((float)(dateTime2 - currServerTime).TotalHours);
						}
					}
				}
			}
			bool flag2 = false;
			if (list.get_Item(k).DialogSectionId > 0)
			{
				flag2 = PlayerContext.GamePlayer._0024xTD(list.get_Item(k).ID);
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(list.get_Item(k).BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (PlayerContext.GamePlayer._0024WTD(configDataUnrealSeaBattleSectionInfo.StartLevel))
					{
						flag2 = true;
					}
				}
			}
			mItems.get_Item(k).Show(list.get_Item(k), !flag, num, num2, flag2);
		}
		ConfigDataUnrealSeaSetting cfg = mRootCtrl.m_belongtask.m_Cfg;
		if (cfg != null)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(cfg.ActivityID);
			if (activityInfo == null)
			{
				m_txtTimePeriold.SetActiveSafely(_1: false);
				return;
			}
			m_txtTimePeriold.SetActiveSafely(_1: true);
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_txtTimePeriold.text = activityInfo._0024FCe().ToString(text) + "-" + activityInfo._0024gCe().ToString(text);
		}
		else
		{
			m_txtTimePeriold.SetActiveSafely(_1: false);
		}
	}

	public void OnSelectItem(UnRealSeaItemUICtrl_V2 _1)
	{
		int _2 = 0;
		int activityID = mRootCtrl.m_belongtask.m_Cfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024yTD(activityID, _1.m_Cfg.ID, out _2))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024eTD(activityID);
			if (iLBOperationalActivityBase != null && _2 == 7310)
			{
				DateTime currServerTime = PlayerContext.GetCurrServerTime();
				DateTime dateTime = iLBOperationalActivityBase._0024FCe();
				if (_1.m_Cfg.DaysSinceFuncOpen > 0)
				{
					DateTime dateTime2 = dateTime.AddDays(_1.m_Cfg.DaysSinceFuncOpen);
					if (currServerTime.Date < dateTime2.Date)
					{
						int days = (dateTime2.Date - currServerTime.Date).Days;
						if (days > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityUnLockAfterDays), days));
							return;
						}
					}
				}
			}
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		m_cfgItem = _1.m_Cfg;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.m_Cfg.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		if (configDataUnrealSeaLevelInfo != null)
		{
			if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bDD(_1.m_energyCost))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				new UnRealSeaBattleReqNetTask(activityID, configDataUnrealSeaLevelInfo).Start();
			}
		}
	}

	public void SetRootControl(UnRealSeaUIController_V2 _1)
	{
		mRootCtrl = _1;
	}

	public void UpdateState()
	{
		Show((m_cfgItem != null) ? m_cfgItem.ID : 0);
	}
}
