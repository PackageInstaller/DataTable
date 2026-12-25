using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActionPointUpdate : ActionProcess
{
	public int m_actionPoint;

	public ActionProcessActionPointUpdate(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ActionPointUpdate;
	}
}
