using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillCastDistanceCenter : ActorBufActiveCondActiveSkillCastDistance
{
	public ActorBufActiveCondActiveSkillCastDistanceCenter(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override int _0024ClC(BattleGrid p1, BattleGrid p2)
	{
		return p2._0024DH()._0024cf(p1._0024DH());
	}
}
