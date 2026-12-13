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
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassMissionUIController : UIControllerBase
{
	private MissionType m_missionType;

	private GameObjectPool<BattlePassMissionTabUIController> m_tabObjectPool = new GameObjectPool<BattlePassMissionTabUIController>();

	private GameObjectPool<BattlePassTabGreyItemUIController> m_tabGreyObjectPool = new GameObjectPool<BattlePassTabGreyItemUIController>();

	private List<BattlePassMissionTabUIController> m_tabList = new List<BattlePassMissionTabUIController>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissionList;

	private List<ConfigDataMissionInfo> m_completedMissionList;

	private const string MissionItemPoolName = "MissionItemPrefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backBGButton;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/ListScrollView/Viewport/Prefab/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./Detail/ListScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemRoot;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_itemListContent;

	[AutoBind("./Detail/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabRoot;

	[AutoBind("./Detail/RightButtonGrey", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabGreyRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/RightButton/Mission0", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabPrefab;

	[AutoBind("./Detail/RightButtonGrey/MissionGrey0", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabGreyPrefab;

	[AutoBind("./Detail/TitleGroup/DailyActivityTop/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/TitleGroup/LimitedTimeTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitedTimeTip;

	[AutoBind("./Detail/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitedTimeText;

	[AutoBind("./Detail/TitleGroup/LimitedTimeTips/TimeGorup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTimeText;

	[AutoBind("./Detail/GetAllRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_allMissionCompButton;

	[AutoBind("./Detail/GetAllRewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_allMissionCompStateCtrl;

	[AutoBind("./Detail/TitleGroup/LimitedTimeTips/Experience01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_expProgressGO;

	[AutoBind("./Detail/TitleGroup/LimitedTimeTips/Experience01/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expProgressText;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int> EventOnGetRewardButtonClick;

	public event Action<MissionType> EventOnSwitchMissionType;

	public event Action<int> EventOnMissionItemGoToButtonClickCallBack;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_missionItemPrefab);
		GameObjectUtility.AddControllerToGameObject<BattlePassMissionItemUIController>(m_missionItemPrefab);
		m_easyObjectPool.GetPoolInfoByName("MissionItemPrefab").prefab = m_missionItemPrefab;
		m_missionItemPrefab.SetActiveSafely(_1: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_tabList.Clear();
		GameObjectUtility.AddControllerToGameObject<BattlePassMissionTabUIController>(m_tabPrefab);
		m_tabObjectPool.Setup(m_tabPrefab, m_tabRoot);
		m_tabPrefab.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<BattlePassTabGreyItemUIController>(m_tabGreyPrefab);
		m_tabGreyObjectPool.Setup(m_tabGreyPrefab, m_tabGreyRoot);
		m_tabGreyPrefab.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrHideUIProcess(bool _1, bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtl, _1 ? "Show" : "Close", _1));
	}

	public void UpdatePanel(MissionType _1, List<MissionType> _1, List<ILBGamePlayerProcessingMissionBase> _1, List<ConfigDataMissionInfo> _1)
	{
		m_missionType = _1;
		m_titleText.text = ConfigDataUtils._0024KGb(GetMissionTypeStringTableId(_1));
		UpdateTab(_1, _1);
		UpdateMissionList(_1, _1);
	}

	public void InitTabListMissionType(List<MissionType> _1)
	{
		for (int i = 0; i < m_tabList.Count; i++)
		{
			m_tabList.get_Item(i).CurMissionType = _1.get_Item(i);
		}
	}

	public void ResetScrollRectPos()
	{
		Vector2 anchoredPosition = m_itemListContent.anchoredPosition;
		anchoredPosition.y = 0f;
		m_itemListContent.anchoredPosition = anchoredPosition;
	}

	public void UpdateMissionList(List<ILBGamePlayerProcessingMissionBase> _1, List<ConfigDataMissionInfo> _1)
	{
		m_processingMissionList = _1;
		m_completedMissionList = _1;
		m_scrollRect.totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.RefillCells();
		if (m_allMissionCompStateCtrl != null)
		{
			m_allMissionCompStateCtrl.SetToUIStateExtra((BattlePassUtil.GetBattlePassMissionComCount(m_missionType) > 0) ? "Show" : "Close");
		}
	}

	private void UpdateTab(MissionType _1, List<MissionType> _1)
	{
		if (m_tabList.Count != _1.Count)
		{
			m_tabObjectPool.Deactive();
			m_tabGreyObjectPool.Deactive();
			foreach (MissionType item in _1)
			{
				bool _2 = false;
				BattlePassMissionTabUIController battlePassMissionTabUIController = m_tabObjectPool.Allocate(out _2);
				BattlePassTabGreyItemUIController battlePassTabGreyItemUIController = m_tabGreyObjectPool.Allocate(out _2);
				string text = ConfigDataUtils._0024KGb(GetMissionTypeStringTableId(item));
				battlePassTabGreyItemUIController.UpdatePanel(text);
				battlePassMissionTabUIController.Init();
				battlePassMissionTabUIController.EventOnSwitchMissionType += OnMissionTabClick;
				battlePassMissionTabUIController.UpdateTab(item, text);
				battlePassMissionTabUIController.SetSelected(_1 == item);
				m_tabList.Add(battlePassMissionTabUIController);
				RedPointComponent component = battlePassMissionTabUIController.GetComponent<RedPointComponent>();
				component.mDynamicParams = new List<string> { item.ToString() };
				component._0024cpb();
			}
		}
		else
		{
			foreach (BattlePassMissionTabUIController tab in m_tabList)
			{
				tab.SetSelected(_1 == tab.CurMissionType);
			}
		}
		UpdateRemainTime(_1);
		UpdateExpGetProgress(_1);
	}

	private void UpdateRemainTime(MissionType _1)
	{
		if (_1 != MissionType.MissionType_BattlePassWeekly && _1 != MissionType.MissionType_BattlePass)
		{
			m_limitedTimeTip.SetActiveSafely(_1: false);
			return;
		}
		m_limitedTimeTip.SetActiveSafely(_1: true);
		string arg = ((_1 == MissionType.MissionType_BattlePass) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_BattlePassMissionTipStr) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_BattlePassWeeklyMissionTipStr));
		DateTime nextMissionRefreshTime = BattlePassUtil.GetNextMissionRefreshTime(_1);
		string arg2 = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), nextMissionRefreshTime.Month, nextMissionRefreshTime.Day);
		string format = ((_1 == MissionType.MissionType_BattlePass) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_TimeEndTip) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_TimeRefreshTip));
		m_limitedTimeText.text = string.Format(format, arg, arg2);
		m_remainTimeText.text = UIUtility.TimeSpanToString(nextMissionRefreshTime - PlayerContext.GetCurrServerTime());
	}

	private void UpdateExpGetProgress(MissionType _1)
	{
		m_expProgressGO.SetActiveSafely(_1: false);
		if (_1 != MissionType.MissionType_BattlePass)
		{
			m_expProgressGO.SetActiveSafely(_1: true);
			m_expProgressText.text = BattlePassUtil.GetBattlePassWeekExpGetProgressStr();
		}
	}

	private StringTableId GetMissionTypeStringTableId(MissionType _1)
	{
		return _1 switch
		{
			MissionType.MissionType_BattlePassDaily => StringTableId.StringTableId_DailyMissionTabStr, 
			MissionType.MissionType_BattlePassWeekly => StringTableId.StringTableId_WeeklyMissionTabStr, 
			MissionType.MissionType_BattlePass => StringTableId.StringTableId_ActivityMissionTabStr, 
			_ => StringTableId.StringTableId_DailyMissionTabStr, 
		};
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("MissionItemPrefab" != _1))
		{
			BattlePassMissionItemUIController component = _1.GetComponent<BattlePassMissionItemUIController>();
			component.Init();
			component.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
			component.RegisterItemGoToButtonClickEvent(OnMissionItemGoToButtonClickCallBack);
			component.RegisterItemNeedFillEvent(OnMissionItemFill);
		}
	}

	private void OnGetRewardButtonClick(int _1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(_1);
		}
	}

	private void OnMissionItemFill(UIControllerBase _1)
	{
		BattlePassMissionItemUIController battlePassMissionItemUIController = _1 as BattlePassMissionItemUIController;
		battlePassMissionItemUIController.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
		if (!(battlePassMissionItemUIController != null))
		{
			return;
		}
		int itemIndex = battlePassMissionItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_processingMissionList.Count)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_processingMissionList.get_Item(itemIndex);
			battlePassMissionItemUIController.UpdateView(iLBGamePlayerProcessingMissionBase);
			return;
		}
		if (itemIndex < m_processingMissionList.Count + m_completedMissionList.Count)
		{
			battlePassMissionItemUIController.UpdateView(m_completedMissionList.get_Item(itemIndex - m_processingMissionList.Count));
			return;
		}
		throw new IndexOutOfRangeException("BattlePassMissionUIController.OnMissionItemFill index error！");
	}

	private void OnMissionTabClick(MissionType _1)
	{
		if (EventOnSwitchMissionType != null)
		{
			EventOnSwitchMissionType(_1);
		}
	}

	private void OnMissionItemGoToButtonClickCallBack(int _1)
	{
		if (EventOnMissionItemGoToButtonClickCallBack != null)
		{
			EventOnMissionItemGoToButtonClickCallBack(_1);
		}
	}
}
