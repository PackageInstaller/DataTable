using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPutCardIntoLib : ActionProcess
{
	public ControllerId m_controllerId;

	public List<BattleSouShenCard> m_cards = new List<BattleSouShenCard>();

	public ActionProcessPutCardIntoLib(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PutCardIntoLib;
	}
}
