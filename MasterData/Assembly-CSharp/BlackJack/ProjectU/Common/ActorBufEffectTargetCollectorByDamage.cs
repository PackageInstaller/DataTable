namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorByDamage : ActorBufEffectTargetsCollector
{
	public ActorBufEffectTargetCollectorByDamage(ActorBufBase _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1)
	{
	}

	protected override bool _0024zGC(BattleActorBase _1)
	{
		BattleActorChar battleActorChar = m_buf._0024al();
		bool flag = ((IBattleActorCompOwner)battleActorChar)._0024tNC()._0024gzC() == battleActorChar;
		AttackInfo value = null;
		if (flag)
		{
			value = battleActorChar._0024OBC().ActiveSkillAttackInfo;
		}
		else
		{
			battleActorChar._0024OBC().MapPassiveSkillAttackInfos.TryGetValue(battleActorChar._0024EbC(), out value);
		}
		if (value == null)
		{
			return false;
		}
		foreach (AttackEffectInfo item in value._0024UyA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage > 0 && item.m_destActor != null && item.m_destActor != battleActorChar && item.m_destActor == _1)
			{
				return true;
			}
		}
		return false;
	}
}
