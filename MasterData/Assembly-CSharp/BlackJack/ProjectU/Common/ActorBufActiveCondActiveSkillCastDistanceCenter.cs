using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillCastDistanceCenter : ActorBufActiveCondActiveSkillCastDistance
{
	public ActorBufActiveCondActiveSkillCastDistanceCenter(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override int _0024IFC(BattleGrid _1, BattleGrid _1)
	{
		return _1._0024dH()._0024Bf(_1._0024dH());
	}
}
