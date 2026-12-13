using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetDeadStateAndKillByMe : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondTargetDeadStateAndKillByMe(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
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
		bool flag = _1._0024al() == actorSkillBase._0024boC();
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (flag)
		{
			list = actorSkillBase._0024ZeA();
		}
		else
		{
			list.Add(actorSkillBase._0024boC());
		}
		foreach (BattleActorBase item in list)
		{
			if (item._0024QbC() && (item._0024Ji() == _1._0024al() || item._0024ki() == _1._0024al()))
			{
				return true;
			}
		}
		return false;
	}
}
