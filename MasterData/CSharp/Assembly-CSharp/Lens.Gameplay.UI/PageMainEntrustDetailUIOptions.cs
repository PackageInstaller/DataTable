using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageMainEntrustDetailUIOptions : UIOptions
{
	public int MainEntrustId;

	public override void OnReset()
	{
		base.OnReset();
		MainEntrustId = 0;
	}
}
