using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelHistoryUITask(string _1) : UITask(typeof(TravelHistoryUITask).Name)
{
	private int m_curPage;

	private List<HomeTravelHistoryInfo> m_historyList = new List<HomeTravelHistoryInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelHistoryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeTravelScrollReviewUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelHistoryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelHistoryUIController"),
			m_ctrlName = "TravelHistoryUIController"
		}
	};

	private TravelHistoryUIController m_uiCtrl;

	private TravelHomeBuilding m_travelBuilding;

	private int m_curPageIndex => m_curPage - 1;

	private int m_totalPages
	{
		get
		{
			if (m_historyList != null)
			{
				return m_historyList.Count;
			}
			return 0;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask()
	{
		string name = typeof(TravelHistoryUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is TravelHistoryUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[TravelHistoryUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[TravelHistoryUITask] {_1}");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (object item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelEventTextIconEx())
		{
			CollectSprite(m_assets, (item as ConfigDataHomeTravelEventTextIcon).IconRes);
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as TravelHistoryUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnLeft", OnLeftButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnRight", OnRightButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshViews();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		Quit();
	}

	private void OnLeftButtonClick(UIControllerBase _1)
	{
		if (m_curPage > 1)
		{
			m_curPage--;
			RefreshViews();
		}
	}

	private void OnRightButtonClick(UIControllerBase _1)
	{
		if (m_curPage < m_totalPages)
		{
			m_curPage++;
			RefreshViews();
		}
	}

	private void InitData(UIIntent _1)
	{
		m_travelBuilding = m_playerContext.GamePlayer._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		m_historyList.Clear();
		m_historyList.AddRange(m_travelBuilding.GetTravelHistoryInfos());
		m_historyList.Sort((HomeTravelHistoryInfo homeTravelHistoryInfo, HomeTravelHistoryInfo homeTravelHistoryInfo2) => -homeTravelHistoryInfo.EndTime.CompareTo(homeTravelHistoryInfo2.EndTime));
		m_curPage = ((!m_historyList.IsNullOrEmpty()) ? 1 : 0);
	}

	public void Quit()
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshViews()
	{
		RefreshPage();
		if (m_historyList.IsIndexValid(m_curPageIndex))
		{
			HomeTravelHistoryInfo homeTravelHistoryInfo = m_historyList.get_Item(m_curPageIndex);
			RefreshTop(homeTravelHistoryInfo);
			RefreshLogCards(homeTravelHistoryInfo);
			RefreshAchievementCards(homeTravelHistoryInfo);
			RefreshRewardItems(homeTravelHistoryInfo);
		}
	}

	public void RefreshPage()
	{
		m_uiCtrl.RefreshPageNum(m_curPage, m_totalPages);
	}

	public void RefreshLogCards(HomeTravelHistoryInfo _1)
	{
		int num = _1.CharacterIds.get_Item(0);
		List<HomeTravelEventTextHistoryInfo> eventTextInfos = _1.EventTextInfos;
		int count = eventTextInfos.Count;
		for (int i = 0; i < count; i++)
		{
			HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo = eventTextInfos.get_Item(i);
			ConfigDataHomeTravelEventTextInfo configDataHomeTravelEventTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextInfo(homeTravelEventTextHistoryInfo.TextId);
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(homeTravelEventTextHistoryInfo.AchievementId);
			TravelLogCard travelLogCard = (m_uiCtrl.m_cards.IsIndexValid(i) ? m_uiCtrl.m_cards.get_Item(i) : m_uiCtrl.CreateLogCard());
			travelLogCard.SetActive(_1: true);
			travelLogCard.SetLogText(configDataHomeTravelEventTextInfo, num);
			travelLogCard.SetLogIcon(configDataHomeTravelEventTextInfo);
			travelLogCard.SetAchievementView(configDataHomeTravelAchievementInfo);
			travelLogCard.ShowItemIcons(homeTravelEventTextHistoryInfo.Reward);
		}
		for (int j = count; j < m_uiCtrl.m_cards.Count; j++)
		{
			m_uiCtrl.m_cards.get_Item(j).SetActive(_1: false);
		}
		m_uiCtrl.m_scrollRect.velocity = Vector2.zero;
		m_uiCtrl.m_scrollRect.ScrollToTop();
	}

	public void RefreshTop(HomeTravelHistoryInfo _1)
	{
		double totalSeconds = (_1.EndTime - _1.StartTime).TotalSeconds;
		m_uiCtrl.SetTimestampText(_1.EndTime);
		m_uiCtrl.SetTravelTimeText(totalSeconds);
		m_uiCtrl.ShowHeroItems(_1.CharacterIds);
	}

	public void RefreshAchievementCards(HomeTravelHistoryInfo _1)
	{
		m_uiCtrl.HideAllAchievementCards();
		List<HomeTravelEventTextHistoryInfo> eventTextInfos = _1.EventTextInfos;
		for (int i = 0; i < eventTextInfos.Count; i++)
		{
			HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo = eventTextInfos.get_Item(i);
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(homeTravelEventTextHistoryInfo.AchievementId);
			if (configDataHomeTravelAchievementInfo != null)
			{
				bool isNewAchievement = homeTravelEventTextHistoryInfo.IsNewAchievement;
				TravelLogAchievementItem travelLogAchievementItem = ((!m_uiCtrl.m_achievementCards.IsIndexValid(i)) ? TravelLogAchievementItem.Create(m_uiCtrl.m_prefabAchievement, m_uiCtrl.m_achievementLayout, m_uiCtrl.m_achievementCards) : m_uiCtrl.m_achievementCards.get_Item(i));
				travelLogAchievementItem.SetActive(_1: true);
				travelLogAchievementItem.Inflate(configDataHomeTravelAchievementInfo.GetLocTitle(), isNewAchievement);
			}
		}
		m_uiCtrl.m_scrollRectLeftArea.velocity = Vector2.zero;
		m_uiCtrl.m_scrollRectLeftArea.ScrollToTop();
	}

	public void RefreshRewardItems(HomeTravelHistoryInfo _1)
	{
		List<ItemInfo> list = BagItemHelper._0024pLB(_1.CityReward);
		list.RemoveAll((ItemInfo itemInfo3) => itemInfo3.Count <= 0);
		List<ItemInfo> eventRewards = new List<ItemInfo>();
		_1.EventTextInfos.ForEach((HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo) =>
		{
			eventRewards.AddRange(homeTravelEventTextHistoryInfo.Reward);
		});
		eventRewards.AddRange(_1.CitySpecialReward);
		eventRewards = BagItemHelper._0024pLB(eventRewards);
		eventRewards.RemoveAll((ItemInfo itemInfo3) => itemInfo3.Count <= 0);
		int count = list.Count;
		int count2 = eventRewards.Count;
		Log($"| {count} | {count2} & {_1.CitySpecialReward.Count} |");
		m_uiCtrl.SetupRewardsDummyPoints(count, 1);
		for (int num = 0; num < count; num++)
		{
			RewardItemWithTagUIController rewardItemWithTagUIController;
			if (m_uiCtrl.m_rewardTagCtrlList1.IsIndexValid(num))
			{
				rewardItemWithTagUIController = m_uiCtrl.m_rewardTagCtrlList1.get_Item(num);
			}
			else
			{
				rewardItemWithTagUIController = UIUtility.AttachRewardItemWithTagCtrl(m_uiCtrl.m_rewardLayout1.GetChild(num + 1), true, true);
				m_uiCtrl.m_rewardTagCtrlList1.Add(rewardItemWithTagUIController);
			}
			ItemInfo itemInfo = list.get_Item(num);
			rewardItemWithTagUIController.SetActiveSafely(_1: true);
			rewardItemWithTagUIController.Init();
			rewardItemWithTagUIController.ItemCtrl.SetItemInfo(itemInfo);
			rewardItemWithTagUIController.SetRewardState(RewardItemWithTagUIController.ERewardState.Travel);
			m_uiCtrl.AdjustRewardTagPos(rewardItemWithTagUIController, RewardItemWithTagUIController.ERewardState.Travel);
		}
		for (int num2 = count; num2 < m_uiCtrl.m_rewardTagCtrlList1.Count; num2++)
		{
			m_uiCtrl.m_rewardTagCtrlList1.get_Item(num2).SetActiveSafely(_1: false);
		}
		m_uiCtrl.m_rewardScrollRect1.velocity = Vector2.zero;
		m_uiCtrl.m_rewardScrollRect1.ScrollToTop();
		m_uiCtrl.SetupRewardsDummyPoints(count2, 2);
		for (int num3 = 0; num3 < count2; num3++)
		{
			RewardItemWithTagUIController rewardItemWithTagUIController2;
			if (m_uiCtrl.m_rewardTagCtrlList2.IsIndexValid(num3))
			{
				rewardItemWithTagUIController2 = m_uiCtrl.m_rewardTagCtrlList2.get_Item(num3);
			}
			else
			{
				rewardItemWithTagUIController2 = UIUtility.AttachRewardItemWithTagCtrl(m_uiCtrl.m_rewardLayout2.GetChild(num3 + 1), true, true);
				m_uiCtrl.m_rewardTagCtrlList2.Add(rewardItemWithTagUIController2);
			}
			ItemInfo itemInfo2 = eventRewards.get_Item(num3);
			rewardItemWithTagUIController2.SetActiveSafely(_1: true);
			rewardItemWithTagUIController2.Init();
			rewardItemWithTagUIController2.ItemCtrl.SetItemInfo(itemInfo2);
			rewardItemWithTagUIController2.SetRewardState(RewardItemWithTagUIController.ERewardState.Unexpected);
			m_uiCtrl.AdjustRewardTagPos(rewardItemWithTagUIController2, RewardItemWithTagUIController.ERewardState.Unexpected);
		}
		for (int num4 = count2; num4 < m_uiCtrl.m_rewardTagCtrlList2.Count; num4++)
		{
			m_uiCtrl.m_rewardTagCtrlList2.get_Item(num4).SetActiveSafely(_1: false);
		}
		m_uiCtrl.m_rewardScrollRect2.velocity = Vector2.zero;
		m_uiCtrl.m_rewardScrollRect2.ScrollToTop();
	}
}
