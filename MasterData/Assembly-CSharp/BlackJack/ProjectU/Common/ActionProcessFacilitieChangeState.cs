using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFacilitieChangeState : ActionProcess
{
	public ActionProcessFacilitieChangeState(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_FacilitieChangeState;
	}
}
