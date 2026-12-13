using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessImmune : ActionProcess
{
	public ProcessImmuneType m_immuneType;

	public ActionProcessImmune(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Immune;
	}
}
