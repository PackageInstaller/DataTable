using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeMoraleBar : ActionProcess
{
	public int m_moralConfId;

	public int m_value;

	public ActionProcessChangeMoraleBar(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ChangeMoraleBar;
	}
}
