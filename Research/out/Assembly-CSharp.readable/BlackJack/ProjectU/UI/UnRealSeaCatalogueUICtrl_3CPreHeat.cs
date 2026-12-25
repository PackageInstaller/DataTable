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

public sealed class UnRealSeaCatalogueUICtrl_3CPreHeat : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_cfgItem;

	public List<UnRealSeaItemUICtrl_3CPreHeat> mItems = new List<UnRealSeaItemUICtrl_3CPreHeat>(3);

	private UnRealSeaUIController_3CPreHeat mRootCtrl;

	[AutoBind("./Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj1;

	[AutoBind("./Content/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj2;

	[AutoBind("./Content/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj3;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimePeriold;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void ClearItem()
	{
		m_cfgItem = null;
	}

	public void Show(int p1 = 0)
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
				UnRealSeaItemUICtrl_3CPreHeat unRealSeaItemUICtrl_3CPreHeat = null;
				if (j == 0)
				{
					unRealSeaItemUICtrl_3CPreHeat = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl_3CPreHeat>(m_DetailObj1);
				}
				else if (j == 1)
				{
					unRealSeaItemUICtrl_3CPreHeat = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl_3CPreHeat>(m_DetailObj2);
				}
				else
				{
					if (j != 2)
					{
						break;
					}
					unRealSeaItemUICtrl_3CPreHeat = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl_3CPreHeat>(m_DetailObj3);
				}
				if (unRealSeaItemUICtrl_3CPreHeat != null)
				{
					mItems.Add(unRealSeaItemUICtrl_3CPreHeat);
					unRealSeaItemUICtrl_3CPreHeat.onSelect = OnSelectItem;
				}
			}
		}
		for (int k = 0; k < list.Count && k < mItems.Count; k++)
		{
			bool flag = PlayerContext.GamePlayer._0024Rae(mRootCtrl.m_belongtask.m_Cfg.ActivityID, list.get_Item(k).ID, out var _);
			int p3 = 0;
			int p4 = 0;
			if (!flag)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024XZD(mRootCtrl.m_belongtask.m_Cfg.ActivityID);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = PlayerContext.GetCurrServerTime();
					DateTime dateTime = iLBOperationalActivityBase._0024Gke();
					if (list.get_Item(k).DaysSinceFuncOpen > 0)
					{
						DateTime p5 = dateTime.AddDays(list.get_Item(k).DaysSinceFuncOpen);
						if (currServerTime.Date < p5.Date)
						{
							p3 = (p5.Date - currServerTime.Date).Days;
						}
						else
						{
							p5 = PlayerContext.GamePlayer._0024FJD(p5);
							p4 = (int)Mathf.Ceil((float)(p5 - currServerTime).TotalHours);
						}
					}
				}
			}
			bool p6 = false;
			if (list.get_Item(k).DialogSectionId > 0)
			{
				p6 = PlayerContext.GamePlayer._0024Qae(list.get_Item(k).ID);
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(list.get_Item(k).BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (PlayerContext.GamePlayer._0024qae(configDataUnrealSeaBattleSectionInfo.StartLevel))
					{
						p6 = true;
					}
				}
			}
			mItems.get_Item(k).Show(list.get_Item(k), !flag, p3, p4, p6);
		}
		ConfigDataUnrealSeaSetting cfg = mRootCtrl.m_belongtask.m_Cfg;
		if (cfg != null)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(cfg.ActivityID);
			if (activityInfo == null)
			{
				m_txtTimePeriold.SetActiveSafely(p2: false);
				return;
			}
			m_txtTimePeriold.SetActiveSafely(p2: true);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_txtTimePeriold.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024hke().ToString(text);
		}
		else
		{
			m_txtTimePeriold.SetActiveSafely(p2: false);
		}
	}

	public void OnSelectItem(UnRealSeaItemUICtrl_3CPreHeat p1)
	{
		int p2 = 0;
		int activityID = mRootCtrl.m_belongtask.m_Cfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024Rae(activityID, p1.m_Cfg.ID, out p2))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024XZD(activityID);
			if (iLBOperationalActivityBase != null && p2 == 7310)
			{
				DateTime currServerTime = PlayerContext.GetCurrServerTime();
				DateTime dateTime = iLBOperationalActivityBase._0024Gke();
				if (p1.m_Cfg.DaysSinceFuncOpen > 0)
				{
					DateTime dateTime2 = dateTime.AddDays(p1.m_Cfg.DaysSinceFuncOpen);
					if (currServerTime.Date < dateTime2.Date)
					{
						int days = (dateTime2.Date - currServerTime.Date).Days;
						if (days > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), days));
							return;
						}
					}
				}
			}
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		m_cfgItem = p1.m_Cfg;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.m_Cfg.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo == null)
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		if (configDataUnrealSeaLevelInfo != null)
		{
			if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024BJD(p1.m_energyCost))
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

	public void SetRootControl(UnRealSeaUIController_3CPreHeat p1)
	{
		mRootCtrl = p1;
	}

	public void UpdateState()
	{
		Show((m_cfgItem != null) ? m_cfgItem.ID : 0);
	}
}
