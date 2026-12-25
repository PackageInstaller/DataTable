using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelEndUIController : UIControllerBase
{
	private float m_sliderMaxWidth;

	public List<TravelEndHeroCard> m_heroCards;

	public List<TravelLogAchievementItem> m_achievementCards;

	public List<RewardItemWithTagUIController> m_rewardTagCtrlList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBg;

	[AutoBind("./Detail/LevelGroup/TextName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCityName;

	[AutoBind("./Detail/LevelGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./Detail/LevelGroup/TextNum2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExp;

	[AutoBind("./Detail/LevelGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_imgSliderBg;

	[AutoBind("./Detail/LevelGroup/ImageSlider", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_imgSlider;

	[AutoBind("./Detail/HeroExpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_heroLayout;

	[AutoBind("./Detail/HeroExpGroup/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabHeroCard;

	[AutoBind("./Detail/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_rewardScrollRect;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardLayout;

	[AutoBind("./Detail/AchievementsScroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_achievementScrollRect;

	[AutoBind("./Detail/AchievementsScroll/ViewPort/Achievements", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_achievementLayout;

	[AutoBind("./Detail/AchievementsScroll/ViewPort/Achievements/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefabAchievement;

	[AutoBind("./Detail/ButtonGroup/CoveredButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLog;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnConfirm;

	[AutoBind("./Detail/ButtonGroup/AgainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnAgain;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_btnSkipAnim;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public void InitViews()
	{
		m_sliderMaxWidth = m_imgSlider.sizeDelta.x;
		if (m_sliderMaxWidth <= 0f)
		{
			Debug.LogError("TravelEndUIController: ./Detail/LevelGroup/ImageSlider width <= 0f!");
		}
		SetCityName(string.Empty);
		SetCityLevelText(0);
		SetCityExpSlider(0f);
		SetCityExpText("--/--");
		m_heroCards = new List<TravelEndHeroCard> { GameObjectUtility.AddControllerToGameObject<TravelEndHeroCard>(m_prefabHeroCard) };
		HideAllHeroCards();
		m_achievementCards = new List<TravelLogAchievementItem> { GameObjectUtility.AddControllerToGameObject<TravelLogAchievementItem>(m_prefabAchievement) };
		HideAllAchievementCards();
		m_rewardTagCtrlList = new List<RewardItemWithTagUIController>();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void PlayShowPanelImmediately()
	{
		m_btnSkipAnim.SetActiveSafely(p2: false);
		m_panelStateCtrl.SetToUIStateExtra("Show", p2: true);
	}

	public void SetCityName(string p1)
	{
		m_txtCityName.text = p1;
	}

	public void SetCityLevelText(int p1)
	{
		m_txtLevel.SetTextSafely(p1);
	}

	public void SetCityExpText(string p1)
	{
		m_txtExp.SetTextSafely(p1);
	}

	public void SetCityExpText(int p1, int p2)
	{
		SetCityExpText(p1 + "/" + p2);
	}

	public void SetCityExpSlider(float p1)
	{
		float p2 = m_sliderMaxWidth * Mathf.Clamp01(p1);
		m_imgSlider.SetWidth(p2);
	}

	public void HideAllAchievementCards()
	{
		if (m_achievementCards.IsNullOrEmpty())
		{
			return;
		}
		foreach (TravelLogAchievementItem achievementCard in m_achievementCards)
		{
			achievementCard.SetActive(p1: false);
		}
	}

	public TravelEndHeroCard CreateHeroCard()
	{
		TravelEndHeroCard travelEndHeroCard = GameObjectUtility.AddControllerToGameObject<TravelEndHeroCard>(GameObjectInstanteUtil.Instantiate(m_prefabHeroCard, m_heroLayout));
		travelEndHeroCard.Initlize("TravelEndHeroCard", p2: true);
		m_heroCards.Add(travelEndHeroCard);
		return travelEndHeroCard;
	}

	public void HideAllHeroCards()
	{
		if (m_heroCards.IsNullOrEmpty())
		{
			return;
		}
		foreach (TravelEndHeroCard heroCard in m_heroCards)
		{
			heroCard.SetActive(p1: false);
		}
	}

	public void HideAllRewardTagItems()
	{
		if (m_rewardTagCtrlList.IsNullOrEmpty())
		{
			return;
		}
		foreach (RewardItemWithTagUIController rewardTagCtrl in m_rewardTagCtrlList)
		{
			rewardTagCtrl.SetActiveSafely(p2: false);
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
				(transform2.transform as RectTransform).anchoredPosition = new Vector2(169f, 140f);
			}
			break;
		}
		case RewardItemWithTagUIController.ERewardState.Unexpected:
		{
			Transform transform = p1.m_rewardStateCtrl.transform.Find("WindFallImage");
			if ((bool)transform)
			{
				(transform.transform as RectTransform).anchoredPosition = new Vector2(169f, 140f);
			}
			break;
		}
		}
	}

	public void AdjustRewardLayout(int p1)
	{
		int num = 5;
		float width = (m_rewardScrollRect.transform as RectTransform).rect.width;
		ContentSizeFitter component = m_rewardLayout.gameObject.GetComponent<ContentSizeFitter>();
		GridLayoutGroup component2 = m_rewardLayout.gameObject.GetComponent<GridLayoutGroup>();
		if (component2 != null)
		{
			num = (int)(width / (component2.cellSize.x + component2.spacing.x));
		}
		TravelEndUITask.Log($"AdjustRewardLayout onePageDesignCount {num}, showCount {p1}");
		if (p1 <= num)
		{
			if (component2 != null)
			{
				component2.padding.right = component2.padding.left;
			}
			if (component != null)
			{
				component.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			}
			m_rewardLayout.offsetMax = new Vector2(0f, m_rewardLayout.offsetMax.y);
			m_rewardLayout.offsetMin = new Vector2(0f, m_rewardLayout.offsetMin.y);
		}
		else
		{
			if (component2 != null)
			{
				component2.padding.right = 100;
			}
			if (component != null)
			{
				component.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			}
		}
	}
}
