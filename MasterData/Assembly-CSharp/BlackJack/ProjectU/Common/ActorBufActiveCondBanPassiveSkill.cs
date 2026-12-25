using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBanPassiveSkill : ActorBufActiveCondBase
{
	public ActorBufActiveCondBanPassiveSkill(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1._0024al()._0024xhC(FightLogicFlag.FightLogicFlag_BanPassiveSkill))
		{
			return true;
		}
		return false;
	}
}
