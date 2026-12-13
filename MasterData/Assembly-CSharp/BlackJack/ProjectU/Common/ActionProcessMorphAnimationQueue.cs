using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMorphAnimationQueue : ActionProcess
{
	public int m_actorId;

	public string m_eventStr;

	public ActionProcessMorphAnimationQueue(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_MorphAnimationQueue;
	}
}
