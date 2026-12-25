using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessHandCardRemove : ActionProcess
{
	public List<BattleSouShenCard> m_cards = new List<BattleSouShenCard>();

	public ControllerId m_controllerId;

	public SouShenCardRemoveSrcType m_srcType;

	public ActionProcessHandCardRemove(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_HandCardRemove;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, controllerId:{m_controllerId} srcType:{m_srcType}";
	}
}
