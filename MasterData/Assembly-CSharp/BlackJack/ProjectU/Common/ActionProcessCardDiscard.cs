using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCardDiscard : ActionProcess
{
	public int m_cardInstanceId;

	public int m_cardId;

	public ControllerId m_controllerId;

	public ActionProcessCardDiscard(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CardDiscard;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, instanceId:{m_cardInstanceId}, cardId:{m_cardId}";
	}
}
