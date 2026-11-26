using Azur.Gameplay;

namespace Lens.Gameplay.UI;

[CSPage("PageMultipleChangeGuide")]
public class PageMultipleChangeGuide : PageMultipleChange
{
	public override void Created()
	{
		base.Created();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		StoreManager.GetStore<MultiPlayerCityStore>().ReqOpenPageMultipleChange();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}
}
