using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageRogueInsideElement : UIOptions
{
	public int nowConent;

	public int maxConent;

	public int img_Element;

	public override void OnReset()
	{
		base.OnReset();
		nowConent = 0;
		maxConent = 0;
		img_Element = 0;
	}
}
