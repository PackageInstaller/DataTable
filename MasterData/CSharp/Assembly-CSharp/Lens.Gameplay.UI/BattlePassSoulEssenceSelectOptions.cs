using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class BattlePassSoulEssenceSelectOptions : UIOptions
{
	public int itemId;

	public override void OnReset()
	{
		base.OnReset();
		itemId = 0;
	}
}
