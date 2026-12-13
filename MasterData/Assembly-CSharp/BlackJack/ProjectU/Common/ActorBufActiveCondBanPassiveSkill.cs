using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBanPassiveSkill : ActorBufActiveCondBase
{
	public ActorBufActiveCondBanPassiveSkill(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1._0024al()._0024bGC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			return true;
		}
		return false;
	}
}
