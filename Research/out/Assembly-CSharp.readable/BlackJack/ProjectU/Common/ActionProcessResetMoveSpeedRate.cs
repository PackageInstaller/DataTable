using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResetMoveSpeedRate : ActionProcess
{
	public int m_actorId;

	public ActionProcessResetMoveSpeedRate(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ResetMoveSpeedRate;
	}
}
