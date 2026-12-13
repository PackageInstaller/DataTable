using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackSkillSign : ActorBufActiveCondWithActionCtx
{
	private readonly ActorSign _0024rg;

	public ActorBufActiveCondAttackSkillSign(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024rg = (ActorSign)_1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		return actorSkillBase._0024kCA() == _0024rg;
	}
}
