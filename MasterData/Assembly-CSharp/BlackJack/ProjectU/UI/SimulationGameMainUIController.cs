using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameMainUIController : UIControllerBase
{
	private enum PerformancePhase
	{
		Idle,
		Opening,
		Performing,
		Settling
	}

	public SimulationGameMainAudienceUIController m_audienceCtrl;

	public SimulationGameMainIncomeTipUIController m_incomeTipCtrl;

	public SimulationGameMainSpineUIController m_spineCtrl;

	private SimulationGameInfo m_gameInfo;

	private bool m_isAudiencePlayEnd;

	private bool m_isSpinePlayEnd;

	private bool m_isSliderChangePlayEnd;

	private PerformancePhase m_performancePhase;

	private int m_incFamePoints;

	private float m_sliderChangePlayTimer;

	private const float m_sliderChangePlayDuration = 1.5f;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_panelRoot;

	[AutoBind("./Root/FrontBG", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_performanceState;

	[AutoBind("./Root/InfoGroup/Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dayTipState;

	[AutoBind("./Root/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_openAniStateCtrl;

	[AutoBind("./Root/InfoGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_performanceSlider;

	[AutoBind("./Root/LeftGroup/LeftButtonList/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/InfoGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Root/LeftGroup/PopularityGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_fameSlider;

	[AutoBind("./Root/LeftGroup/PopularityGroup/ValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fameSliderValue;

	[AutoBind("./Root/LeftGroup/PopularityGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fameLevelText;

	[AutoBind("./Root/LeftGroup/PopularityGroup/Fx", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_fameLevelUpFx;

	[AutoBind("./Root/InfoGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dayText;

	[AutoBind("./Root/InfoGroup/Root/ExpectedMoney/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_incomeText;

	[AutoBind("./Root/InfoGroup/Root/HaveMoney/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_incomeTotalText;

	[AutoBind("./Root/LeftGroup/LeftButtonList/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_performanceTuneButton;

	[AutoBind("./Root/LeftGroup/LeftButtonList/Button2", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_buildingButton;

	[AutoBind("./Root/LeftGroup/LeftButtonList/Button3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_actorButton;

	[AutoBind("./Root/LeftGroup/LeftButtonList/Button4", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_commentButton;

	[AutoBind("./Root/LeftGroup/LeftButtonList/Button5", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_taskButton;

	[AutoBind("./Root/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_openMarketButton;

	public event Action EventOnPerformanceEnd;

	public event Action<UIControllerBase> EventOnOpenMarketClick;

	public UIProcess CreateShowPanelState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreatePerformanceState(bool _1)
	{
		if (_1)
		{
			SwitchToOpenedState();
		}
		else
		{
			SwitchToUnopenedState();
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_performanceState, _1 ? "Open" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(SimulationGameInfo _1, bool _1, int _1)
	{
		if (_1 != null)
		{
			m_gameInfo = _1;
			UpdateFameInfo();
			UpdateDayInfo();
			UpdateButtonVisible();
			UpdateIncomeInfo(_1);
		}
	}

	public void UpdateIncomeInfo(int _1)
	{
		if (m_gameInfo != null)
		{
			m_incomeText.SetTextSafely("+" + _1);
			m_incomeTotalText.SetTextSafely(m_gameInfo.CurInComes.ToString());
		}
	}

	public void StartPerformance(SimulationGameOperateInfo _1, int _1)
	{
		if (m_performancePhase != PerformancePhase.Opening)
		{
			return;
		}
		m_performancePhase = PerformancePhase.Performing;
		m_isAudiencePlayEnd = false;
		m_isSpinePlayEnd = false;
		m_isSliderChangePlayEnd = false;
		m_incFamePoints = _1.IncFamePoints;
		m_sliderChangePlayTimer = 0f;
		if (m_audienceCtrl != null)
		{
			if (!m_audienceCtrl.InitPerformanceData(_1, _1))
			{
				Debug.LogError("[SimulationGameMainUIController] StartPerformance: InitPerformanceData failed");
				return;
			}
			m_audienceCtrl.StartPerformance();
		}
		m_spineCtrl.ShowDialog(_1);
	}

	private void Update()
	{
		PerformancePhase performancePhase = m_performancePhase;
		if ((uint)(performancePhase - 2) <= 1u)
		{
			m_audienceCtrl.OnUpdate(Time.deltaTime);
			m_incomeTipCtrl.OnUpdate(Time.deltaTime);
			m_spineCtrl.OnUpdate(Time.deltaTime);
			UpdatePerformanceSlider();
			CheckPerformanceEnd();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_audienceCtrl = GameObjectUtility.AddControllerToGameObject<SimulationGameMainAudienceUIController>(m_panelRoot.gameObject);
		m_incomeTipCtrl = GameObjectUtility.AddControllerToGameObject<SimulationGameMainIncomeTipUIController>(m_panelRoot.gameObject);
		m_spineCtrl = GameObjectUtility.AddControllerToGameObject<SimulationGameMainSpineUIController>(m_panelRoot.gameObject);
		if (m_audienceCtrl != null)
		{
			m_audienceCtrl.EventOnPerformanceEnd += OnAudiencePerformanceEnd;
			m_audienceCtrl.EventOnEmotionEnd += OnAudienceEmotionEnd;
		}
		if (m_spineCtrl != null)
		{
			m_spineCtrl.EventOnPerformanceEnd += OnSpinePerformanceEnd;
		}
	}

	private void SwitchToOpenedState()
	{
		m_performancePhase = PerformancePhase.Opening;
		m_incomeTipCtrl.ClearAllTips();
		m_spineCtrl.ShowActor();
		SetButtonsInteractable(_1: false);
		m_dayTipState.SetToUIStateExtra("Close");
		m_openAniStateCtrl.SetToUIStateExtra("Show");
		m_fameLevelUpFx.SetActiveSafely(_1: false);
		UpdatePerformanceSlider();
	}

	private void SwitchToUnopenedState()
	{
		m_performancePhase = PerformancePhase.Idle;
		m_spineCtrl.Hide();
		m_audienceCtrl.HideAudience();
		m_dayTipState.SetToUIStateExtra("Show");
		m_openAniStateCtrl.SetToUIStateExtra("Close");
		m_fameLevelUpFx.SetActiveSafely(_1: false);
		SetButtonsInteractable(_1: true);
	}

	private void UpdateFameInfo()
	{
		if (m_gameInfo == null || m_gameInfo.Conf == null)
		{
			return;
		}
		ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(m_gameInfo.CurFameInfo);
		if (configDataSimulationGameFameInfo == null)
		{
			return;
		}
		if (configDataSimulationGameFameInfo.IsMaxLevel())
		{
			m_fameSliderValue.SetTextSafely(StringTableId.StringTableId_SimulationGameMaxLevel.GetString());
			m_fameSlider.value = 1f;
		}
		else
		{
			int num = 0;
			ConfigDataSimulationGameFameInfo preLevel = ConfigDataSimulationGameFameInfo.GetPreLevel(configDataSimulationGameFameInfo);
			if (preLevel != null)
			{
				num = preLevel.FamePoints;
			}
			int num2 = configDataSimulationGameFameInfo.FamePoints - num;
			int num3 = m_gameInfo.CurFamePoints - num;
			m_fameSliderValue.SetTextSafely(string.Format("<color={0}>{1}</color>/{2}", "#FCF4CD", num3, num2));
			m_fameSlider.value = (((float)num2 > float.Epsilon) ? ((float)num3 / (float)num2) : 0f);
		}
		if (m_fameLevelText != null)
		{
			m_fameLevelText.text = configDataSimulationGameFameInfo.Level.ToString();
		}
	}

	private void UpdateButtonVisible()
	{
		bool flag = GameStaticVar.gamePlayer._0024jYD(m_gameInfo, m_gameInfo.Conf.UnlockBuilding, null);
		bool flag2 = GameStaticVar.gamePlayer._0024jYD(m_gameInfo, m_gameInfo.Conf.UnlockComment, null);
		m_buildingButton.SetActiveSafely(flag);
		m_commentButton.SetActiveSafely(flag2);
	}

	private void UpdateDayInfo()
	{
		if (m_gameInfo != null && m_gameInfo.Conf != null && m_dayText != null)
		{
			m_dayText.text = string.Format(StringTableId.StringTableId_TheDayth.GetString(), m_gameInfo.CurDay);
		}
	}

	private void SetButtonsInteractable(bool _1)
	{
		if (m_performanceTuneButton != null)
		{
			m_performanceTuneButton.interactable = _1;
		}
		if (m_buildingButton != null)
		{
			m_buildingButton.interactable = _1;
		}
		if (m_actorButton != null)
		{
			m_actorButton.interactable = _1;
		}
		if (m_commentButton != null)
		{
			m_commentButton.interactable = _1;
		}
		if (m_taskButton != null)
		{
			m_taskButton.interactable = _1;
		}
		if (m_openMarketButton != null)
		{
			m_openMarketButton.interactable = _1;
		}
	}

	private void OnAudiencePerformanceEnd()
	{
		m_isAudiencePlayEnd = true;
		CheckPerformanceEnd();
	}

	private void OnSpinePerformanceEnd()
	{
		m_isSpinePlayEnd = true;
		CheckPerformanceEnd();
	}

	private void UpdatePerformanceSlider()
	{
		if (m_performanceSlider == null)
		{
			return;
		}
		switch (m_performancePhase)
		{
		case PerformancePhase.Performing:
		{
			float performanceProgress = m_spineCtrl.GetPerformanceProgress();
			if (m_performanceSlider.value != performanceProgress)
			{
				m_performanceSlider.value = performanceProgress;
			}
			break;
		}
		case PerformancePhase.Settling:
			if (m_performanceSlider.value != 1f)
			{
				m_performanceSlider.value = 1f;
			}
			break;
		default:
			m_performanceSlider.value = 0f;
			break;
		}
	}

	private void CheckPerformanceEnd()
	{
		switch (m_performancePhase)
		{
		case PerformancePhase.Performing:
			if (m_isAudiencePlayEnd && m_isSpinePlayEnd)
			{
				m_performancePhase = PerformancePhase.Settling;
				if (m_incFamePoints > 0)
				{
					m_fameLevelUpFx.SetActiveSafely(_1: true);
					UpdateFameInfo();
					m_sliderChangePlayTimer = 0f;
				}
				else
				{
					m_isSliderChangePlayEnd = true;
				}
			}
			break;
		case PerformancePhase.Settling:
			if (!m_isSliderChangePlayEnd)
			{
				m_sliderChangePlayTimer += Time.deltaTime;
				if (m_sliderChangePlayTimer >= 1.5f)
				{
					m_isSliderChangePlayEnd = true;
				}
			}
			if (m_isSliderChangePlayEnd)
			{
				m_performancePhase = PerformancePhase.Idle;
				EventOnPerformanceEnd?.Invoke();
			}
			break;
		}
	}

	private void OnAudienceEmotionEnd(SimulationGameUtil.EmotionSpawnInfo _1)
	{
		if (m_incomeTipCtrl != null)
		{
			m_incomeTipCtrl.ShowIncomeTip(_1);
		}
	}
}
