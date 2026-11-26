using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageBagOptions : UIOptions
{
	public int jumpType;

	public override void OnReset()
	{
		base.OnReset();
		jumpType = 0;
	}
}
