using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePetDuelPvpMatch : UIModule
{
	protected const string ACTIVE_ROOT_MATCH_NODE = "active_rootMatchNode";

	protected const string TXT_MATCH_TIME = "txt_matchTime";

	protected const string ACTIVE_MATCH_SUC_ROOT = "active_matchSucRoot";

	protected const string TXT_START_GAME_COUNTER = "txt_startGameCounter";

	protected const string ACTIVE_START_GAME_ROOT = "active_startGameRoot";

	protected const string ACTIVE_MULTI_BG = "active_multiBg";

	protected const string TXT_CANCEL = "txt_cancel";

	protected const string ACTIVE_BTN_CANCEL_MATCH = "active_btnCancelMatch";

	protected const string ONCLICK_CANCEL = "onclick_cancel";

	protected GameObjectBinderWrapBool m_activeRootMatchNode;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMatchTime;

	protected GameObjectBinderWrapBool m_activeMatchSucRoot;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStartGameCounter;

	protected GameObjectBinderWrapBool m_activeStartGameRoot;

	protected GameObjectBinderWrapBool m_activeMultiBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCancel;

	protected GameObjectBinderWrapBool m_activeBtnCancelMatch;

	protected LButtonBinderWrap<UnityAction> m_onclickCancel;

	protected const string PREPARE_ROOT_UP_LAYER_ANIM = "PrepareRoot_upLayerAnim";

	protected Animation m_prepareRootUpLayerAnim;

	private CanvasGroup m_cancelButtonCanvasGroup;

	private const float MatchDelayTime = 0.233f;

	private const string MatchHideDelayTimer = "cancelMatchDelay";

	private const string CountdownHideDelayTimer = "cancelCountdownDelay";

	private const string CountdownTimer = "petDuelPvpCountdown";

	private const string INPUT_AREA_MATCH = "matchArea";

	private TimerComponent m_timerComponent;

	private TimerComponent TimerComp => m_timerComponent ?? (m_timerComponent = AddComponent<TimerComponent>());

	public bool IsMatchSucRootActive => m_activeMatchSucRoot.Value;

	public bool IsMultiBgActive => m_activeMultiBg.Value;

	public override void BindComponent()
	{
		base.BindComponent();
		m_prepareRootUpLayerAnim = bind.GetComponent<Animation>("PrepareRoot_upLayerAnim");
		m_activeRootMatchNode = new GameObjectBinderWrapBool("active_rootMatchNode", bind);
		m_txtMatchTime = new LTextMeshProUGUIBinderWrap<string>("txt_matchTime", bind);
		m_activeMatchSucRoot = new GameObjectBinderWrapBool("active_matchSucRoot", bind);
		m_txtStartGameCounter = new LTextMeshProUGUIBinderWrap<string>("txt_startGameCounter", bind);
		m_activeStartGameRoot = new GameObjectBinderWrapBool("active_startGameRoot", bind);
		m_activeMultiBg = new GameObjectBinderWrapBool("active_multiBg", bind);
		m_txtCancel = new LTextMeshProUGUIBinderWrap<string>("txt_cancel", bind);
		m_activeBtnCancelMatch = new GameObjectBinderWrapBool("active_btnCancelMatch", bind);
		m_onclickCancel = new LButtonBinderWrap<UnityAction>("onclick_cancel", bind);
		m_cancelButtonCanvasGroup = bind.Get<GameObject>("active_btnCancelMatch").GetComponentInParent<CanvasGroup>(includeInactive: true);
	}

	public override void Created()
	{
		m_activeRootMatchNode.Value = false;
		m_activeMatchSucRoot.Value = false;
		m_activeStartGameRoot.Value = false;
		m_activeBtnCancelMatch.Value = false;
		m_activeMultiBg.Value = false;
		m_txtMatchTime.Value = string.Empty;
		m_txtCancel.Value = string.Empty;
	}

	public override void OnShow()
	{
		base.OnShow();
		PageBottomGamepadCuts.SetContentForceHidden(this, m_activeMultiBg.Value);
		RestoreCancelButtonPresentation();
	}

	public override void OnHide()
	{
		PageBottomGamepadCuts.SetContentForceHidden(this, isHidden: false);
		base.OnHide();
	}

	public override void OnClose()
	{
		PageBottomGamepadCuts.SetContentForceHidden(this, isHidden: false);
		m_timerComponent?.ClearTimer();
	}

	public override void Destroy()
	{
		PageBottomGamepadCuts.SetContentForceHidden(this, isHidden: false);
		base.Destroy();
	}

	private void SetMatchOverlayVisible(bool visible)
	{
		m_activeMultiBg.Value = visible;
		PageBottomGamepadCuts.SetContentForceHidden(this, visible && bShow);
	}

	public void SetBtnCancelMatchActive(bool active)
	{
		m_activeBtnCancelMatch.Value = active;
		if (active)
		{
			EnterMatchArea();
		}
		else if (!m_activeMultiBg.Value)
		{
			ExitMatchArea();
		}
		RestoreCancelButtonPresentation();
	}

	private void RestoreCancelButtonPresentation()
	{
		if (m_activeBtnCancelMatch.Value && !m_activeMultiBg.Value)
		{
			m_prepareRootUpLayerAnim.Stop("anim_PrepareRoot_upLayer_out");
			m_cancelButtonCanvasGroup.alpha = 1f;
		}
	}

	public void SetMatchTimeText(string text)
	{
		m_txtMatchTime.Value = text;
	}

	public void SetCancelText(string text)
	{
		m_txtCancel.Value = text;
	}

	public void HideMatchSuccess()
	{
		m_activeMatchSucRoot.Value = false;
	}

	public void RestorePresentation()
	{
		HideMatchSuccess();
		if (m_activeMultiBg.Value && !(m_prepareRootUpLayerAnim == null))
		{
			m_prepareRootUpLayerAnim.Stop();
			AnimationState animationState = m_prepareRootUpLayerAnim.get_Item("anim_PrepareRoot_upLayer_in");
			animationState.enabled = true;
			animationState.weight = 1f;
			animationState.time = animationState.length;
			m_prepareRootUpLayerAnim.Sample();
			m_prepareRootUpLayerAnim.Stop();
		}
	}

	public void PlayIn()
	{
		if (m_prepareRootUpLayerAnim != null)
		{
			m_prepareRootUpLayerAnim.Play("anim_PrepareRoot_upLayer_in");
		}
	}

	public void PlayOut()
	{
		if (m_prepareRootUpLayerAnim != null)
		{
			m_prepareRootUpLayerAnim.Play("anim_PrepareRoot_upLayer_out");
		}
	}

	public void SetOnCancelListener(UnityAction action)
	{
		m_onclickCancel.Add = action;
	}

	private void EnterMatchArea()
	{
		UIPageAreaStateMachine.instance.PushArea(GetParentPageName(), "matchArea");
	}

	private void ExitMatchArea()
	{
		UIPageAreaStateMachine.instance.PopArea(GetParentPageName(), "matchArea");
	}

	public void ShowMatch()
	{
		RemoveNamedTimer("cancelMatchDelay");
		RemoveNamedTimer("cancelCountdownDelay");
		RemoveNamedTimer("petDuelPvpCountdown");
		HideMatchSuccess();
		m_activeStartGameRoot.Value = false;
		m_activeRootMatchNode.Value = true;
		SetMatchOverlayVisible(visible: true);
		m_activeBtnCancelMatch.Value = true;
		PlayIn();
		EnterMatchArea();
	}

	public void ShowMatchSuc(Action onHidden)
	{
		m_activeMatchSucRoot.Value = true;
		PlayOutMatch(onHidden);
	}

	public void PlayOutMatch(Action onHidden)
	{
		m_activeBtnCancelMatch.Value = false;
		PlayOut();
		NewOrResetTimer("cancelMatchDelay", () =>
		{
			m_activeRootMatchNode.Value = false;
			SetMatchOverlayVisible(visible: false);
			ExitMatchArea();
			onHidden?.Invoke();
		}, 0.233f);
	}

	public void StartCountdown()
	{
		RemoveNamedTimer("cancelMatchDelay");
		RemoveNamedTimer("cancelCountdownDelay");
		HideMatchSuccess();
		m_activeRootMatchNode.Value = false;
		int seconds = TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_PVP_INVITE_PALY_COUNTDOWN"));
		SetMatchOverlayVisible(visible: true);
		m_activeStartGameRoot.Value = true;
		PlayIn();
		EnterMatchArea();
		m_txtStartGameCounter.Value = seconds.ToString();
		NewOrResetRepeatTimer("petDuelPvpCountdown", () =>
		{
			seconds--;
			m_txtStartGameCounter.Value = seconds.ToString();
			if (seconds <= 0)
			{
				RemoveNamedTimer("petDuelPvpCountdown");
			}
		}, 1f);
	}

	public void PlayOutCountdown(Action onHidden)
	{
		PlayOut();
		NewOrResetTimer("cancelCountdownDelay", () =>
		{
			SetMatchOverlayVisible(visible: false);
			m_activeStartGameRoot.Value = false;
			ExitMatchArea();
			onHidden?.Invoke();
		}, 0.233f);
		RemoveNamedTimer("petDuelPvpCountdown");
	}

	private void NewOrResetTimer(string timerName, Action callback, float interval)
	{
		TimerComponent timerComp = TimerComp;
		timerComp.RemoveTimer(timerName);
		timerComp.AddTimerOnce(timerName, (float _) =>
		{
			callback();
		}, interval);
	}

	private void NewOrResetRepeatTimer(string timerName, Action callback, float interval)
	{
		TimerComponent timerComp = TimerComp;
		timerComp.RemoveTimer(timerName);
		timerComp.AddTimer(timerName, (float _) =>
		{
			callback();
		}, interval);
	}

	private void RemoveNamedTimer(string timerName)
	{
		m_timerComponent?.RemoveTimer(timerName);
	}
}
