using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelLogUIController : UIControllerBase
{
	private IEnumerator m_doAnimSlider;

	public List<TravelLogCard> m_cards = new List<TravelLogCard>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/HeropGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHeroHead;

	[AutoBind("./Detail/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_slider;

	[AutoBind("./Detail/Slider/TextEnd", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_txtTimerEnd;

	[AutoBind("./Detail/Slider/HandleSlideArea/Handle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sliderRunner;

	[AutoBind("./Detail/ExpectToWait", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtTimerRoot;

	[AutoBind("./Detail/ExpectToWait/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimer;

	[AutoBind("./Detail/ExpectToWait/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconTimer;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layout;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabCard;

	[AutoBind("./Detail/ButtonGroup/CancleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnWithdraw;

	[AutoBind("./Detail/ButtonGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_resRoot;

	[AutoBind("./Detail/ButtonGroup/Item/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgResIcon;

	[AutoBind("./Detail/ButtonGroup/Item/TextCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtResAmount;

	[AutoBind("./Detail/ButtonGroup/Item/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRes;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_txtTimer.text = string.Empty;
		m_slider.value = 0f;
		m_imgHeroHead.sprite = null;
		m_imgResIcon.sprite = null;
		m_txtResAmount.text = string.Empty;
		SetTimerActive(_1: false);
		TravelLogCard item = GameObjectUtility.AddControllerToGameObject<TravelLogCard>(m_prefabCard);
		m_cards.Clear();
		m_cards.Add(item);
		HideAllCards();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetTravelTimeText(double _1)
	{
		if (_1 > 0.0)
		{
			SetTimerActive(_1: true);
			m_txtTimer.SetTextSafely(TravelUIUtility.GetFormatTravelTime(_1));
			m_txtTimerEnd.SetActiveSafely(_1: false);
		}
		else
		{
			SetTimerActive(_1: false);
			m_txtTimer.SetTextSafely(string.Empty);
			m_txtTimerEnd.SetActiveSafely(_1: true);
		}
	}

	public void AnimSlider(float _1, float _1)
	{
		if (m_doAnimSlider != null)
		{
			StopCoroutine(m_doAnimSlider);
		}
		m_doAnimSlider = DoAnimSlider(_1, _1);
		StartCoroutine(m_doAnimSlider);
	}

	private IEnumerator DoAnimSlider(float _1, float _1)
	{
		float p = 0f;
		float remainTime = _1 - _1;
		float num = _1;
		m_slider.minValue = 0f;
		m_slider.maxValue = _1;
		m_slider.value = num;
		SetTravelTimeText(_1 - num);
		SetSliderRunnerState(remainTime > 0f);
		while (p < 1f)
		{
			p += Time.unscaledDeltaTime / remainTime;
			num = Mathf.Lerp(_1, _1, p);
			m_slider.value = num;
			SetTravelTimeText(_1 - num);
			yield return null;
		}
		SetSliderAsEndStyle();
	}

	public void SetSliderAsEndStyle()
	{
		m_slider.value = m_slider.maxValue;
		SetTravelTimeText(0.0);
		SetSliderRunnerState(_1: false);
	}

	private void SetTimerActive(bool _1)
	{
		m_txtTimer.gameObject.SetActive(_1);
		m_iconTimer.gameObject.SetActive(_1);
	}

	private void SetSliderRunnerState(bool _1)
	{
		m_sliderRunner.SetToUIStateExtra(_1 ? "Run" : "Idle");
	}

	public void SetBottomGroupActive(bool _1)
	{
		m_btnWithdraw.SetActiveSafely(_1);
		m_resRoot.SetActiveSafely(_1);
	}

	public TravelLogCard CreateLogCard()
	{
		TravelLogCard travelLogCard = GameObjectUtility.AddControllerToGameObject<TravelLogCard>(GameObjectInstanteUtil.Instantiate(m_prefabCard, m_layout.transform));
		travelLogCard.Initlize("TravelLogCard", _1: true);
		m_cards.Add(travelLogCard);
		return travelLogCard;
	}

	public void HideAllCards()
	{
		foreach (TravelLogCard card in m_cards)
		{
			card.SetActive(_1: false);
		}
	}
}
