using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActorAnimationEnd : ActionProcess
{
	public int m_actorId;

	public int m_animationId;

	public ActionProcessActorAnimationEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ActorAnimationEnd;
	}
}
