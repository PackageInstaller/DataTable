using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleBossAreaEnterOptions : UIModuleOptions
{
	public int monsterId;

	public override void OnReset()
	{
		base.OnReset();
		monsterId = 0;
	}
}
