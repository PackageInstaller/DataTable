using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public interface IBFItemMissionUIController
{
	void SetInfo(ConfigDataBackFlowActivity p1, ActivityParam p2, Action<ConfigDataBackFlowActivity, ActivityParam> p3);
}
