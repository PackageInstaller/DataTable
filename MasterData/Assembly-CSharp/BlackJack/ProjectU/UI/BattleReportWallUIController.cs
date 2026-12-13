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
		m_itemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_itemObj);
		GameObjectUtility.AddControllerToGameObject<BattleReportWallItemUIController>(m_itemObj);
		m_easyObjectPool.GetPoolInfoByName("ReportItem").prefab = m_itemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<BattleReportWallDateItemUIController>(m_dateItem);
		m_dateItemPool.Setup(m_dateItem, m_dateItemRoot);
		m_dateItem.SetActiveSafely(_1: false);
		m_searchCtrl = GameObjectUtility.AddControllerToGameObject<PeakArenaBattleSearchReportUIController>(m_searchParent.gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, int _1 = 0)
	{
		if (!_1)
		{
			m_searchCtrl.Reset();
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<BattleReportWallShowInfo> _1, DateTime _1, int _1, ulong _1 = 0uL)
	{
		string text = _1 switch
		{
			2 => "DailyReport", 
			1 => "WeeklyFeatured", 
			_ => "SearchReport", 
		};
		if (_1.Count < 1)
		{
			text += "None";
		}
		m_tabStateController.SetToUIStateExtra(text);
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		int num = PeakArenaHelper._0024yjb(currServerTime);
		num = ((num > 0) ? num : PeakArenaHelper._0024zjb(currServerTime));
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
		int num2 = ((configDataPeakArenaSeasonInfo != null && configDataPeakArenaSeasonInfo.PlayOffSeasonNum > 0) ? configDataPeakArenaSeasonInfo.PlayOffSeasonNum : num);
		m_seasonText.text = num2.ToString();
		m_weeklyReportUpdateTimeText.text = _1.ToString(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), "MM", "dd"));
		m_reportList = _1;
		m_scrollRect.totalCount = m_reportList.Count;
		m_scrollRect.RefillCells();
		if (_1 == 3)
		{
			m_searchCtrl.UpdateView(PeakArenaBattleReportPlaybackSource.BattleReportWallSearch, _1);
		}
	}

	public void RefreshScrollView()
	{
		m_scrollRect.RefillCells(m_scrollRect.StartItemIndex, _1: false);
	}

	public void UpdateDailyTabPanel(List<DateTime> _1, DateTime _1)
	{
		m_dateItemPool.Deactive();
		foreach (DateTime item in _1)
		{
			bool _2 = false;
			BattleReportWallDateItemUIController battleReportWallDateItemUIController = m_dateItemPool.Allocate(out _2);
			if (_2)
			{
				battleReportWallDateItemUIController.Init();
				battleReportWallDateItemUIController.EventOnButtonClick += OnDateItemButtonClick;
			}
			battleReportWallDateItemUIController.UpdateItem(item, _1 == item);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("ReportItem" != _1))
		{
			BattleReportWallItemUIController component = _1.GetComponent<BattleReportWallItemUIController>();
			component.Init();
			component.EventOnPlayBackButtonClick += OnPlayBackButtonClick;
			component.EventOnLikeButtonClick += OnLikeButtonClick;
			component.RegisterItemNeedFillEvent(OnReportItemFill);
		}
	}

	private void OnReportItemFill(UIControllerBase _1)
	{
		BattleReportWallItemUIController battleReportWallItemUIController = _1 as BattleReportWallItemUIController;
		if (!(battleReportWallItemUIController == null))
		{
			battleReportWallItemUIController.UpdateItem(m_reportList.get_Item(battleReportWallItemUIController.GetIndex()));
		}
	}

	private void OnPlayBackButtonClick(BattleReportWallShowInfo _1)
	{
		if (EventOnPlayBackButtonClick != null)
		{
			EventOnPlayBackButtonClick(_1);
		}
	}

	private void OnLikeButtonClick(BattleReportWallShowInfo _1)
	{
		if (EventOnLikeButtonClick != null)
		{
			EventOnLikeButtonClick(_1);
		}
	}

	private void OnDateItemButtonClick(DateTime _1)
	{
		if (EventOnDateItemClick != null)
		{
			EventOnDateItemClick(_1);
		}
	}
}
