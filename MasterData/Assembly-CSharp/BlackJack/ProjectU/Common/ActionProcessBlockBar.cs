using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBlockBar : ActionProcess
{
	public ActionProcessBlockBar(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BlockBar;
	}

	public override bool _0024iBd()
	{
		return false;
	}
}
