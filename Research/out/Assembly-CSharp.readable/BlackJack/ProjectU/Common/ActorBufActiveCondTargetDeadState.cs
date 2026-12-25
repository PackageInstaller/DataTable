using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetDeadState : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondTargetDeadState(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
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
		bool flag = p1._0024al() == actorSkillBase._0024WtC();
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (flag)
		{
			list = actorSkillBase._0024cEA();
		}
		else
		{
			list.Add(actorSkillBase._0024WtC());
		}
		foreach (BattleActorBase item in list)
		{
			if (item._0024iGC())
			{
				return true;
			}
		}
		return false;
	}
}
