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
		gameObject.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<SouShenAchievementMissionItemUIController>(gameObject);
		m_easyObjectPool.GetPoolInfoByName("AchievementItem").prefab = gameObject;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_achieveItemRoot.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<SouShenAchievementTabUIController>(m_tabItemObj);
		m_tabPool.Setup(m_tabItemObj, m_tabRoot);
		m_tabItemObj.SetActiveSafely(p2: false);
		m_achievementCtrl = GameObjectUtility.AddControllerToGameObject<SouShenAchievementItemUIController>(m_achievementItemRoot);
		m_achievementCtrl.EventOnGetButtonClick += OnGetAchievementButtonClick;
		m_achievementCtrl.EventOnCardDetailButtonClick += OnCardDetailButtonClick;
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("AchievementItem" != p1))
		{
			SouShenAchievementMissionItemUIController component = p2.GetComponent<SouShenAchievementMissionItemUIController>();
			component.Init(p1: false);
			component.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
			component.RegisterItemNeedFillEvent(OnAchieveItemFill);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void InitPanel(List<int> p1)
	{
		m_tabIdList = p1;
		m_tabPool.Deactive();
		m_tabList.Clear();
		foreach (int tabId in m_tabIdList)
		{
			SouShenAchievementTabUIController souShenAchievementTabUIController = m_tabPool.Allocate(out var p2);
			if (p2)
			{
				souShenAchievementTabUIController.Init(OnTabItemClick);
			}
			souShenAchievementTabUIController.UpdateItem(tabId);
			m_tabList.Add(souShenAchievementTabUIController);
		}
	}

	public void UpdateInfo(List<ILBGamePlayerProcessingMissionBase> p1, List<ConfigDataMissionInfo> p2, int p3 = 0)
	{
		m_processingMissionList = p1;
		m_completedMissionList = p2;
		UpdateMissionList(p3);
	}

	public void UpdateTab(Dictionary<int, int> p1, Dictionary<int, int> p2, int p3)
	{
		m_achieveTypeId = p3;
		foreach (SouShenAchievementTabUIController tab in m_tabList)
		{
			tab.RefreshSelectState(p3, p1.ContainsKey(tab.TabId) ? p1.get_Item(tab.TabId) : 0, p2.ContainsKey(tab.TabId) ? p2.get_Item(tab.TabId) : 0);
		}
		UpdateAchievementCard();
	}

	public void UpdateAchievementCard()
	{
		m_achievementCtrl.UpdateItem(m_achieveTypeId);
	}

	public void UpdateMissionList(int p1)
	{
		int num = 0;
		if (p1 != 0)
		{
			num = m_processingMissionList.FindIndex((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024Hje() == p1);
			if (num < 0)
			{
				num = m_completedMissionList.FindIndex((ConfigDataMissionInfo configDataMissionInfo) => configDataMissionInfo.ID == p1);
				if (num >= 0)
				{
					num += m_processingMissionList.Count;
				}
			}
		}
		m_scrollRect.totalCount = m_processingMissionList.Count + m_completedMissionList.Count;
		m_scrollRect.RefillCells(Mathf.Max(0, Mathf.Min(num, m_scrollRect.totalCount - 1)));
	}

	private void OnAchieveItemFill(UIControllerBase p1)
	{
		SouShenAchievementMissionItemUIController souShenAchievementMissionItemUIController = p1 as SouShenAchievementMissionItemUIController;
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

	private void OnGetRewardButtonClick(int p1)
	{
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick(p1);
		}
	}

	private void OnTabItemClick(int p1)
	{
		if (EventOnTabItemClick != null)
		{
			EventOnTabItemClick(p1);
		}
	}

	private void OnGetAchievementButtonClick(int p1)
	{
		if (EventOnGetAchievementButtonClick != null)
		{
			EventOnGetAchievementButtonClick(p1);
		}
	}

	private void OnCardDetailButtonClick(int p1)
	{
		if (EventOnCardDetailButtonClick != null)
		{
			EventOnCardDetailButtonClick(p1);
		}
	}
}
