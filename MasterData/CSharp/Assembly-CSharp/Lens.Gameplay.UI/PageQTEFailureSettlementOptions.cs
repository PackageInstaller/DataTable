using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageQTEFailureSettlementOptions : UIOptions
{
	public bool returnWorldOnly;

	public override void OnReset()
	{
		base.OnReset();
		returnWorldOnly = false;
	}
}
