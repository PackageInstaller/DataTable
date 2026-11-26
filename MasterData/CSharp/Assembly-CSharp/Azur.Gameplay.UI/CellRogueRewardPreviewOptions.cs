using Azur.Gameplay.Rogue;

namespace Azur.Gameplay.UI;

public class CellRogueRewardPreviewOptions : UIModuleOptions
{
	public RogueReviewRewardData rewardData;

	public override void OnReset()
	{
		base.OnReset();
		rewardData = null;
	}
}
