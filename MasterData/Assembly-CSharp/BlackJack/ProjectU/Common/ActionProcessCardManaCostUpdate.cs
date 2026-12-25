using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCardManaCostUpdate : ActionProcess
{
	public ControllerId m_controllerId;

	public BattleSouShenCard m_card;

	public int m_cost;

	public ActionProcessCardManaCostUpdate(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CardManaCostUpdate;
	}
}
