using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureDungeon")]
public class PageFailureDungeon : PageFailureSettlement
{
	protected override int m_configId => 60001;

	protected override bool m_showExitBtn => true;

	protected override bool m_showRestartBtn => true;

	protected override Vector2 m_btnOffset => new Vector2(-0.94f, 0f);

	protected override float m_btnSpacing => -4.3f;

	protected override void InitPage()
	{
		base.InitPage();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	protected override void OnClickExit()
	{
		SetCloseUI();
		UIManager.Close(name);
	}

	protected override void OnClickRestart()
	{
		SetCloseUI();
		UIManager.Close(name);
	}
}
