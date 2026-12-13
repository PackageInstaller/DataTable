using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetIsSrcActor : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024xh;

	public ActorBufActiveCondTargetIsSrcActor(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024xh = _1.CondParam1;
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
		bool flag = _1._0024al() == actorSkillBase._0024boC();
		if (actorSkillBase._0024ZeA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024ZeA().First() : actorSkillBase._0024boC());
		if (battleActorBase != null)
		{
			if (_0024xh == 1)
			{
				return battleActorBase == _1._0024bl();
			}
			if (_0024xh == 0)
			{
				return battleActorBase != _1._0024bl();
			}
		}
		return false;
	}
}
