using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class BeginnerGuideParam : UIOptions
{
	public int subGuideId;

	public bool showTopBarBackButton;

	public override void OnReset()
	{
		subGuideId = -1;
		showTopBarBackButton = false;
		base.OnReset();
	}
}
