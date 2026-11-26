using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.UI.CommonSettle.CountCloud;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayableCommonSettleSuccess")]
public class PagePlayableCommonSettleSuccess : Page
{
	protected const string GO_REALISTIC_BTN_EXIT = "go_realisticBtnExit";

	protected const string GO_REALISTIC_BTN_START_OVER = "go_realisticBtnStartOver";

	protected LButtonBinderWrap<UnityAction> m_realisticBtnExit;

	protected LButtonBinderWrap<UnityAction> m_realisticBtnStartOver;

	protected const string GO_BTN_EXIT = "go_btnExit";

	protected const string GO_BTN_START_OVER = "go_btnStartOver";

	protected const string M_QUIT_BTN_ON_CLICK = "m_quitBtnOnClick";

	protected LButtonBinderWrap<UnityAction> m_goBtnExit;

	protected LButtonBinderWrap<UnityAction> m_goBtnStartOver;

	protected LButtonBinderWrap<UnityAction> m_mQuitBtnOnClick;

	protected const string TRANS_SUCCESS = "trans_success";

	protected const string TRANS_COUNT_CLOUD = "trans_countCloud";

	protected RectTransform m_transSuccess;

	protected RectTransform m_transCountCloud;

	protected RectTransform m_transRealistic;

	protected RectTransform m_transBtnGroup;

	protected RectTransform m_transRealisticBtnGroup;

	private const string COUNT_CLOUD_DETAIL_MODULE_NAME = "modulePlayableCountCloudSettleDetail";

	private ModulePlayableCommonSettleSuccess m_successModule;

	private bool m_playRealisticAudio;

	private string m_realisticAudioName;

	private UnityAction m_pageClosedAction;

	private UnityAction m_exitAction;

	private UnityAction m_restartAction;

	private UnityAction m_closeAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transRealistic = bind.GetComponent<RectTransform>("trans_realistic");
		m_transBtnGroup = bind.GetComponent<RectTransform>("trans_btnGroup");
		m_transRealisticBtnGroup = bind.GetComponent<RectTransform>("trans_realisticBtnGroup");
		m_realisticBtnExit = new LButtonBinderWrap<UnityAction>("go_realisticBtnExit", bind);
		m_realisticBtnStartOver = new LButtonBinderWrap<UnityAction>("go_realisticBtnStartOver", bind);
		m_transSuccess = bind.GetComponent<RectTransform>("trans_success");
		m_transCountCloud = bind.GetComponent<RectTransform>("trans_countCloud");
		m_goBtnExit = new LButtonBinderWrap<UnityAction>("go_btnExit", bind);
		m_goBtnStartOver = new LButtonBinderWrap<UnityAction>("go_btnStartOver", bind);
		m_mQuitBtnOnClick = new LButtonBinderWrap<UnityAction>("m_quitBtnOnClick", bind);
	}

	public override void Created()
	{
		m_successModule = AddModule<ModulePlayableCommonSettleSuccess, GameObject>(this, m_transSuccess.gameObject);
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.isDestroyImm = true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_pageClosedAction = null;
		if (options is PagePlayableCommonSettleSuccessOptions pagePlayableCommonSettleSuccessOptions)
		{
			bool flag = pagePlayableCommonSettleSuccessOptions.Style == EPlayableSettleStyle.Realistic;
			m_playRealisticAudio = flag && pagePlayableCommonSettleSuccessOptions.SuccessData.PlaySettleAudio;
			m_realisticAudioName = (string.IsNullOrEmpty(pagePlayableCommonSettleSuccessOptions.SuccessData.CompleteAudioName) ? "Play_SFX_World_GPO_Puzzle_TTDDL_Complete" : pagePlayableCommonSettleSuccessOptions.SuccessData.CompleteAudioName);
			m_transSuccess.gameObject.SetActive(!flag);
			m_transRealistic.gameObject.SetActive(flag);
			m_transBtnGroup.gameObject.SetActive(!flag);
			m_transRealisticBtnGroup.gameObject.SetActive(flag);
			m_pageClosedAction = pagePlayableCommonSettleSuccessOptions.PageClosedAction;
			m_exitAction = pagePlayableCommonSettleSuccessOptions.ExitAction;
			m_restartAction = pagePlayableCommonSettleSuccessOptions.RestartAction;
			m_closeAction = pagePlayableCommonSettleSuccessOptions.CloseAction;
			PlayableCommonSettleSuccessUIOptions playableCommonSettleSuccessUIOptions = ClassManager.Get<PlayableCommonSettleSuccessUIOptions>();
			playableCommonSettleSuccessUIOptions.Data = (flag ? default(PlayableCommonSettleSuccessData) : pagePlayableCommonSettleSuccessOptions.SuccessData);
			m_successModule?.SetOptions(playableCommonSettleSuccessUIOptions);
			RegisterDetailModule(pagePlayableCommonSettleSuccessOptions);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (m_playRealisticAudio)
		{
			GameAudioManager.PlaySound(m_realisticAudioName);
		}
		m_realisticBtnExit.Add = OnExitButtonClicked;
		m_realisticBtnStartOver.Add = OnRestartButtonClicked;
		m_goBtnExit.Add = OnExitButtonClicked;
		m_goBtnStartOver.Add = OnRestartButtonClicked;
		m_mQuitBtnOnClick.Add = OnCloseButtonClicked;
	}

	public override void OnClose()
	{
		UnityAction pageClosedAction = m_pageClosedAction;
		m_pageClosedAction = null;
		m_realisticBtnExit.Remove = OnExitButtonClicked;
		m_realisticBtnStartOver.Remove = OnRestartButtonClicked;
		m_goBtnExit.Remove = OnExitButtonClicked;
		m_goBtnStartOver.Remove = OnRestartButtonClicked;
		m_mQuitBtnOnClick.Remove = OnCloseButtonClicked;
		moduleCtrl.CloseSubModule("modulePlayableCountCloudSettleDetail", isDestroyImm: true);
		m_exitAction = null;
		m_restartAction = null;
		m_closeAction = null;
		base.OnClose();
		pageClosedAction?.Invoke();
	}

	private void RegisterDetailModule(PagePlayableCommonSettleSuccessOptions pageOptions)
	{
		if (pageOptions.DetailType == EPlayableCommonSettleDetailType.CountCloud)
		{
			PlayableCommonSettleDetailUIOptions playableCommonSettleDetailUIOptions = ClassManager.Get<PlayableCommonSettleDetailUIOptions>();
			playableCommonSettleDetailUIOptions.Data = pageOptions.DetailData;
			moduleCtrl.OpenSubModule("modulePlayableCountCloudSettleDetail", typeof(ModulePlayableCountCloudSettleDetail), m_transCountCloud, playableCommonSettleDetailUIOptions);
		}
	}

	private void OnExitButtonClicked()
	{
		m_exitAction?.Invoke();
	}

	private void OnRestartButtonClicked()
	{
		m_restartAction?.Invoke();
	}

	private void OnCloseButtonClicked()
	{
		m_closeAction?.Invoke();
	}
}
