using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CommonTipBubbleTextParams : UIModuleOptions
{
	public string txtTitle;

	public string txtDesc;

	public int width = 650;

	public override void OnReset()
	{
		txtTitle = null;
		txtDesc = null;
		width = 650;
	}
}
