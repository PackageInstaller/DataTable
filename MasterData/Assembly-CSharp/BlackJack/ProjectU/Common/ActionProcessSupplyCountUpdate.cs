using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSupplyCountUpdate : ActionProcess
{
	public int m_supplyCount;

	public ActionProcessSupplyCountUpdate(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SupplyCountUpdate;
	}
}
