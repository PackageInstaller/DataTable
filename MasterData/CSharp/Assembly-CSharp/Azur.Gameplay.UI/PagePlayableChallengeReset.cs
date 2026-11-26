using Gameplay.Manager.UIManager;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayableChallengeReset")]
public class PagePlayableChallengeReset : Page
{
	private const string RESET_BTN = "ResetBtn";

	private const string CANCEL_BTN = "CancelBtn";

	private LButton m_ResetBtn;

	private LButton m_CancelBtn;

	private ChallengeOperateHandle m_ChallengeHandle;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ResetBtn = bind.GetComponent<LButton>("ResetBtn");
		m_CancelBtn = bind.GetComponent<LButton>("CancelBtn");
	}

	public override void OnPreOpen()
	{
		m_ChallengeHandle = AzurWorld.ChallengeMgr.GetCurrentViewData().Handle;
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		m_ChallengeHandle = default;
		base.OnClose();
	}

	public override void Created()
	{
		m_ResetBtn.onClick.RemoveListener(OnClickReset);
		m_ResetBtn.onClick.AddListener(OnClickReset);
		m_CancelBtn.onClick.RemoveListener(OnClickCancel);
		m_CancelBtn.onClick.AddListener(OnClickCancel);
	}

	private void OnClickReset()
	{
		m_ChallengeHandle.InvokeReset();
		UIManager.Close(UIPageName.pageChallengeReset);
	}

	private void OnClickCancel()
	{
		UIManager.Close(UIPageName.pageChallengeReset);
	}
}
