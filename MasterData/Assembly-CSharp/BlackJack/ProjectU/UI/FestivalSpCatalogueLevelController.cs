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

	public ILBOperationalActivityBase ActivityInfo => GameStaticVar.gamePlayer._0024eTD(ActivityId);

	public void ShowView(int _1 = 0)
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

	public void SetRootControl(FestivalSpLevelUIController _1)
	{
		m_rootCtrl = _1;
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
		m_items.ForEach((FestivalSpLevelItemController festivalSpLevelItemController) =>
		{
			festivalSpLevelItemController.SetActiveSafely(_1: false);
		});
		for (int num = 0; num < m_activitycfg.Count && num < m_items.Count; num++)
		{
			bool flag = GameStaticVar.gamePlayer._0024yTD(ActivityId, m_activitycfg.get_Item(num).ID, out var _);
			bool flag2 = false;
			if (m_activitycfg.get_Item(num).DialogSectionId > 0)
			{
				flag2 = GameStaticVar.gamePlayer._0024xTD(m_activitycfg.get_Item(num).ID);
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(m_activitycfg.get_Item(num).BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (GameStaticVar.gamePlayer._0024WTD(configDataUnrealSeaBattleSectionInfo.StartLevel))
					{
						flag2 = true;
					}
				}
			}
			int _2 = 0;
			int _3 = 0;
			GetLeftDay(m_activitycfg.get_Item(num), ref _2, ref _3);
			m_items.get_Item(num).Show(m_activitycfg.get_Item(num), !flag, _2, _3, flag2);
			m_items.get_Item(num).SetActiveSafely(_1: true);
		}
	}

	private void GetLeftDay(ConfigDataUnrealSeaInfo _1, ref int _1, ref int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = iLBOperationalActivityBase._0024FCe();
		if (_1.DaysSinceFuncOpen > 0)
		{
			DateTime dateTime2 = dateTime.AddDays(_1.DaysSinceFuncOpen);
			if (currServerTime.Date < dateTime2.Date)
			{
				_1 = (dateTime2.Date - currServerTime.Date).Days;
				return;
			}
			dateTime2 = GameStaticVar.gamePlayer._0024fDD(dateTime2);
			_1 = (int)Mathf.Ceil((float)(dateTime2 - currServerTime).TotalHours);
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
				m_titleText.SetActiveSafely(_1: false);
				return;
			}
			m_titleText.SetActiveSafely(_1: true);
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat);
			m_titleText.text = activityInfo._0024FCe().ToString(text) + "-" + activityInfo._0024gCe().ToString(text);
		}
		else
		{
			m_titleText.SetActiveSafely(_1: false);
		}
	}

	private void OnSelectItem(FestivalSpLevelItemController _1)
	{
		IsItemOpen(ActivityId, _1.m_Cfg, _1: true);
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
				new UnRealSeaBattleReqNetTask(ActivityId, configDataUnrealSeaLevelInfo).Start();
			}
		}
	}

	private bool IsItemOpen(int _1, ConfigDataUnrealSeaInfo _1, bool _1 = false)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024yTD(_1, _1.ID, out _2))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
			if (iLBOperationalActivityBase != null && _2 == 7310)
			{
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime dateTime = iLBOperationalActivityBase._0024FCe();
				if (_1.DaysSinceFuncOpen > 0)
				{
					DateTime dateTime2 = dateTime.AddDays(_1.DaysSinceFuncOpen);
					if (currServerTime.Date < dateTime2.Date)
					{
						int days = (dateTime2.Date - currServerTime.Date).Days;
						if (days > 0)
						{
							string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityUnLockAfterDays), days);
							if (_1)
							{
								TipWindowUITask.ShowTipWindow(text);
							}
							return false;
						}
					}
				}
			}
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
	}
}
