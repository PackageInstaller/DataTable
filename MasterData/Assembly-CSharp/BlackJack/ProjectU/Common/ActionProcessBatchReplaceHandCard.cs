using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBatchReplaceHandCard : ActionProcess
{
	public ControllerId m_controllerId;

	public List<BattleSouShenCard> m_removedCards = new List<BattleSouShenCard>();

	public List<BattleSouShenCard> m_addedCards = new List<BattleSouShenCard>();

	public ActionProcessBatchReplaceHandCard(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BatchReplaceHandCard;
	}
}
