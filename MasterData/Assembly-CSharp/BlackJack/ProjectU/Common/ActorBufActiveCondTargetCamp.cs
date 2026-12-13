using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetCamp : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024th;

	public ActorBufActiveCondTargetCamp(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024th = _1.CondParam1;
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
		if (actorSkillBase._0024XeA().Count == 0)
		{
			return false;
		}
		BattleActorBase battleActorBase = (flag ? actorSkillBase._0024XeA().First() : actorSkillBase._0024ysC());
		if (battleActorBase != null)
		{
			if (_0024th == 0)
			{
				return BattleTeamTypeRelationship._0024hyA(battleActorBase, _1._0024al());
			}
			if (_0024th == 1)
			{
				return !BattleTeamTypeRelationship._0024hyA(battleActorBase, _1._0024al());
			}
			if (_0024th == 2)
			{
				return _1._0024al()._0024AFC() == battleActorBase.MasterID;
			}
		}
		return false;
	}
}
