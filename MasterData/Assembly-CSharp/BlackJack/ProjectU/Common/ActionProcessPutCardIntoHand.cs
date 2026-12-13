using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPutCardIntoHand : ActionProcess
{
	public BattleSouShenCard m_card;

	public ControllerId m_controllerId;

	public SouShenCardSrcType m_src;

	public ActionProcessPutCardIntoHand(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PutCardIntoHand;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, instanceId:{m_card._0024sLA()}, cardId:{m_card._0024rLA()} src:{m_src}";
	}
}
