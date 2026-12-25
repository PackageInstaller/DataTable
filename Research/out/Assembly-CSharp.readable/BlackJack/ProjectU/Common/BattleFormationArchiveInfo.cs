using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleFormationArchiveInfo
{
	public BattleFormationArchiveType m_archiveType;

	public List<int> m_formationCharIds = new List<int>();

	public List<int> m_forceActionOrderCharIds = new List<int>();

	public int m_battleAssistId;

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> m_reforceItems = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();

	public static readonly BattleFormationArchiveInfo Empty = new BattleFormationArchiveInfo();
}
