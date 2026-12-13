using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureOverTimeUIController : UIControllerBase
{
	public Action ActionOnClose;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.onClick.AddListener(OnCloseButtonClick);
		ResetView();
	}

	public override void Clear()
	{
		m_closeButton.onClick.RemoveListener(OnCloseButtonClick);
		ActionOnClose = null;
		base.Clear();
	}

	internal void ResetView()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	internal void SetInputEnabled(bool _1)
	{
		m_closeButton.interactable = _1;
	}

	internal UIProcess CreateUIProcess(bool _1)
	{
		if (_1)
		{
			gameObject.SetActiveSafely(_1: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainState, _1 ? "Show" : "Close", false, true));
	}

	private void OnCloseButtonClick()
	{
		ActionOnClose?.Invoke();
	}
}
