using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageGameActRedungeonDetailParams : UIOptions
{
	public int levelId;

	public override void OnReset()
	{
		levelId = 0;
	}
}
