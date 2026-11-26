using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageMainCityOptions : UIOptions
{
	public bool delayOpen;

	public override void OnReset()
	{
		base.OnReset();
		delayOpen = false;
	}
}
