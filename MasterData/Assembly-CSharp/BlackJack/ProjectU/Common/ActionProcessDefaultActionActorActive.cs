using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessDefaultActionActorActive : ActionProcess
{
	public BattleActorBase m_actor;

	public bool m_isForce;

	public ActionProcessDefaultActionActorActive(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_DefaultActionActorActive;
	}
}
