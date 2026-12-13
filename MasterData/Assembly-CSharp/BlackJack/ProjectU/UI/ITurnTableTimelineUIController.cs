using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public interface ITurnTableTimelineUIController
{
	bool isPlaying { get; }

	void GetReward(List<BagItem> _1, ConfigDataFateTurntableRewardInfo _1, Action _1 = null);

	void AnimationEnd();
}
