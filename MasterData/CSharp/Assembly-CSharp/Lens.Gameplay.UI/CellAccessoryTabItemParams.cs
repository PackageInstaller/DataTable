using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAccessoryTabItemParams : UIOptions
{
	public int index;

	public int tabId;

	public override void OnReset()
	{
		base.OnReset();
		index = 0;
		tabId = 0;
	}
}
