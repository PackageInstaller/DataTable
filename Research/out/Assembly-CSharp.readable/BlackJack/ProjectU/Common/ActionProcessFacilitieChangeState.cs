using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFacilitieChangeState : ActionProcess
{
	public ActionProcessFacilitieChangeState(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_FacilitieChangeState;
	}
}
