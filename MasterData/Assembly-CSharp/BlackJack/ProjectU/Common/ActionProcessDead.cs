using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessDead : ActionProcess
{
	public DeadType m_deadType;

	public bool m_finalDead;

	public int m_killerActorId;

	public int m_killEffectId;

	public ActionProcessDead(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Dead;
	}
}
