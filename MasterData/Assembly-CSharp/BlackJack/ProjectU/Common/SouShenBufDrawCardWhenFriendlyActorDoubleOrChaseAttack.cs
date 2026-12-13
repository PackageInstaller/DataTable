namespace BlackJack.ProjectU.Common;

public class SouShenBufDrawCardWhenFriendlyActorDoubleOrChaseAttack(int _1, ISouShenBufEnv _1) : SouShenBufBase(_1, _1)
{
	private int _0024dQ = -1;

	protected override void _0024VvC(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit) || battleEventOnActorOnHit.Turn == _0024dQ || battleEventOnActorOnHit.DamageInfo == null || battleEventOnActorOnHit.DamageInfo.m_srcActor == null || !(m_owner is BattleSouShenCard battleSouShenCard))
		{
			return;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024xLA();
		if (battleActorBase != null && BattleTeamTypeRelationship._0024hyA(battleActorBase, battleEventOnActorOnHit.DamageInfo.m_srcActor))
		{
			int damageFlag = battleEventOnActorOnHit.DamageInfo.m_damageFlag;
			if ((damageFlag & 0x80) != 0 || (damageFlag & 0x100) != 0)
			{
				_0024dQ = battleEventOnActorOnHit.Turn;
				m_env._0024lWC(DrawCardLocation.Top, _0024uJA());
			}
		}
	}

	private int _0024uJA()
	{
		return m_conf.P1;
	}
}
