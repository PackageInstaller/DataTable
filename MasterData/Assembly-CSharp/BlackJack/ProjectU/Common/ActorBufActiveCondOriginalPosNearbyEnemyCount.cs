using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondOriginalPosNearbyEnemyCount : ActorBufActiveCondNearbyEnemyCount
{
	public ActorBufActiveCondOriginalPosNearbyEnemyCount(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		int num = _1._0024al()._0024YFC(m_range);
		return PropertyCompare._0024mf(m_operator, num, m_condCount);
	}
}
