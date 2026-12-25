using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlayCard : ActionProcess
{
	public int m_cardInstanceId;

	public int m_cardId;

	public CardRecord m_record;

	public ControllerId m_controllerId;

	public ActionProcessPlayCard(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_PlayCard;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, instanceId:{m_cardInstanceId}, cardId:{m_cardId}";
	}
}
