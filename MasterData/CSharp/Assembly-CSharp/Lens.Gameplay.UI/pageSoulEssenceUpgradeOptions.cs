using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageSoulEssenceUpgradeOptions : UIOptions
{
	public int soulEssenceGuid;

	public string jumpMode;

	public bool isBlockJump;

	public override void OnReset()
	{
		base.OnReset();
		soulEssenceGuid = 0;
		jumpMode = string.Empty;
		isBlockJump = false;
	}
}
