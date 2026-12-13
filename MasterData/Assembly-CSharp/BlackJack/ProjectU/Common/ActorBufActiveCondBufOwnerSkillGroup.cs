using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufOwnerSkillGroup : ActorBufActiveCondBase
{
	private readonly SkillGroup _0024Xg;

	public ActorBufActiveCondBufOwnerSkillGroup(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Xg = (SkillGroup)_1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		if (!battleActorChar._0024kBC())
		{
			return false;
		}
		return battleActorChar._0024lBC()?._0024SCA(_0024Xg) ?? false;
	}
}
