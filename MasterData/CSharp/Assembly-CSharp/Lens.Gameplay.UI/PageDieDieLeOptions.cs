using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageDieDieLeOptions : UIOptions
{
	public bool isActiveJenga;

	public int previousHighestScore;

	public int copperScore;

	public int silverScore;

	public int goldScore;

	public bool showRewardBox = true;

	public override void OnReset()
	{
		base.OnReset();
		isActiveJenga = false;
		previousHighestScore = 0;
		copperScore = 0;
		silverScore = 0;
		goldScore = 0;
		showRewardBox = true;
	}
}
