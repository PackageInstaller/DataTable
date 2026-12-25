using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPutHandCardIntoLib : ActionProcess
{
	public ControllerId m_controllerId;

	public List<int> m_cardInsIds = new List<int>();

	public ActionProcessPutHandCardIntoLib(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_PutHandCardIntoLib;
	}
}
