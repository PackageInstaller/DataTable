using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNearbyEnemyCount : ActorBufActiveCondBase
{
	protected readonly int m_operator;

	protected readonly int m_range;

	protected readonly int m_condCount;

	public ActorBufActiveCondNearbyEnemyCount(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		m_range = _1.CondParam1;
		m_operator = _1.CondParam2;
		m_condCount = _1.CondParam3;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		int num = _1._0024al()._0024XFC(m_range);
		return PropertyCompare._0024mf(m_operator, num, m_condCount);
	}
}
