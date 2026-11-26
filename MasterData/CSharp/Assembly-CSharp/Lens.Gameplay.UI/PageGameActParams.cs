using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageGameActParams : UIOptions
{
	public int initEventId;

	public override void OnReset()
	{
		initEventId = 0;
	}
}
