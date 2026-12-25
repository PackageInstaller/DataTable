using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActorAnimationEnd : ActionProcess
{
	public int m_actorId;

	public int m_animationId;

	public ActionProcessActorAnimationEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ActorAnimationEnd;
	}
}
