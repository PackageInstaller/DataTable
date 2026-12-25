using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillTargetsContainsEthnic : ActorBufActiveCondWithActionCtx
{
	private readonly EthnicType _0024Pg;

	public ActorBufActiveCondActiveSkillTargetsContainsEthnic(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Pg = (EthnicType)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		return _0024tj().ActiveSkill?._0024cEA().Exists((BattleActorBase battleActorBase) => battleActorBase._0024ygC() == _0024Pg) ?? false;
	}
}
