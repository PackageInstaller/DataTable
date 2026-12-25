using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessImmune : ActionProcess
{
	public ProcessImmuneType m_immuneType;

	public ActionProcessImmune(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Immune;
	}
}
