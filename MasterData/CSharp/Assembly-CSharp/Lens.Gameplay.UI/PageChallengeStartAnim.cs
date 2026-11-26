using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageChallengeStart")]
public class PageChallengeStartAnim : Page, IUpdateSystem
{
	protected const string TEXT_SCORE_TIP = "text_score_tip";

	protected LTextMeshProUGUIBinderWrap<string> m_textScoreTip;

	protected const string GO = "go";

	protected const string ANIM = "anim";

	protected const string GO_Q = "go_q";

	protected const string COUNTDOWN_CONTROLLER = "countdownController";

	protected const string COUNTDOWN_TIP = "countdown_tip";

	protected const string SCORE_TIP_ANIM = "score_tip_anim";

	protected RectTransform m_go;

	protected Animator m_anim;

	protected RectTransform m_goQ;

	protected StartCountdownController m_countdownController;

	protected RectTransform m_countdownTip;

	protected Animation m_scoreTipAnim;

	private TimerComponent m_TimerComponent;

	private HashSet<string> m_HideMyPageReason = new HashSet<string>();

	private IReadOnlyList<string> whitePages;

	private bool m_AllowUpdate;

	private bool m_IsCounting;

	private TimerComponent _timer;

	private Action m_CountdownCompleteCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_go = bind.GetComponent<RectTransform>("go");
		m_anim = bind.GetComponent<Animator>("anim");
		m_goQ = bind.GetComponent<RectTransform>("go_q");
		m_countdownController = bind.GetComponent<StartCountdownController>("countdownController");
		m_countdownTip = bind.GetComponent<RectTransform>("countdown_tip");
		m_scoreTipAnim = bind.GetComponent<Animation>("score_tip_anim");
		m_textScoreTip = new LTextMeshProUGUIBinderWrap<string>("text_score_tip", bind);
	}

	public override void Initialize(PageConfig config)
	{
		base.Initialize(config);
		whitePages = TDGameTable.QueryListString(ConstType.CHALLENGE_TARGET_UI_HIEARCHY, new List<string>());
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnOtherPageShow);
		UIManager.RegisterEvent(EUIStatus.Closed, OnOtherPageHide);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		_timer = AddComponent<TimerComponent>();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeStartAnim, OnChallengeStartAnim);
	}

	public override void Destroy()
	{
		base.Destroy();
		m_go = null;
		m_anim = null;
		m_goQ = null;
		m_countdownController = null;
		_timer.ClearTimer();
		if (EventAdapter<EWorldEvent>.instance != null)
		{
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeStartAnim, OnChallengeStartAnim);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		m_TimerComponent.AddTimerOnce("OnChallengeStartAnim", (float ud) =>
		{
			UIManager.Close(name);
		}, 6f);
	}

	public override void OnClose()
	{
		m_TimerComponent.ClearTimer();
		m_IsCounting = false;
		m_AllowUpdate = false;
		m_CountdownCompleteCallback = null;
		OnCloseCallback();
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnOtherPageShow);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnOtherPageHide);
	}

	public override void OnShow()
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage == null)
		{
			return;
		}
		_ = UIManager.GetPageConfig(topPage.name).group;
		bool flag = false;
		for (int i = 0; i < whitePages.Count; i++)
		{
			if (whitePages.get_Item(i).Equals(topPage.name))
			{
				flag = true;
				break;
			}
		}
		if ((topPage.config.mode != EUIMode.Coexist && topPage.name != name && topPage.name != "pageMainCity" && !topPage.config.control.controlTime) | flag)
		{
			m_HideMyPageReason.Add(topPage.name);
			RefreshHide();
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_AllowUpdate && m_IsCounting && m_countdownController != null)
		{
			m_countdownController.UpdateCountdown(deltaTime);
		}
	}

	private void OnChallengeStartAnim(EWorldEvent et, VarList data)
	{
		int num = data.GetInt(0);
		bool flag = data.GetBool(1);
		int num2 = data.GetInt(2);
		m_CountdownCompleteCallback = data.GetObject(3) as Action;
		string countdownSFX = data.GetString(4);
		string startSFX = data.GetString(5);
		bool flag2 = num == 2;
		if (m_go != null)
		{
			m_go.SetActive(!flag2);
		}
		if (m_goQ != null)
		{
			m_goQ.SetActive(flag2);
		}
		m_IsCounting = false;
		m_AllowUpdate = false;
		switch (num)
		{
		case 2:
			if (m_countdownController != null)
			{
				m_IsCounting = true;
				m_AllowUpdate = true;
				m_TimerComponent.ClearTimer();
				m_countdownController.StartCountdown(OnCountdownComplete, countdownSFX, startSFX);
			}
			break;
		case 0:
			if (m_anim != null)
			{
				m_anim.Play(ChallengeConst.ChallengeStartAnim);
			}
			AudioManager.Play(ChallengeConst.ChallengeStartAudio_1);
			break;
		default:
			if (m_anim != null)
			{
				m_anim.Play(ChallengeConst.ChallengeStartAnim, 0, 0.75f);
			}
			AudioManager.Play(ChallengeConst.ChallengeStartAudio_2);
			break;
		}
		if (flag)
		{
			DoStartTipAnim(num2);
		}
	}

	private void DoStartTipAnim(long timeLimit = 0L)
	{
		if (_timer.FindTimer("timeLimitEnd"))
		{
			Close();
		}
		ChallengeTimeViewData currentTimeData = AzurWorld.ChallengeMgr.GetCurrentTimeData();
		TDWords value = default;
		if (!string.IsNullOrEmpty(currentTimeData.InitData.startTipKey))
		{
			value = TDWordsTable.GetData(currentTimeData.InitData.startTipKey);
		}
		if (value == null)
		{
			value = TDWordsTable.GetData(ChallengeConst.StartTips);
		}
		m_textScoreTip.Value = string.Format(value.words.value, timeLimit.ToString());
		if (!m_countdownTip.gameObject.activeSelf)
		{
			m_countdownTip.gameObject.SetActive(value: true);
		}
		AudioManager.Play(ChallengeConst.ChallengeStartAudio_3);
	}

	private void Close()
	{
		_timer.ClearTimer();
	}

	private void OnCountdownComplete()
	{
		m_IsCounting = false;
		m_AllowUpdate = false;
		Action countdownCompleteCallback = m_CountdownCompleteCallback;
		m_CountdownCompleteCallback = null;
		UIManager.Close(name);
		countdownCompleteCallback?.Invoke();
	}

	private void OnOtherPageShow(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (text == UIPageName.pageChallengeMain || UIManager.GetPageConfig(text).group != EUIGroup.Stack)
		{
			return;
		}
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < whitePages.Count; i++)
		{
			if (whitePages.get_Item(i).Equals(topPage.name))
			{
				flag = true;
				break;
			}
		}
		if ((topPage.config.mode != EUIMode.Coexist && topPage.name != name && topPage.name != "pageMainCity" && !topPage.config.control.controlTime) | flag)
		{
			m_HideMyPageReason.Add(topPage.name);
			RefreshHide();
		}
	}

	private void OnOtherPageHide(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (!(text == UIPageName.pageChallengeMain))
		{
			m_HideMyPageReason.Remove(text);
			RefreshHide();
		}
	}

	private void RefreshHide()
	{
		if (status != EUIStatus.Opened && status != EUIStatus.Showed)
		{
			return;
		}
		if (m_HideMyPageReason.Count > 0)
		{
			if (gameObject.activeSelf)
			{
				m_AllowUpdate = false;
				gameObject.SetActive(value: false);
			}
		}
		else if (!gameObject.activeSelf)
		{
			m_AllowUpdate = true;
			gameObject.SetActive(value: true);
		}
	}
}
