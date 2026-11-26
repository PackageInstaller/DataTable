using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class moduleGiftListParams : UIOptions
{
	public int itemType;

	public int itemSubType;

	public override void OnReset()
	{
		base.OnReset();
		itemType = 0;
		itemSubType = 0;
	}
}
