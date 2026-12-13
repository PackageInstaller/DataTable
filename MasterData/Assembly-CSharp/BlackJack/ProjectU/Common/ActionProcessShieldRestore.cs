using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShieldRestore : ActionProcess
{
	public ActionProcessShieldRestore(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ShieldRestore;
	}
}
