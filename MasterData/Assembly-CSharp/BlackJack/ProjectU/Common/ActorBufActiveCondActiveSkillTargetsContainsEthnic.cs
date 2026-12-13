using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillTargetsContainsEthnic : ActorBufActiveCondWithActionCtx
{
	private readonly EthnicType _0024Pg;

	public ActorBufActiveCondActiveSkillTargetsContainsEthnic(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Pg = (EthnicType)_1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		return _0024tj().ActiveSkill?._0024ZeA().Exists((BattleActorBase battleActorBase) => battleActorBase._0024GbC() == _0024Pg) ?? false;
	}
}
