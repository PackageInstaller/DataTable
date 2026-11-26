using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageHomeExchangeOption : UIOptions
{
	public PageHomeExchangeSellAndOrderContent ContentPage;

	public override void OnReset()
	{
		base.OnReset();
		ContentPage = null;
	}
}
