using Azur.Gameplay;

namespace Lens.Gameplay.UI;

[CSPage("PageFailurePlayable")]
public class PageFailurePlayable : PageFailureSettlement
{
	private PageFailurePlayableParams m_params;

	protected override int m_configId => 100001;

	protected override bool m_showRestartBtn => true;

	protected override bool m_showJumpParent => false;

	protected override void InitPage()
	{
		base.InitPage();
		if (options is PageFailurePlayableParams pageFailurePlayableParams)
		{
			m_params = pageFailurePlayableParams;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	protected override void OnClickRestart()
	{
		SetCloseUI();
		m_params.OnResetButtonClicked();
	}
}
