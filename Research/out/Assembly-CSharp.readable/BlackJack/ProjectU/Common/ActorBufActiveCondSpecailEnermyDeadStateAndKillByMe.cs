using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSpecailEnermyDeadStateAndKillByMe : ActorBufActiveCondBase
{
	private readonly int _0024lh;

	public ActorBufActiveCondSpecailEnermyDeadStateAndKillByMe(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024lh = p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondAnyEnermyDeadState: 1");
			return false;
		}
		if (p1._0024al() == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondAnyEnermyDeadState: 2 " + p1._0024wK());
			return false;
		}
		FightCtx fightCtx = p1._0024al()._0024ghC();
		if (fightCtx == null)
		{
			DebugUtility._0024WDb("ActorBufActiveCondAnyEnermyDeadState: 3 " + p1._0024wK());
			return false;
		}
		foreach (DamageInfo item in fightCtx.ListDeadDamageInfo)
		{
			if (!BattleTeamTypeRelationship._0024bYA(p1._0024al(), item.m_destActor) && (item.m_destActor._0024Ji() == p1._0024al() || item.m_destActor._0024ki() == p1._0024al()) && ActorBufTargetFilter._0024vx(p1._0024al(), item.m_destActor, _0024lh, p1))
			{
				return true;
			}
		}
		return false;
	}
}
