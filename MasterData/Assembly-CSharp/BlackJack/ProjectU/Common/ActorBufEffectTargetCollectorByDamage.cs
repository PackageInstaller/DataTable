namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorByDamage : ActorBufEffectTargetsCollector
{
	public ActorBufEffectTargetCollectorByDamage(ActorBufBase _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1)
	{
	}

	protected override bool _0024VlC(BattleActorBase _1)
	{
		BattleActorChar battleActorChar = m_buf._0024al();
		bool flag = ((IBattleActorCompOwner)battleActorChar)._0024qsC()._0024iDd() == battleActorChar;
		AttackInfo value = null;
		if (flag)
		{
			value = battleActorChar._0024kgC().ActiveSkillAttackInfo;
		}
		else
		{
			battleActorChar._0024kgC().MapPassiveSkillAttackInfos.TryGetValue(battleActorChar._0024AFC(), out value);
		}
		if (value == null)
		{
			return false;
		}
		foreach (AttackEffectInfo item in value._0024wyA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage > 0 && item.m_destActor != null && item.m_destActor != battleActorChar && item.m_destActor == _1)
			{
				return true;
			}
		}
		return false;
	}
}
