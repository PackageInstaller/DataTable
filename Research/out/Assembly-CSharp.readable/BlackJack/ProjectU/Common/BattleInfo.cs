using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleInfo
{
	public BattleProcessInfo m_battleProcessInfo = new BattleProcessInfo();

	public List<int> m_completedAchievementIds = new List<int>();

	public List<int> m_gainedTreasureBoxIds = new List<int>();

	public Dictionary<BattleFormationArchiveType, BattleFormationArchiveInfo> m_archType2Info = new Dictionary<BattleFormationArchiveType, BattleFormationArchiveInfo>();

	public Dictionary<BattleType, BattleBeginInfo> m_battleType2BeginInfo = new Dictionary<BattleType, BattleBeginInfo>();

	public ulong GameSessionId;
}
