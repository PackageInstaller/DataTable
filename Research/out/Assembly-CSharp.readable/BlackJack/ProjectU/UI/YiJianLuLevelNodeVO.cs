using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class YiJianLuLevelNodeVO
{
	public int Group { get; private set; }

	public int Location { get; private set; }

	public int Index { get; private set; }

	public ConfigDataSwordCompetitionPointInfo LevelInfo { get; private set; }

	public YiJianLuLevelNodeVO(ConfigDataSwordCompetitionPointInfo p1, int p2)
	{
		LevelInfo = p1;
		Group = p1.GetNodeGroup();
		Location = p1.GetNodeLocation();
		Index = p2;
	}
}
