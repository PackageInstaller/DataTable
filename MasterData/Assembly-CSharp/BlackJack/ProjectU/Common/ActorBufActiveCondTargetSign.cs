using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetSign : ActorBufActiveCondWithActionCtx
{
	private readonly ActorSign _0024yh;

	public ActorBufActiveCondTargetSign(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024yh = (ActorSign)_1.CondParam1;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase actorSkillBase = _1._0024el();
		if (actorSkillBase == null)
		{
			return false;
		}
		bool flag = _1._0024al() == actorSkillBase._0024ysC();
		if (flag && actorSkillBase._0024XeA().Count == 0)
		{
			return false;
		}
		return (flag ? actorSkillBase._0024XeA().First()._0024cFC() : actorSkillBase._0024HCA()) == _0024yh;
	}
}
