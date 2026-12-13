using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSpecailEnermyDeadStateAndKillByMe : ActorBufActiveCondBase
{
	private readonly int _0024lh;

	public ActorBufActiveCondSpecailEnermyDeadStateAndKillByMe(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024lh = _1.CondParam1;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondAnyEnermyDeadState: 1");
			return false;
		}
		if (_1._0024al() == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondAnyEnermyDeadState: 2 " + _1._0024wK());
			return false;
		}
		FightCtx fightCtx = _1._0024al()._0024kgC();
		if (fightCtx == null)
		{
			DebugUtility._0024rdb("ActorBufActiveCondAnyEnermyDeadState: 3 " + _1._0024wK());
			return false;
		}
		foreach (DamageInfo item in fightCtx.ListDeadDamageInfo)
		{
			if (!BattleTeamTypeRelationship._0024hyA(_1._0024al(), item.m_destActor) && (item.m_destActor._0024Ji() == _1._0024al() || item.m_destActor._0024ki() == _1._0024al()) && ActorBufTargetFilter._0024vT(_1._0024al(), item.m_destActor, _0024lh, _1))
			{
				return true;
			}
		}
		return false;
	}
}
