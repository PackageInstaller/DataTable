using Azur.Gameplay.CommonSettle;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayableCommonSettleFail")]
public class PagePlayableCommonSettleFail : Page
{
	protected const string GO_REALISTIC_BTN_EXIT = "go_realisticBtnExit";

	protected const string GO_REALISTIC_BTN_START_OVER = "go_realisticBtnStartOver";

	protected LButtonBinderWrap<UnityAction> m_realisticBtnExit;

	protected LButtonBinderWrap<UnityAction> m_realisticBtnStartOver;

	protected const string GO_BTN_EXIT = "go_btnExit";

	protected const string GO_BTN_START_OVER = "go_btnStartOver";

	protected LButtonBinderWrap<UnityAction> m_goBtnExit;

	protected LButtonBinderWrap<UnityAction> m_goBtnStartOver;

	protected const string TRANS_FAIL = "trans_fail";

	protected RectTransform m_transFail;

	protected RectTransform m_transRealistic;

	protected RectTransform m_transBtnGroup;

	protected RectTransform m_transRealisticBtnGroup;

	private bool m_playRealisticAudio;

	private UnityAction m_pageClosedAction;

	private UnityAction m_exitAction;

	private UnityAction m_restartAction;

	private ModulePlayableCommonSettleFail m_failModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transRealistic = bind.GetComponent<RectTransform>("trans_realistic");
		m_transBtnGroup = bind.GetComponent<RectTransform>("trans_btnGroup");
		m_transRealisticBtnGroup = bind.GetComponent<RectTransform>("trans_realisticBtnGroup");
		m_realisticBtnExit = new LButtonBinderWrap<UnityAction>("go_realisticBtnExit", bind);
		m_realisticBtnStartOver = new LButtonBinderWrap<UnityAction>("go_realisticBtnStartOver", bind);
		m_transFail = bind.GetComponent<RectTransform>("trans_fail");
		m_goBtnExit = new LButtonBinderWrap<UnityAction>("go_btnExit", bind);
		m_goBtnStartOver = new LButtonBinderWrap<UnityAction>("go_btnStartOver", bind);
	}

	public override void Created()
	{
		m_failModule = AddModule<ModulePlayableCommonSettleFail, GameObject>(this, m_transFail.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_pageClosedAction = null;
		if (options is PagePlayableCommonSettleFailOptions pagePlayableCommonSettleFailOptions)
		{
			bool flag = pagePlayableCommonSettleFailOptions.Style == EPlayableSettleStyle.Realistic;
			m_playRealisticAudio = flag && pagePlayableCommonSettleFailOptions.PlaySettleAudio;
			m_transFail.gameObject.SetActive(!flag);
			m_transRealistic.gameObject.SetActive(flag);
			m_transBtnGroup.gameObject.SetActive(!flag);
			m_transRealisticBtnGroup.gameObject.SetActive(flag);
			m_pageClosedAction = pagePlayableCommonSettleFailOptions.PageClosedAction;
			m_exitAction = pagePlayableCommonSettleFailOptions.ExitAction;
			m_restartAction = pagePlayableCommonSettleFailOptions.RestartAction;
			ModulePlayableCommonSettleFailOptions modulePlayableCommonSettleFailOptions = ClassManager.Get<ModulePlayableCommonSettleFailOptions>();
			modulePlayableCommonSettleFailOptions.PlaySettleAudio = !flag && pagePlayableCommonSettleFailOptions.PlaySettleAudio;
			m_failModule?.SetOptions(modulePlayableCommonSettleFailOptions);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (m_playRealisticAudio)
		{
			GameAudioManager.PlaySound("Play_SFX_World_GPO_Puzzle_TTDDL_Failed");
		}
		m_realisticBtnExit.Add = OnExitButtonClicked;
		m_realisticBtnStartOver.Add = OnRestartButtonClicked;
		m_goBtnExit.Add = OnExitButtonClicked;
		m_goBtnStartOver.Add = OnRestartButtonClicked;
	}

	public override void OnClose()
	{
		UnityAction pageClosedAction = m_pageClosedAction;
		m_pageClosedAction = null;
		m_realisticBtnExit.Remove = OnExitButtonClicked;
		m_realisticBtnStartOver.Remove = OnRestartButtonClicked;
		m_goBtnExit.Remove = OnExitButtonClicked;
		m_goBtnStartOver.Remove = OnRestartButtonClicked;
		m_exitAction = null;
		m_restartAction = null;
		base.OnClose();
		pageClosedAction?.Invoke();
	}

	private void OnExitButtonClicked()
	{
		m_exitAction?.Invoke();
	}

	private void OnRestartButtonClicked()
	{
		m_restartAction?.Invoke();
	}
}
