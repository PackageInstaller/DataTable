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
		gameObject.SetActiveSafely(p2: false);
	}

	internal void SetInputEnabled(bool p1)
	{
		m_closeButton.interactable = p1;
	}

	internal UIProcess CreateUIProcess(bool p1)
	{
		if (p1)
		{
			gameObject.SetActiveSafely(p2: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	private void OnCloseButtonClick()
	{
		ActionOnClose?.Invoke();
	}
}
