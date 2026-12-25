using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelHistoryUIController : UIControllerBase
{
	public List<TravelLogCard> m_cards = new List<TravelLogCard>();

	public List<TravelHeroItem> m_heroItems;

	public List<TravelLogAchievementItem> m_achievementCards;

	public List<RewardItemWithTagUIController> m_rewardTagCtrlList1 = new List<RewardItemWithTagUIController>();

	public List<RewardItemWithTagUIController> m_rewardTagCtrlList2 = new List<RewardItemWithTagUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/Right/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/Right/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layout;

	[AutoBind("./Detail/Right/ScrollRect/ViewPort/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabCard;

	[AutoBind("./Detail/Right/HeroGroup/HeroItmDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroSlotDummy1;

	[AutoBind("./Detail/Right/HeroGroup/HeroItmDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroSlotDummy2;

	[AutoBind("./Detail/Right/HeroGroup/HeroItmDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroSlotDummy3;

	[AutoBind("./Detail/Right/HeroGroup/HeroItmDummy1/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem1;

	[AutoBind("./Detail/Right/HeroGroup/HeroItmDummy2/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem2;

	[AutoBind("./Detail/Right/HeroGroup/HeroItmDummy3/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem3;

	[AutoBind("./Detail/Right/TimeBar", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timestampBar;

	[AutoBind("./Detail/Right/TimeBar/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimestamp;

	[AutoBind("./Detail/Right/FoodGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_foodGroup;

	[AutoBind("./Detail/Right/TimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTravelTime;

	[AutoBind("./Detail/ScrollViewLeft", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRectLeftArea;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_scrollRectLeftAreaLayout;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/AchievementsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_achievementGroup;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/AchievementsGroup/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_achievementLayout;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/AchievementsGroup/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabAchievement;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/ReceiveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardGroup1;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/ReceiveGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_rewardScrollRect1;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/ReceiveGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardLayout1;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/ReceiveGroup/ScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardDummyPrefab1;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/AccidentReceiveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardGroup2;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/AccidentReceiveGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_rewardScrollRect2;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/AccidentReceiveGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardLayout2;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/LeftGroup/AccidentReceiveGroup/ScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardDummyPrefab2;

	[AutoBind("./Detail/ArrowGroup/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLeft;

	[AutoBind("./Detail/ArrowGroup/ArrowImage1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRight;

	[AutoBind("./Detail/DownPageGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPageNum;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public void InitViews()
	{
		RefreshPageNum(0, 0);
		SetTimestampText(string.Empty);
		SetTravelTimeText(0.0);
		TravelLogCard item = GameObjectUtility.AddControllerToGameObject<TravelLogCard>(m_prefabCard);
		m_cards.Clear();
		m_cards.Add(item);
		HideAllCards();
		TravelHeroItem item2 = GameObjectUtility.AddControllerToGameObject<TravelHeroItem>(m_heroItem1);
		TravelHeroItem item3 = GameObjectUtility.AddControllerToGameObject<TravelHeroItem>(m_heroItem2);
		TravelHeroItem item4 = GameObjectUtility.AddControllerToGameObject<TravelHeroItem>(m_heroItem3);
		m_heroItems = new List<TravelHeroItem> { item2, item3, item4 };
		HideAllHeroItems();
		TravelLogAchievementItem item5 = GameObjectUtility.AddControllerToGameObject<TravelLogAchievementItem>(m_prefabAchievement);
		m_achievementCards = new List<TravelLogAchievementItem> { item5 };
		HideAllAchievementCards();
		m_rewardTagCtrlList1.Clear();
		m_rewardTagCtrlList2.Clear();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshPageNum(int p1, int p2)
	{
		if (p2 > 0)
		{
			m_txtPageNum.text = p1 + "/" + p2;
			m_btnLeft.interactable = p1 > 1;
			m_btnRight.interactable = p1 < p2;
		}
		else
		{
			m_txtPageNum.text = "0/0";
			m_btnLeft.interactable = false;
			m_btnRight.interactable = false;
		}
	}

	public void SetTimestampText(DateTime p1)
	{
		string timestampText = $"{p1.Year:D4}.{p1.Month:D2}.{p1.Day:D2} {p1.Hour:D2}:{p1.Minute:D2}";
		SetTimestampText(timestampText);
	}

	public void SetTimestampText(string p1)
	{
		m_txtTimestamp.text = p1;
	}

	public void SetTravelTimeText(double p1)
	{
		m_txtTravelTime.SetTextSafely(TravelUIUtility.GetFormatTravelTime(p1));
	}

	public TravelLogCard CreateLogCard()
	{
		TravelLogCard travelLogCard = GameObjectUtility.AddControllerToGameObject<TravelLogCard>(GameObjectInstanteUtil.Instantiate(m_prefabCard, m_layout.transform));
		travelLogCard.Initlize("TravelLogCard", p2: true);
		m_cards.Add(travelLogCard);
		return travelLogCard;
	}

	public void HideAllCards()
	{
		foreach (TravelLogCard card in m_cards)
		{
			card.SetActive(p1: false);
		}
	}

	public void ShowHeroItems(List<int> p1)
	{
		HideAllHeroItems();
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num && i < m_heroItems.Count; i++)
		{
			TravelHeroItem travelHeroItem = m_heroItems.get_Item(i);
			int p2 = p1.get_Item(i);
			travelHeroItem.SetActive(p1: true);
			UIUtility.SetSmallHeadIcon(travelHeroItem.m_imgIcon, travelHeroItem.m_imgQualityBg, p2);
		}
	}

	public void HideAllHeroItems()
	{
		foreach (TravelHeroItem heroItem in m_heroItems)
		{
			heroItem.SetActive(p1: false);
		}
	}

	public void HideAllAchievementCards()
	{
		foreach (TravelLogAchievementItem achievementCard in m_achievementCards)
		{
			achievementCard.SetActive(p1: false);
		}
	}

	public void SetupRewardsDummyPoints(int p1, int p2)
	{
		Transform transform = null;
		GameObject gameObject = null;
		switch (p2)
		{
		case 1:
			transform = m_rewardLayout1;
			gameObject = m_rewardDummyPrefab1;
			break;
		case 2:
			transform = m_rewardLayout2;
			gameObject = m_rewardDummyPrefab2;
			break;
		default:
			return;
		}
		if (transform.GetChild(0).gameObject != gameObject)
		{
			Debug.LogError("Not find dummy!");
		}
		int num = transform.childCount - 1;
		if (num < p1)
		{
			for (int i = 0; i < p1 - num; i++)
			{
				UnityEngine.Object.Instantiate(gameObject, transform).SetActiveSafely(p2: true);
			}
		}
	}

	public void AdjustRewardTagPos(RewardItemWithTagUIController p1, RewardItemWithTagUIController.ERewardState p2)
	{
		switch (p2)
		{
		case RewardItemWithTagUIController.ERewardState.Travel:
		{
			Transform transform2 = p1.m_rewardStateCtrl.transform.Find("TravelledImage");
			if ((bool)transform2)
			{
				(transform2.transform as RectTransform).anchoredPosition = new Vector2(130f, 110f);
			}
			break;
		}
		case RewardItemWithTagUIController.ERewardState.Unexpected:
		{
			Transform transform = p1.m_rewardStateCtrl.transform.Find("WindFallImage");
			if ((bool)transform)
			{
				(transform.transform as RectTransform).anchoredPosition = new Vector2(130f, 110f);
			}
			break;
		}
		}
	}
}
