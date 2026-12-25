using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPutCardIntoLib : ActionProcess
{
	public ControllerId m_controllerId;

	public List<BattleSouShenCard> m_cards = new List<BattleSouShenCard>();

	public ActionProcessPutCardIntoLib(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_PutCardIntoLib;
	}
}
