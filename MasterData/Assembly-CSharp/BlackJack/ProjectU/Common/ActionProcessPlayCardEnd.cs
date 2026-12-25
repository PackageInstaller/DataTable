using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlayCardEnd : ActionProcess
{
	public ControllerId m_controllerId;

	public BattleSouShenCard m_card;

	public ActionProcessPlayCardEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_PlayCardEnd;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, instanceId:{m_card._0024imA()}, cardId:{m_card._0024hmA()}";
	}
}
