using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageScenarioEndlessInfoOption : UIOptions
{
	public int saveId;

	public bool returnToActivityMainOnClose = true;

	public override void OnReset()
	{
		base.OnReset();
		saveId = 0;
		returnToActivityMainOnClose = true;
	}
}
