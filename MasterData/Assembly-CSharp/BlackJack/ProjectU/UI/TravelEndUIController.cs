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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void PlayShowPanelImmediately()
	{
		m_btnSkipAnim.SetActiveSafely(_1: false);
		m_panelStateCtrl.SetToUIStateExtra("Show", true);
	}

	public void SetCityName(string _1)
	{
		m_txtCityName.text = _1;
	}

	public void SetCityLevelText(int _1)
	{
		m_txtLevel.SetTextSafely(_1);
	}

	public void SetCityExpText(string _1)
	{
		m_txtExp.SetTextSafely(_1);
	}

	public void SetCityExpText(int _1, int _1)
	{
		SetCityExpText(_1 + "/" + _1);
	}

	public void SetCityExpSlider(float _1)
	{
		float num = m_sliderMaxWidth * Mathf.Clamp01(_1);
		m_imgSlider.SetWidth(num);
	}

	public void HideAllAchievementCards()
	{
		if (m_achievementCards.IsNullOrEmpty())
		{
			return;
		}
		foreach (TravelLogAchievementItem achievementCard in m_achievementCards)
		{
			achievementCard.SetActive(_1: false);
		}
	}

	public TravelEndHeroCard CreateHeroCard()
	{
		TravelEndHeroCard travelEndHeroCard = GameObjectUtility.AddControllerToGameObject<TravelEndHeroCard>(GameObjectInstanteUtil.Instantiate(m_prefabHeroCard, m_heroLayout));
		travelEndHeroCard.Initlize("TravelEndHeroCard", _1: true);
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
			heroCard.SetActive(_1: false);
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
			rewardTagCtrl.SetActiveSafely(_1: false);
		}
	}

	public void AdjustRewardTagPos(RewardItemWithTagUIController _1, RewardItemWithTagUIController.ERewardState _1)
	{
		switch (_1)
		{
		case RewardItemWithTagUIController.ERewardState.Travel:
		{
			Transform transform2 = _1.m_rewardStateCtrl.transform.Find("TravelledImage");
			if ((bool)transform2)
			{
				(transform2.transform as RectTransform).anchoredPosition = new Vector2(169f, 140f);
			}
			break;
		}
		case RewardItemWithTagUIController.ERewardState.Unexpected:
		{
			Transform transform = _1.m_rewardStateCtrl.transform.Find("WindFallImage");
			if ((bool)transform)
			{
				(transform.transform as RectTransform).anchoredPosition = new Vector2(169f, 140f);
			}
			break;
		}
		}
	}

	public void AdjustRewardLayout(int _1)
	{
		int num = 5;
		float width = (m_rewardScrollRect.transform as RectTransform).rect.width;
		ContentSizeFitter component = m_rewardLayout.gameObject.GetComponent<ContentSizeFitter>();
		GridLayoutGroup component2 = m_rewardLayout.gameObject.GetComponent<GridLayoutGroup>();
		if (component2 != null)
		{
			num = (int)(width / (component2.cellSize.x + component2.spacing.x));
		}
		TravelEndUITask.Log($"AdjustRewardLayout onePageDesignCount {num}, showCount {_1}");
		if (_1 <= num)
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
