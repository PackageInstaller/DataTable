using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantScrollTipController : UIControllerBase
{
	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}
}
