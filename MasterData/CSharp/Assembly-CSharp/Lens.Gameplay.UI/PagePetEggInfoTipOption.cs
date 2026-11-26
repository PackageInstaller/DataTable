using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PagePetEggInfoTipOption : UIOptions
{
	public int petEggId;

	public override void OnReset()
	{
		petEggId = 0;
	}
}
