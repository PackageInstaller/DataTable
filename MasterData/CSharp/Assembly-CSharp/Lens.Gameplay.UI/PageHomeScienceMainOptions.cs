using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageHomeScienceMainOptions : UIOptions
{
	public int selectType;

	public int selectTreeId;

	public int productId;

	public bool isTopLayer;

	public bool isFromEnterPage;

	public override void OnReset()
	{
		base.OnReset();
		selectType = 0;
		selectTreeId = 0;
		productId = 0;
		isTopLayer = false;
		isFromEnterPage = false;
	}
}
