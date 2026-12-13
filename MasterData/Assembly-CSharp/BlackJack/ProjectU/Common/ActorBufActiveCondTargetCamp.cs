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
			if (_0024th == 0)
			{
				return BattleTeamTypeRelationship._0024FyA(battleActorBase, _1._0024al());
			}
			if (_0024th == 1)
			{
				return !BattleTeamTypeRelationship._0024FyA(battleActorBase, _1._0024al());
			}
			if (_0024th == 2)
			{
				return _1._0024al()._0024EbC() == battleActorBase.MasterID;
			}
		}
		return false;
	}
}
