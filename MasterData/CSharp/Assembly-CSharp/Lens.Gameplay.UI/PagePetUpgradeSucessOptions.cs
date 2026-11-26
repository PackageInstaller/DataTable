using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PagePetUpgradeSucessOptions : UIOptions
{
	public ulong petGuid;

	public override void OnReset()
	{
		base.OnReset();
		petGuid = 0uL;
	}
}
