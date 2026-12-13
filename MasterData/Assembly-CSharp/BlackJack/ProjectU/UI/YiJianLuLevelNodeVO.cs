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

	public YiJianLuLevelNodeVO(ConfigDataSwordCompetitionPointInfo _1, int _1)
	{
		LevelInfo = _1;
		Group = _1.GetNodeGroup();
		Location = _1.GetNodeLocation();
		Index = _1;
	}
}
