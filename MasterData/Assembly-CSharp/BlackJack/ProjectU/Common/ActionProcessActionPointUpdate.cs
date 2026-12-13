using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActionPointUpdate : ActionProcess
{
	public int m_actionPoint;

	public ActionProcessActionPointUpdate(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ActionPointUpdate;
	}
}
