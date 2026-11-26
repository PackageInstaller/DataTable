using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ExchangeTagInfoParams : UIModuleOptions
{
	public int tagId;

	public override void OnReset()
	{
		tagId = 0;
	}
}
