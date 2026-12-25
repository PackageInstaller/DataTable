using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBlockBar : ActionProcess
{
	public ActionProcessBlockBar(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BlockBar;
	}

	public override bool _0024mhd()
	{
		return false;
	}
}
