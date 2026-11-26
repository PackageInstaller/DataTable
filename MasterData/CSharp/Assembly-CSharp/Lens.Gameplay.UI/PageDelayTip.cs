using System;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Perf;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageDelayTip")]
public class PageDelayTip : Page, IEscSystem, IUISystem
{
	private Action m_onCloseAction;

	private int m_delay;

	private string m_timerName = "DelayTipTimer";

	private string m_forward = string.Empty;

	private string m_backward = string.Empty;

	private const string TXT_CONTENT = "txt_content";

	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string IMG_CLOSE = "img_close";

	private const string TXT_FORWARD = "txt_forward";

	private const string TXT_BEHIND = "txt_behind";

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private GameObjectBinderWrapBool m_imgClose;

	private LTextMeshProUGUIBinderWrap<string> m_txtForward;

	private LTextMeshProUGUIBinderWrap<string> m_txtBehind;

	public override void Created()
	{
		SetPlatFormDiff();
		SetCloseAction(ExitAction);
	}

	public override void OnPreOpen()
	{
		if (options is DelayTipData data)
		{
			InitData(data);
			StartTimer();
		}
		else
		{
			MJLog.LogError("options is not DelayTipData", ELogModule.UIMgr);
		}
	}

	public override void OnClose()
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.ClearTimer(m_timerName);
	}

	public void OnEsc()
	{
		ExitAction();
	}

	private void InitData(DelayTipData data)
	{
		m_onCloseAction = data.OnClose;
		m_delay = data.Delay;
		m_forward = data.Forward;
		m_backward = data.Backward;
	}

	private void SetPlatFormDiff()
	{
		bool escVisibility = RuntimePerf.platform == Platform.Standalone;
		SetEscVisibility(escVisibility);
	}

	private void StartTimer()
	{
		StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.StartTimer(m_timerName, 1, TimerDelay, TimerClose, m_delay, m_delay, isIncrement: false, immediateExecute: true);
	}

	private void TimerDelay(float time)
	{
		RefreshContent(time.ToString());
	}

	private void TimerClose()
	{
	}

	private void ExitAction()
	{
		MJLog.LogError("test exit action{0}", m_delay, ELogModule.MultiTeam);
		UIManager.Close<PageDelayTip>();
		m_onCloseAction?.Invoke();
	}

	private void SetEscVisibility(bool visible)
	{
		bind.SetBool("img_close", visible);
	}

	private void SetCloseAction(UnityAction action)
	{
		MJLog.LogError("设置action", ELogModule.MultiTeam);
		bind.SetAction("onClick_close", action);
	}

	private void RefreshContent(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			MJLog.LogError("设置action", ELogModule.MultiTeam);
			return;
		}
		bind.SetString("txt_content", content);
		bind.SetString("txt_forward", m_forward);
		bind.SetString("txt_behind", m_backward);
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_imgClose = new GameObjectBinderWrapBool("img_close", bind);
		m_txtForward = new LTextMeshProUGUIBinderWrap<string>("txt_forward", bind);
		m_txtBehind = new LTextMeshProUGUIBinderWrap<string>("txt_behind", bind);
	}
}
