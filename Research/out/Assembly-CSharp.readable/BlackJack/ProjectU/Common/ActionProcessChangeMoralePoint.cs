using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeMoralePoint : ActionProcess
{
	public int m_oldValue;

	public int m_newValue;

	public int m_delta;

	public ActionProcessChangeMoralePoint(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ChangeMoralePoint;
	}
}
