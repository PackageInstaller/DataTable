namespace BlackJack.ProjectU.Common;

public class SouShenBufDrawCardWhenFriendlyActorDoubleOrChaseAttack(int p1, ISouShenBufEnv p2) : SouShenBufBase(p1, p2)
{
	private int _0024nQ = -1;

	protected override void _0024wwC(BattleEvent p1)
	{
		if (!(p1 is BattleEventOnActorOnHit battleEventOnActorOnHit) || battleEventOnActorOnHit.Turn == _0024nQ || battleEventOnActorOnHit.DamageInfo == null || battleEventOnActorOnHit.DamageInfo.m_srcActor == null || !(m_owner is BattleSouShenCard battleSouShenCard))
		{
			return;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024nmA();
		if (battleActorBase != null && BattleTeamTypeRelationship._0024bYA(battleActorBase, battleEventOnActorOnHit.DamageInfo.m_srcActor))
		{
			int damageFlag = battleEventOnActorOnHit.DamageInfo.m_damageFlag;
			if ((damageFlag & 0x80) != 0 || (damageFlag & 0x100) != 0)
			{
				_0024nQ = battleEventOnActorOnHit.Turn;
				m_env._0024LXC(DrawCardLocation.Top, _0024kkA());
			}
		}
	}

	private int _0024kkA()
	{
		return m_conf.P1;
	}
}
