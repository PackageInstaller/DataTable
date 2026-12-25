using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public interface ITurnTableTimelineUIController
{
	bool isPlaying { get; }

	void GetReward(List<BagItem> p1, ConfigDataFateTurntableRewardInfo p2, Action p3 = null);

	void AnimationEnd();
}
