using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillCastDistanceCenter : ActorBufActiveCondActiveSkillCastDistance
{
	public ActorBufActiveCondActiveSkillCastDistanceCenter(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override int _0024fkC(BattleGrid _1, BattleGrid _1)
	{
		return _1._0024DH()._0024cf(_1._0024DH());
	}
}
