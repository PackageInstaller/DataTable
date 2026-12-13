using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetDeadState : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondTargetDeadState(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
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
		if (actorSkillBase._0024XeA().Count == 0)
		{
			return false;
		}
		bool flag = _1._0024al() == actorSkillBase._0024ysC();
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (flag)
		{
			list = actorSkillBase._0024XeA();
		}
		else
		{
			list.Add(actorSkillBase._0024ysC());
		}
		foreach (BattleActorBase item in list)
		{
			if (item._0024MFC())
			{
				return true;
			}
		}
		return false;
	}
}
