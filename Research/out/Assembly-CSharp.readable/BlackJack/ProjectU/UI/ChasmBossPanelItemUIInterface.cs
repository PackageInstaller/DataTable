using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public interface ChasmBossPanelItemUIInterface
{
	void UpdateNode(ConfigDataChasmNodeInfo p1, Action<ConfigDataChasmNodeInfo> p2);
}
