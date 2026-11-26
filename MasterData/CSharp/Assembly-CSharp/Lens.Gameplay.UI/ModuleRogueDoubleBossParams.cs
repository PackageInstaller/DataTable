using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleRogueDoubleBossParams : UIModuleOptions
{
	public int bossId1;

	public int bossId2;

	public int maxLevel;

	public override void OnReset()
	{
		base.OnReset();
		bossId1 = 0;
		bossId2 = 0;
		maxLevel = 0;
	}
}
