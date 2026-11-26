using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableSegmentRewardsUIOptions : UIModuleOptions
{
	public PlayableSegmentRewardsCommand command;

	public new ESegmentRewardsMode mode;

	public int maxCount;

	public List<int> chestCounts;

	public int currentCount;

	public override void OnReset()
	{
		base.OnReset();
		command = PlayableSegmentRewardsCommand.None;
		mode = ESegmentRewardsMode.Normal;
		maxCount = 0;
		chestCounts = null;
		currentCount = 0;
	}
}
