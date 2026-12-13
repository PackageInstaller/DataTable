namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorSpecificSelfByDamage : ActorBufEffectTargetCollectorSpecificSelf
{
	public ActorBufEffectTargetCollectorSpecificSelfByDamage(BattleActorBase _1)
		: base(_1)
	{
	}

	public override void _0024UlC()
	{
		BattleActorChar battleActorChar = m_targetSpecific as BattleActorChar;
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
			return;
		}
		foreach (AttackEffectInfo item in value._0024wyA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage > 0 && item.m_destActor != null && item.m_destActor != battleActorChar)
			{
				break;
			}
		}
	}
}
