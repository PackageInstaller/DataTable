using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageMapCutin")]
public class PageMapCutin : Page
{
	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		UIManager.Close("pageBigMap", null, () =>
		{
			UIManager.Open("pageBigMap", options, (bool _) =>
			{
				UIManager.Close("pageMapCutin");
			});
		});
	}
}
