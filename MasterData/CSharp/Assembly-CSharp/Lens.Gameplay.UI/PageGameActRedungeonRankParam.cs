using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageGameActRedungeonRankParam : UIOptions
{
	public int levelId;

	public override void OnReset()
	{
		base.OnReset();
		levelId = 0;
	}
}
