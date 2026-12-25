using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShieldRestore : ActionProcess
{
	public ActionProcessShieldRestore(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ShieldRestore;
	}
}
