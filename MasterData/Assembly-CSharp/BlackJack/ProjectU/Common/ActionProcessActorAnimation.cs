using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActorAnimation : ActionProcess
{
	public int m_actorId;

	public int m_dramaBehaviorId;

	public string m_animationName;

	public int m_animationDuration;

	public int m_lifeTime;

	public float m_rootMotionRatio;

	public ActionProcessActorAnimation(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ActorAnimation;
	}
}
