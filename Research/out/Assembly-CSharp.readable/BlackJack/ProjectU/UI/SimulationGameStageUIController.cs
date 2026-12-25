using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameStageUIController : UIControllerBase
{
	private SimulationGameMainSpineUIController m_spineCtrl;

	private SimulationGameMainAudienceUIController m_audienceCtrl;

	private bool m_isPlaying;

	private bool m_isSpinePlayEnd;

	private bool m_isAudiencePlayEnd;

	private Vector3 m_leftGroupPosition;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_root;

	[AutoBind("./Root/FrontBG", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_frontState;

	[AutoBind("./Root/LeftGroup/LeftButtonList", AutoBindAttribute.InitState.NotInit, false)]
	private CanvasGroup m_buttonListGroup;

	[AutoBind("./Root/LeftGroup/LeftButtonList/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/LeftGroup/PopularityGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_popularityGroup;

	[AutoBind("./Root/InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_infoGroup;

	[AutoBind("./Root/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_startButton;

	[AutoBind("./Root/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_titleState;

	[AutoBind("./Root/AudienceGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_audienceGroup;

	[AutoBind("./Root/ScoreGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_scoreGroup;

	public Transform Root => m_root;

	public SimulationGameMainSpineUIController SpineController => m_spineCtrl;

	public event Action EventOnPerformanceEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftGroupPosition = m_buttonListGroup.transform.parent.localPosition;
		m_spineCtrl = GameObjectUtility.AddControllerToGameObject<SimulationGameMainSpineUIController>(m_root.gameObject);
		m_spineCtrl.EventOnPerformanceEnd += OnPerformanceEnd;
	}

	public void ShowStandaloneView()
	{
		m_popularityGroup.SetActiveSafely(p2: false);
		m_infoGroup.SetActiveSafely(p2: false);
		m_startButton.SetActiveSafely(p2: false);
		m_titleState.SetActiveSafely(p2: false);
		m_audienceGroup.SetActiveSafely(p2: false);
		m_scoreGroup.SetActiveSafely(p2: false);
		foreach (Transform item in m_buttonListGroup.transform)
		{
			item.SetActiveSafely(p2: false);
		}
	}

	public void ShowReturnButton()
	{
		Transform parent = m_buttonListGroup.transform.parent;
		parent.localPosition = m_leftGroupPosition;
		parent.SetActiveSafely(p2: true);
		m_buttonListGroup.SetActiveSafely(p2: true);
		m_buttonListGroup.alpha = 1f;
		m_closeButton.SetActiveSafely(p2: true);
	}

	public UIProcess CreateOpeningState()
	{
		m_spineCtrl.ShowActor();
		return CreatePerformanceState(p1: true);
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess CreatePerformanceState(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_frontState, p1 ? "Open" : "Close", p3: false, p4: true));
	}

	public void SetTitleVisible(bool p1)
	{
		m_titleState.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void Play(ConfigDataSimulationGameTuneTitleInfo p1, ConfigDataSimulationGameFameInfo p2)
	{
		ShowStandaloneView();
		if (m_audienceCtrl == null)
		{
			m_audienceCtrl = GameObjectUtility.AddControllerToGameObject<SimulationGameMainAudienceUIController>(m_root.gameObject);
			m_audienceCtrl.EventOnPerformanceEnd += OnAudiencePerformanceEnd;
		}
		m_isSpinePlayEnd = false;
		m_isAudiencePlayEnd = !m_audienceCtrl.InitPerformanceData(p2, Mathf.Max(1, p2.InComeBase));
		if (!m_isAudiencePlayEnd)
		{
			m_audienceGroup.SetActiveSafely(p2: true);
			m_audienceCtrl.StartPerformance();
		}
		m_isPlaying = true;
		m_spineCtrl.ShowDialog(p1);
	}

	public void Hide()
	{
		m_spineCtrl.Hide();
		if (m_audienceCtrl != null)
		{
			m_audienceCtrl.HideAudience();
		}
		if (m_isPlaying)
		{
			m_isPlaying = false;
			AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		}
	}

	private void Update()
	{
		if (m_isPlaying)
		{
			m_audienceCtrl.OnUpdate(Time.deltaTime);
			m_spineCtrl.OnUpdate(Time.deltaTime);
		}
	}

	private void OnPerformanceEnd()
	{
		m_isSpinePlayEnd = true;
		CheckPerformanceEnd();
	}

	private void OnAudiencePerformanceEnd()
	{
		m_isAudiencePlayEnd = true;
		CheckPerformanceEnd();
	}

	private void CheckPerformanceEnd()
	{
		if (m_isPlaying && m_isSpinePlayEnd && m_isAudiencePlayEnd)
		{
			m_isPlaying = false;
			EventOnPerformanceEnd?.Invoke();
		}
	}

	public override void Clear()
	{
		m_spineCtrl.EventOnPerformanceEnd -= OnPerformanceEnd;
		if (m_audienceCtrl != null)
		{
			m_audienceCtrl.EventOnPerformanceEnd -= OnAudiencePerformanceEnd;
		}
		base.Clear();
	}
}
