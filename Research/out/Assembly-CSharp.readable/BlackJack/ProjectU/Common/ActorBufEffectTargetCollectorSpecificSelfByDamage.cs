namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetCollectorSpecificSelfByDamage : ActorBufEffectTargetCollectorSpecificSelf
{
	public ActorBufEffectTargetCollectorSpecificSelfByDamage(BattleActorBase p1)
		: base(p1)
	{
	}

	public override void _0024smC()
	{
		BattleActorChar battleActorChar = m_targetSpecific as BattleActorChar;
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
			return;
		}
		foreach (AttackEffectInfo item in value._0024qYA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage > 0 && item.m_destActor != null && item.m_destActor != battleActorChar)
			{
				break;
			}
		}
	}
}
