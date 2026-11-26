using Azur.Gameplay.CommonSettle;
using Lens.Framework;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboLinkGameFailed")]
public class PageKiboLinkGameFailed : Page, IEscSystem, IUISystem
{
	private const string QUIT_BTN_ON_CLICK = "quitBtnOnClick";

	private const string RESTART_BTN_ON_CLICK = "restartBtnOnClick";

	private LButtonBinderWrap<UnityAction> m_quitBtnOnClick;

	private LButtonBinderWrap<UnityAction> m_restartBtnOnClick;

	private UnityAction m_failedAction;

	private UnityAction m_resetAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_quitBtnOnClick = new LButtonBinderWrap<UnityAction>("quitBtnOnClick", bind);
		m_restartBtnOnClick = new LButtonBinderWrap<UnityAction>("restartBtnOnClick", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnOpen()
	{
		UnregisterUIEvents();
		RegisterUIEvents();
		base.OnOpen();
	}

	public override void OnClose()
	{
		UnregisterUIEvents();
		base.OnClose();
	}

	public override void SetOptions(UIOptions newOptions)
	{
		if (newOptions is PlayableCommonSettleUIOptions playableCommonSettleUIOptions)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			base.SetOptions(newOptions);
			m_failedAction = playableCommonSettleUIOptions.FailAction;
			m_resetAction = playableCommonSettleUIOptions.ResetAction;
		}
	}

	public void OnEsc()
	{
		OnQuitButtonClick();
	}

	private void RegisterUIEvents()
	{
		m_restartBtnOnClick.Add = OnRestartButtonClick;
		m_quitBtnOnClick.Add = OnQuitButtonClick;
	}

	private void UnregisterUIEvents()
	{
		m_restartBtnOnClick.Remove = OnRestartButtonClick;
		m_quitBtnOnClick.Remove = OnQuitButtonClick;
	}

	private void OnRestartButtonClick()
	{
		m_resetAction?.Invoke();
		UIManager.Close(name);
	}

	private void OnQuitButtonClick()
	{
		m_failedAction?.Invoke();
		UIManager.Close(name);
	}
}
