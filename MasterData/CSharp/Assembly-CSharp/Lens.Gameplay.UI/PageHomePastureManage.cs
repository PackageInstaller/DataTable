using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHomePastureManage")]
public class PageHomePastureManage : PagePetStationedManage
{
	private HomePetMgrOption _option = new HomePetMgrOption
	{
		OpenSource = HomePetMgrOpenSource.RANCH
	};

	public override HomePetMgrOption Option => _option;
}
