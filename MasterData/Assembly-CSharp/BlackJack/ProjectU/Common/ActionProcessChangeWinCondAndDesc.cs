using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeWinCondAndDesc : ActionProcess
{
	public BattleCamp m_battleCamp;

	public ConfigDataWinCondAndDesc m_winCondAndDesc;

	public ActionProcessChangeWinCondAndDesc(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ChangeWinCondAndDesc;
	}
}
