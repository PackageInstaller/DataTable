using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPassiveMove : ActionProcess
{
	public Grid2D m_location;

	public bool m_isFront;

	public bool m_hideInMoveProcess;

	public ActionProcessPassiveMove(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PassiveMove;
	}
}
