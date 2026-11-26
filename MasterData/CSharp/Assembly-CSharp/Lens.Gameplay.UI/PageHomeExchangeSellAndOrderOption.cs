using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageHomeExchangeSellAndOrderOption : UIOptions
{
	public PageHomeExchangeSellAndOrderContent.PageType pageType;

	public override void OnReset()
	{
		base.OnReset();
		pageType = PageHomeExchangeSellAndOrderContent.PageType.Exchange;
	}
}
