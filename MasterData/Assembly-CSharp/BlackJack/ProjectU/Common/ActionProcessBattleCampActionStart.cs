using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBattleCampActionStart : ActionProcess
{
	public BattleCamp m_battleCamp;

	public ActionProcessBattleCampActionStart(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BattleCampActionStart;
	}
}
