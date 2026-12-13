using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeMoveSpeedRate : ActionProcess
{
	public int m_actorId;

	public int m_rate;

	public ActionProcessChangeMoveSpeedRate(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ChangeMoveSpeedRate;
	}
}
