using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenAchievementUIController : UIControllerBase
{
	private GameObjectPool<SouShenAchievementTabUIController> m_tabPool = new GameObjectPool<SouShenAchievementTabUIController>();

	private List<SouShenAchievementTabUIController> m_tabList = new List<SouShenAchievementTabUIController>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissionList;

	private List<ConfigDataMissionInfo> m_completedMissionList;

	private List<int> m_tabIdList;

	private int m_achieveTypeId;

	private SouShenAchievementItemUIController m_achievementCtrl;

	private const string AchieveItemPoolName = "AchievementItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BadgeListPanel/Margin/DetailWhole/ListScrollView/Viewport/Prefab/ItemLittle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveItemPrefab;

	[AutoBind("./BadgeListPanel/Margin/DetailWhole/ListScrollView/Viewport/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveItemRoot;

	[AutoBind("./BadgeListPanel/Margin/DetailWhole/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./BadgeListPanel/Margin/DetailWhole/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup/FriendToggle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabItemObj;

	[AutoBind("./BadgeListPanel/Margin/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabRoot;

	[AutoBind("./BadgeListPanel/Margin/DetailWhole/TitleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementItemRoot;

	public event Action<int> EventOnGetRewardButtonClick;

	public event Action<int> EventOnTabItemClick;

	public event Action<int> EventOnGetAchievementButtonClick;

	public event Action<int> EventOnCardDetailButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = UnityEngine.Object.Instantiate(m_achieveItemPrefab);
		gameObject.transform.SetParent(m_achieveItemRoot.transform, worldPositionStays: false);
		gameObject.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<SouShenAchievementMissionItemUIController>(gameObject);
		m_easyObjectPool.GetPoolInfoByName("AchievementItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_achieveItemRoot.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<SouShenAchievementTabUIController>(m_tabItemObj);
		m_tabPool.Setup(m_tabItemObj, m_tabRoot);
		m_tabItemObj.SetActiveSafely(_1: false);
		m_achievementCtrl = GameObjectUtility.AddControllerToGameObject<SouShenAchievementItemUIController>(m_achievementItemRoot);
		m_achievementCtrl.EventOnGetButtonClick += OnGetAchievementButtonClick;
		m_achievementCtrl.EventOnCardDetailButtonClick += OnCardDetailButtonClick;
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("AchievementItem" != _1))
		{
			SouShenAchievementMissionItemUIController component = _1.GetComponent<SouShenAchievementMissionItemUIController>();
			component.Init(_1: false);
			component.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
			component.RegisterItemNeedFillEvent(OnAchieveItemFill);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void InitPanel(List<int> _1)
	{
		m_tabIdList = _1;
		m_tabPool.Deactive();
		m_tabList.Clear();
		foreach (int tabId in m_tabIdList)
		{
			SouShenAchievementTabUIController souShenAchievementTabUIController = m_tabPool.Allocate(out var _2);
			if (_2)
			{
				souShenAchievementTabUIController.Init(OnTabItemClick);
			}
			souShenAchievementTabUIController.UpdateItem(tabId);
			m_tabList.Add(souShenAchievementTabUIController);
		}
	}

	public void UpdateInfo(List<ILBGamePlayerProcessingMissionBase> _1, List<ConfigDataMissionInfo> _1, int _1 = 0)
	{
		m_processingMissionList = _1;
		m_completedMissionList = _1;
		UpdateMissionList(_1);
	}

	public void UpdateTab(Dictionary<int, int> _1, Dictionary<int, int> _1, int _1)
	{
		m_achieveTypeId = _1;
		foreach (SouShenAchievementTabUIController tab in m_tabList)
		{
			tab.RefreshSelectState(_1, _1.ContainsKey(tab.TabId) ? _1.get_Item(tab.TabId) : 0, _1.ContainsKey(tab.TabId) ? _1.get_Item(tab.TabId) : 0);
		}
		UpdateAchievementCard();
	}

	public void UpdateAchievementCard()
	{
		m_achievementCtrl.UpdateItem(m_achieveTypeId);
	}

	public void UpdateMissionList(int _1)
	{
		int num = 0;
		if (_1 != 0)
		{
			num = m_processingMissionList.FindIndex((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024GBe() == _1);
			if (num < 0)
			{
				num = m_completedMissionList.FindIndex((ConfigDataMissionInfo configDataMissionInfo) => configDataMissionInfo.ID == _1);
				if (num >= 0)
				{
					num += m_processingMissionList.Count;
				}
			}
		}
		m_scrollRect.totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.RefillCells(Mathf.Max(0, Mathf.Min(num, m_scrollRect.totalCount - 1)));
	}

	private void OnAchieveItemFill(UIControllerBase _1)
	{
		SouShenAchievementMissionItemUIController souShenAchievementMissionItemUIController = _1 as SouShenAchievementMissionItemUIController;
		if (souShenAchievementMissionItemUIController != null)
		{
			int index = souShenAchievementMissionItemUIController.GetIndex();
			int count = m_processingMissionList.Count;
			if (index >= count)
			{
				souShenAchievementMissionItemUIController.UpdateItem(m_completedMissionList.get_Item(index - count));
			}
			else
			{
				souShenAchievementMissionItemUIController.UpdateItem(m_processingMissionList.get_Item(index));
			}
		}
	}

	private void OnGetRewardButtonClick(int _1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(_1);
		}
	}

	private void OnTabItemClick(int _1)
	{
		if (EventOnTabItemClick != null)
		{
			EventOnTabItemClick(_1);
		}
	}

	private void OnGetAchievementButtonClick(int _1)
	{
		if (EventOnGetAchievementButtonClick != null)
		{
			EventOnGetAchievementButtonClick(_1);
		}
	}

	private void OnCardDetailButtonClick(int _1)
	{
		if (EventOnCardDetailButtonClick != null)
		{
			EventOnCardDetailButtonClick(_1);
		}
	}
}
