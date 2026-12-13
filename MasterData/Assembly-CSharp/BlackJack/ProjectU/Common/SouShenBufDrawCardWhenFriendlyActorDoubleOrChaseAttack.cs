namespace BlackJack.ProjectU.Common;

public class SouShenBufDrawCardWhenFriendlyActorDoubleOrChaseAttack(int _1, ISouShenBufEnv _1) : SouShenBufBase(_1, _1)
{
	private int _0024zq = -1;

	protected override void _0024tQC(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit) || battleEventOnActorOnHit.Turn == _0024zq || battleEventOnActorOnHit.DamageInfo == null || battleEventOnActorOnHit.DamageInfo.m_srcActor == null || !(m_owner is BattleSouShenCard battleSouShenCard))
		{
			return;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024SLA();
		if (battleActorBase != null && BattleTeamTypeRelationship._0024FyA(battleActorBase, battleEventOnActorOnHit.DamageInfo.m_srcActor))
		{
			int damageFlag = battleEventOnActorOnHit.DamageInfo.m_damageFlag;
			if ((damageFlag & 0x80) != 0 || (damageFlag & 0x100) != 0)
			{
				_0024zq = battleEventOnActorOnHit.Turn;
				m_env._0024IsC(DrawCardLocation.Top, _0024PJA());
			}
		}
	}

	private int _0024PJA()
	{
		return m_conf.P1;
	}
}
