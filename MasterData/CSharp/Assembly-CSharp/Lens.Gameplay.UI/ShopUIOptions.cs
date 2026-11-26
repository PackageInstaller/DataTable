using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ShopUIOptions : UIOptions
{
	public int mainTabId = -1;

	public int sumTabId = -1;

	public ShopUIOptions Init(int mainTabId, int sumTabId = -1)
	{
		this.mainTabId = mainTabId;
		this.sumTabId = sumTabId;
		return this;
	}

	public override void OnReset()
	{
		base.OnReset();
		mainTabId = -1;
		sumTabId = -1;
	}
}
