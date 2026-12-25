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

public sealed class FestivalSpCatalogueLevelController : UIControllerBase
{
	private List<ConfigDataUnrealSeaInfo> m_activitycfg = new List<ConfigDataUnrealSeaInfo>();

	public ConfigDataUnrealSeaInfo m_cfgItem;

	public List<FestivalSpLevelItemController> m_items = new List<FestivalSpLevelItemController>(3);

	public FestivalSpLevelUIController m_rootCtrl;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./ListScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./ListScrollView/Viewport/Content/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2;

	[AutoBind("./ListScrollView/Viewport/Content/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item3;

	[AutoBind("./ListScrollView/Viewport/Content/Item4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item4;

	[AutoBind("./ListScrollView/Viewport/Content/Item5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item5;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public int ActivityId => m_rootCtrl.m_belongtask.ConfSeaSetting.ActivityID;

	public ILBOperationalActivityBase ActivityInfo => GameStaticVar.gamePlayer._0024XZD(ActivityId);

	public void ShowView(int p1 = 0)
	{
		m_cfgItem = null;
		InitData();
		UpdateTimeText();
		ShowList();
	}

	public void ClearCache()
	{
		m_cfgItem = null;
	}

	public void InitData()
	{
		m_cfgItem = null;
		m_activitycfg.Clear();
		if (m_rootCtrl.m_belongtask.ConfSeaSetting != null)
		{
			for (int i = m_rootCtrl.m_belongtask.ConfSeaSetting.StartID; i <= m_rootCtrl.m_belongtask.ConfSeaSetting.EndID; i++)
			{
				m_activitycfg.Add(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i));
			}
		}
	}

	public void SetRootControl(FestivalSpLevelUIController p1)
	{
		m_rootCtrl = p1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[5] { m_item1, m_item2, m_item3, m_item4, m_item5 };
		for (int i = 0; i < array.Length; i++)
		{
			FestivalSpLevelItemController festivalSpLevelItemController = GameObjectUtility.AddControllerToGameObject<FestivalSpLevelItemController>(array[i]);
			m_items.Add(festivalSpLevelItemController);
			festivalSpLevelItemController.onSelect = OnSelectItem;
		}
	}

	private void ShowList()
	{
		m_items.ForEach((FestivalSpLevelItemController p5) =>
		{
			p5.SetActiveSafely(p2: false);
		});
		for (int num = 0; num < m_activitycfg.Count && num < m_items.Count; num++)
		{
			bool flag = GameStaticVar.gamePlayer._0024Rae(ActivityId, m_activitycfg.get_Item(num).ID, out var _);
			bool p2 = false;
			if (m_activitycfg.get_Item(num).DialogSectionId > 0)
			{
				p2 = GameStaticVar.gamePlayer._0024Qae(m_activitycfg.get_Item(num).ID);
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(m_activitycfg.get_Item(num).BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (GameStaticVar.gamePlayer._0024qae(configDataUnrealSeaBattleSectionInfo.StartLevel))
					{
						p2 = true;
					}
				}
			}
			int p3 = 0;
			int p4 = 0;
			GetLeftDay(m_activitycfg.get_Item(num), ref p3, ref p4);
			m_items.get_Item(num).Show(m_activitycfg.get_Item(num), !flag, p3, p4, p2);
			m_items.get_Item(num).SetActiveSafely(p2: true);
		}
	}

	private void GetLeftDay(ConfigDataUnrealSeaInfo p1, ref int p2, ref int p3)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = iLBOperationalActivityBase._0024Gke();
		if (p1.DaysSinceFuncOpen > 0)
		{
			DateTime p4 = dateTime.AddDays(p1.DaysSinceFuncOpen);
			if (currServerTime.Date < p4.Date)
			{
				p2 = (p4.Date - currServerTime.Date).Days;
				return;
			}
			p4 = GameStaticVar.gamePlayer._0024FJD(p4);
			p3 = (int)Mathf.Ceil((float)(p4 - currServerTime).TotalHours);
		}
	}

	private void UpdateTimeText()
	{
		ConfigDataUnrealSeaSetting confSeaSetting = m_rootCtrl.m_belongtask.ConfSeaSetting;
		if (confSeaSetting != null)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(confSeaSetting.ActivityID);
			if (activityInfo == null)
			{
				m_titleText.SetActiveSafely(p2: false);
				return;
			}
			m_titleText.SetActiveSafely(p2: true);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_titleText.text = activityInfo._0024Gke().ToString(text) + "-" + activityInfo._0024hke().ToString(text);
		}
		else
		{
			m_titleText.SetActiveSafely(p2: false);
		}
	}

	private void OnSelectItem(FestivalSpLevelItemController p1)
	{
		IsItemOpen(ActivityId, p1.m_Cfg, p3: true);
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
				new UnRealSeaBattleReqNetTask(ActivityId, configDataUnrealSeaLevelInfo).Start();
			}
		}
	}

	private bool IsItemOpen(int p1, ConfigDataUnrealSeaInfo p2, bool p3 = false)
	{
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024Rae(p1, p2.ID, out p4))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
			if (iLBOperationalActivityBase != null && p4 == 7310)
			{
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime dateTime = iLBOperationalActivityBase._0024Gke();
				if (p2.DaysSinceFuncOpen > 0)
				{
					DateTime dateTime2 = dateTime.AddDays(p2.DaysSinceFuncOpen);
					if (currServerTime.Date < dateTime2.Date)
					{
						int days = (dateTime2.Date - currServerTime.Date).Days;
						if (days > 0)
						{
							string p5 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), days);
							if (p3)
							{
								TipWindowUITask.ShowTipWindow(p5);
							}
							return false;
						}
					}
				}
			}
			if (p3)
			{
				TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
	}
}
