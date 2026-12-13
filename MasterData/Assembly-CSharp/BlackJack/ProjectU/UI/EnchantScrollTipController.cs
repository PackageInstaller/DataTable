using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantScrollTipController : UIControllerBase
{
	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}
}
