using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondOriginalPosNearbyFriendlyCount : ActorBufActiveCondNearbyFriendlyCount
{
	public ActorBufActiveCondOriginalPosNearbyFriendlyCount(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		int num = _1._0024al()._0024yFC(m_range);
		return PropertyCompare._0024mf(m_operator, num, m_condCount);
	}
}
