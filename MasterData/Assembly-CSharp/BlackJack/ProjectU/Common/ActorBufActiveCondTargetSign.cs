using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetSign : ActorBufActiveCondWithActionCtx
{
	private readonly ActorSign _0024Yh;

	public ActorBufActiveCondTargetSign(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Yh = (ActorSign)p1.CondParam1;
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
		bool flag = p1._0024al() == actorSkillBase._0024WtC();
		if (flag && actorSkillBase._0024cEA().Count == 0)
		{
			return false;
		}
		return (flag ? actorSkillBase._0024cEA().First()._0024XgC() : actorSkillBase._0024MCA()) == _0024Yh;
	}
}
