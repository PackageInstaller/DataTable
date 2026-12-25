using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetClique : ActorBufActiveCondWithActionCtx
{
	private readonly CliqueType _0024uh;

	public ActorBufActiveCondTargetClique(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024uh = (CliqueType)p1.CondParam1;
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
		if (actorSkillBase._0024cEA().Count == 0)
		{
			return false;
		}
		return ((p1._0024al() == actorSkillBase._0024WtC()) ? actorSkillBase._0024cEA().First() : actorSkillBase._0024WtC())?._0024YgC().Contains(_0024uh) ?? false;
	}
}
