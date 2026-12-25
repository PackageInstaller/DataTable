using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallUIController : UIControllerBase
{
	private const string RewardItemPoolName = "ReportItem";

	private List<BattleReportWallShowInfo> m_reportList = new List<BattleReportWallShowInfo>();

	private GameObjectPool<BattleReportWallDateItemUIController> m_dateItemPool = new GameObjectPool<BattleReportWallDateItemUIController>();

	private PeakArenaBattleSearchReportUIController m_searchCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_searchParent;

	[AutoBind("./Detail/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabStateController;

	[AutoBind("./Prefab/BattleReportBoardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/RaceGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonText;

	[AutoBind("./Detail/InactivateToggleGroup/WeeklyFeaturedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_weeklyTabButton;

	[AutoBind("./Detail/InactivateToggleGroup/DailyReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dailyTabButton;

	[AutoBind("./Detail/InactivateToggleGroup/SearchReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_searchTabButton;

	[AutoBind("./Detail/DaysScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dateItemRoot;

	[AutoBind("./Detail/DaysScrollView/Viewport/Content/Day1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dateItem;

	[AutoBind("./Detail/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneObject;

	[AutoBind("./Detail/BGs/WeekSelectGroup/DateText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weeklyReportUpdateTimeText;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<BattleReportWallShowInfo> EventOnPlayBackButtonClick;

	public event Action<BattleReportWallShowInfo> EventOnLikeButtonClick;

	public event Action<DateTime> EventOnDateItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_itemObj);
		GameObjectUtility.AddControllerToGameObject<BattleReportWallItemUIController>(m_itemObj);
		m_easyObjectPool.GetPoolInfoByName("ReportItem").prefab = m_itemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<BattleReportWallDateItemUIController>(m_dateItem);
		m_dateItemPool.Setup(m_dateItem, m_dateItemRoot);
		m_dateItem.SetActiveSafely(p2: false);
		m_searchCtrl = GameObjectUtility.AddControllerToGameObject<PeakArenaBattleSearchReportUIController>(m_searchParent.gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1, int p2 = 0)
	{
		if (!p1)
		{
			m_searchCtrl.Reset();
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<BattleReportWallShowInfo> p1, DateTime p2, int p3, ulong p4 = 0uL)
	{
		string text = p3 switch
		{
			2 => "DailyReport", 
			1 => "WeeklyFeatured", 
			_ => "SearchReport", 
		};
		if (p1.Count < 1)
		{
			text += "None";
		}
		m_tabStateController.SetToUIStateExtra(text);
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		int num = PeakArenaHelper._0024Hkb(currServerTime);
		num = ((num > 0) ? num : PeakArenaHelper._0024Ikb(currServerTime));
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
		int num2 = ((configDataPeakArenaSeasonInfo != null && configDataPeakArenaSeasonInfo.PlayOffSeasonNum > 0) ? configDataPeakArenaSeasonInfo.PlayOffSeasonNum : num);
		m_seasonText.text = num2.ToString();
		m_weeklyReportUpdateTimeText.text = p2.ToString(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), "MM", "dd"));
		m_reportList = p1;
		m_scrollRect.totalCount = m_reportList.Count;
		m_scrollRect.RefillCells();
		if (p3 == 3)
		{
			m_searchCtrl.UpdateView(PeakArenaBattleReportPlaybackSource.BattleReportWallSearch, p4);
		}
	}

	public void RefreshScrollView()
	{
		m_scrollRect.RefillCells(m_scrollRect.StartItemIndex, p2: false);
	}

	public void UpdateDailyTabPanel(List<DateTime> p1, DateTime p2)
	{
		m_dateItemPool.Deactive();
		foreach (DateTime item in p1)
		{
			bool p3 = false;
			BattleReportWallDateItemUIController battleReportWallDateItemUIController = m_dateItemPool.Allocate(out p3);
			if (p3)
			{
				battleReportWallDateItemUIController.Init();
				battleReportWallDateItemUIController.EventOnButtonClick += OnDateItemButtonClick;
			}
			battleReportWallDateItemUIController.UpdateItem(item, p2 == item);
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("ReportItem" != p1))
		{
			BattleReportWallItemUIController component = p2.GetComponent<BattleReportWallItemUIController>();
			component.Init();
			component.EventOnPlayBackButtonClick += OnPlayBackButtonClick;
			component.EventOnLikeButtonClick += OnLikeButtonClick;
			component.RegisterItemNeedFillEvent(OnReportItemFill);
		}
	}

	private void OnReportItemFill(UIControllerBase p1)
	{
		BattleReportWallItemUIController battleReportWallItemUIController = p1 as BattleReportWallItemUIController;
		if (!(battleReportWallItemUIController == null))
		{
			battleReportWallItemUIController.UpdateItem(m_reportList.get_Item(battleReportWallItemUIController.GetIndex()));
		}
	}

	private void OnPlayBackButtonClick(BattleReportWallShowInfo p1)
	{
		if (EventOnPlayBackButtonClick != null)
		{
			EventOnPlayBackButtonClick(p1);
		}
	}

	private void OnLikeButtonClick(BattleReportWallShowInfo p1)
	{
		if (EventOnLikeButtonClick != null)
		{
			EventOnLikeButtonClick(p1);
		}
	}

	private void OnDateItemButtonClick(DateTime p1)
	{
		if (EventOnDateItemClick != null)
		{
			EventOnDateItemClick(p1);
		}
	}
}
