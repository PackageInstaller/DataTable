using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMorphAnimation : ActionProcess
{
	public int m_actorId;

	public int m_fadeTime;

	public string m_res;

	public ActionProcessMorphAnimation(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_MorphAnimation;
	}
}
