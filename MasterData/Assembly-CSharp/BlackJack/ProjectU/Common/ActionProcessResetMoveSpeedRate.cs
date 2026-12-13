using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResetMoveSpeedRate : ActionProcess
{
	public int m_actorId;

	public ActionProcessResetMoveSpeedRate(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ResetMoveSpeedRate;
	}
}
