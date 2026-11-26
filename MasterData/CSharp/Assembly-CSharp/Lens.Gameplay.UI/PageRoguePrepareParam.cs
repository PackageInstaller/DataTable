using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageRoguePrepareParam : UIOptions
{
	public int modeRogue;

	public override void OnReset()
	{
		base.OnReset();
		modeRogue = 1;
	}
}
