using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeMoralePoint : ActionProcess
{
	public int m_oldValue;

	public int m_newValue;

	public int m_delta;

	public ActionProcessChangeMoralePoint(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ChangeMoralePoint;
	}
}
