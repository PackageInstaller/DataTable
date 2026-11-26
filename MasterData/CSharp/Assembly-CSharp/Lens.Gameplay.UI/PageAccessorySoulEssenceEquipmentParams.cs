using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageAccessorySoulEssenceEquipmentParams : UIOptions
{
	public bool isSoulEssence;

	public int accessoryType;

	public ulong heroGuid;

	public override void OnReset()
	{
		isSoulEssence = false;
		accessoryType = 0;
		heroGuid = 0uL;
	}
}
