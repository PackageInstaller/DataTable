using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessScreenEffect : ActionProcess
{
	public int m_effectId;

	public bool m_isLoop;

	public ActionProcessScreenEffect(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ScreenEffect;
	}
}
