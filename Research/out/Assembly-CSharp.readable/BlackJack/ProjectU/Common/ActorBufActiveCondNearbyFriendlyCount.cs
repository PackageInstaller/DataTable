using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNearbyFriendlyCount : ActorBufActiveCondBase
{
	protected readonly int m_operator;

	protected readonly int m_range;

	protected readonly int m_condCount;

	public ActorBufActiveCondNearbyFriendlyCount(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		m_range = p1.CondParam1;
		m_operator = p1.CondParam2;
		m_condCount = p1.CondParam3;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		int p2 = p1._0024al()._0024SGC(m_range);
		return PropertyCompare._0024mf(m_operator, p2, m_condCount);
	}
}
