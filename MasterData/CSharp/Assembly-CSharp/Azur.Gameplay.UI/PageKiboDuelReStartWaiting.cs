using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.UI;

[CSPage("PageKiboDuelReStartWaiting")]
public class PageKiboDuelReStartWaiting : PageKiboDuelInviteWaiting
{
	public int showMode => m_showMode;

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	protected override void OnClick_CancelInvite()
	{
		StoreManager.GetStore<KiboArenaStore>().ReqKiboArenaPvpReStart(2);
		UIManager.Close(name);
	}

	protected override void OnClick_Accept()
	{
		if (AzurWorld.KiboDuelSystemMgr.CheckValidArenaFormationAndTip())
		{
			StoreManager.GetStore<KiboArenaStore>().ReqKiboArenaPvpReStart(1);
			UIManager.Close(name);
		}
	}
}
