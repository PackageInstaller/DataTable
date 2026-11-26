using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAreaLevelUpgradeParams : UIOptions
{
	public int areaType;

	public int fromLv;

	public int toLv;

	public override void OnReset()
	{
		base.OnReset();
		areaType = 0;
		fromLv = 0;
		toLv = 0;
	}
}
