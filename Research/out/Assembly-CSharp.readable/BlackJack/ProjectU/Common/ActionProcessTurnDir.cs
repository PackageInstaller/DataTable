using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessTurnDir : ActionProcess
{
	public Grid2D m_grid;

	public bool m_isNeedTurnDirAnimation = true;

	public int m_duration;

	public bool m_immediatelyEnd;

	public ActionProcessTurnDir(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_TurnDir;
	}
}
