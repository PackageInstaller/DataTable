using Azur.Gameplay;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

[CSPage("PageSkyBattleFailure")]
public class PageSkyBattleFailure : PageFailureSettlement
{
	protected override int m_configId => 10001;

	protected override bool m_showJumpParent => false;

	protected override bool m_showExitBtn => true;

	protected override bool m_showRestartBtn => true;

	protected override void InitPage()
	{
		base.InitPage();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		SwitchLockState("PageSkyBattleFailure", isShow: true);
	}

	protected override void OnClickRestart()
	{
		AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnFlightChaseFailUiRestartClick);
		SetCloseUI();
		UIManager.Close(name);
	}

	protected override void OnClickExit()
	{
		AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnFlightChaseFailUiRestartClick);
		SetCloseUI();
		UIManager.Close(name);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnFlightChaseFailUiClose);
		SwitchLockState("PageSkyBattleFailure", isShow: false);
	}
}
