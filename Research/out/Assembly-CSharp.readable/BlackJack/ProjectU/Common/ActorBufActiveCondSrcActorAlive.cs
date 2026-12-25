using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSrcActorAlive : ActorBufActiveCondBase
{
	public ActorBufActiveCondSrcActorAlive(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024bl();
		if (battleActorChar != null)
		{
			if (m_conf.CondParam1 == 1)
			{
				return !battleActorChar._0024iGC();
			}
			return true;
		}
		return false;
	}
}
