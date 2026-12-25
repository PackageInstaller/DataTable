namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorByDamage : ActorBufEffectTargetsCollector
{
	public ActorBufEffectTargetCollectorByDamage(ActorBufBase p1, int p2 = 0, int p3 = 0)
		: base(p1, p2, p3)
	{
	}

	protected override bool _0024tmC(BattleActorBase p1)
	{
		BattleActorChar battleActorChar = m_buf._0024al();
		bool flag = ((IBattleActorCompOwner)battleActorChar)._0024OtC()._0024kEd() == battleActorChar;
		AttackInfo value = null;
		if (flag)
		{
			value = battleActorChar._0024ghC().ActiveSkillAttackInfo;
		}
		else
		{
			battleActorChar._0024ghC().MapPassiveSkillAttackInfos.TryGetValue(battleActorChar._0024wgC(), out value);
		}
		if (value == null)
		{
			return false;
		}
		foreach (AttackEffectInfo item in value._0024qYA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage > 0 && item.m_destActor != null && item.m_destActor != battleActorChar && item.m_destActor == p1)
			{
				return true;
			}
		}
		return false;
	}
}
