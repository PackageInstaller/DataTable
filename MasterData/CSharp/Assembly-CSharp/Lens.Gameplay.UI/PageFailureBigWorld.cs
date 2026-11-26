using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

[CSPage("PageFailureBigWorld")]
public class PageFailureBigWorld : PageFailureSettlement
{
	protected override int m_configId => 10001;

	protected override bool m_showReviveBtn => true;

	protected override void InitPage()
	{
		base.InitPage();
		AudioManager.Play("Play_SFX_System_Dungeon_Info_Loose");
		SwitchLockState("PageFailureBigWorld", isShow: true);
	}

	public override void OnClose()
	{
		base.OnClose();
		SwitchLockState("PageFailureBigWorld", isShow: false);
	}

	protected override void OnClickRevive()
	{
		SetCloseUI();
		UIManager.Close(name);
		AzurWorld.playerMgr.myPlayerUnitAdapter.RevivePlayerUnit();
	}
}
