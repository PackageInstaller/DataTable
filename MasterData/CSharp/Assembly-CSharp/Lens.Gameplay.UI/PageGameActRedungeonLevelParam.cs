using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageGameActRedungeonLevelParam : UIOptions
{
	public int levelId = -1;

	public bool isRestorePageAct;

	public override void OnReset()
	{
		base.OnReset();
		levelId = -1;
		isRestorePageAct = false;
	}
}
