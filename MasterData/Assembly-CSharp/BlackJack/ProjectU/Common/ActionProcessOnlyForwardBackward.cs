using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessOnlyForwardBackward : ActionProcess
{
	public int m_posX;

	public int m_posY;

	public ActionProcessOnlyForwardBackward(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_OnlyForwardBackward;
	}
}
