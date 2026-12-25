using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessRiderShiChange : ActionProcess
{
	public int m_actorId;

	public int m_riderShiChangeValue;

	public int m_riderShiTotalValue;

	public ActionProcessRiderShiChange(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_RiderShiChange;
	}
}
