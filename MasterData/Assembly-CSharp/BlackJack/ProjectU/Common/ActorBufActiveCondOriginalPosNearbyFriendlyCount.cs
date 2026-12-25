using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondOriginalPosNearbyFriendlyCount : ActorBufActiveCondNearbyFriendlyCount
{
	public ActorBufActiveCondOriginalPosNearbyFriendlyCount(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		int p2 = p1._0024al()._0024TGC(m_range);
		return PropertyCompare._0024mf(m_operator, p2, m_condCount);
	}
}
