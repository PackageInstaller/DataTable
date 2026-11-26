using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleRogueSingleBossParams : UIModuleOptions
{
	public int bossId;

	public int maxLevel;

	public override void OnReset()
	{
		base.OnReset();
		bossId = 0;
		maxLevel = 0;
	}
}
