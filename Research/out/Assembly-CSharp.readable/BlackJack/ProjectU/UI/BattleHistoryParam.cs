using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryParam
{
	public BattleType battleType;

	public int battleSceneId;

	public List<PassLevelRecordSummaryInfo> recordSummaryInfos;

	public List<int> m_myTeamCharIds;
}
