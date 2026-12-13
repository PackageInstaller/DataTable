using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetClique : ActorBufActiveCondWithActionCtx
{
	private readonly CliqueType _0024uh;

	public ActorBufActiveCondTargetClique(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024uh = (CliqueType)_1.CondParam1;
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
		if (actorSkillBase._0024ZeA().Count == 0)
		{
			return false;
		}
		return ((_1._0024al() == actorSkillBase._0024boC()) ? actorSkillBase._0024ZeA().First() : actorSkillBase._0024boC())?._0024hbC().Contains(_0024uh) ?? false;
	}
}
