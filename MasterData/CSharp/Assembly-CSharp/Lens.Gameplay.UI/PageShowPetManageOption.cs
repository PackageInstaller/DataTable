using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageShowPetManageOption : UIOptions
{
	public uint BuildingGuid;

	public override void OnReset()
	{
		base.OnReset();
		BuildingGuid = 0u;
	}
}
