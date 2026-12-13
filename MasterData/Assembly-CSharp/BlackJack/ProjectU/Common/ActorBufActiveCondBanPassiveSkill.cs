using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBanPassiveSkill : ActorBufActiveCondBase
{
	public ActorBufActiveCondBanPassiveSkill(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (_1._0024al()._0024FcC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			return true;
		}
		return false;
	}
}
