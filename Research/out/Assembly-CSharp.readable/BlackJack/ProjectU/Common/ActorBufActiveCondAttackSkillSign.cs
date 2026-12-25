using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackSkillSign : ActorBufActiveCondWithActionCtx
{
	private readonly ActorSign _0024rg;

	public ActorBufActiveCondAttackSkillSign(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024rg = (ActorSign)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = p1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		return actorSkillBase._0024MCA() == _0024rg;
	}
}
