using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCardDiscover : ActionProcess
{
	public ControllerId m_controllerId;

	public DiscoverTargetType m_targetType;

	public List<int> m_candidateCardIdList = new List<int>();

	public int m_selectCardId;

	public ActionProcessCardDiscover(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CardDiscover;
	}
}
