using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSrcActorAlive : ActorBufActiveCondBase
{
	public ActorBufActiveCondSrcActorAlive(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024bl();
		if (battleActorChar != null)
		{
			if (m_conf.CondParam1 == 1)
			{
				return !battleActorChar._0024MFC();
			}
			return true;
		}
		return false;
	}
}
