using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeMoraleBar : ActionProcess
{
	public int m_moralConfId;

	public int m_value;

	public ActionProcessChangeMoraleBar(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ChangeMoraleBar;
	}
}
