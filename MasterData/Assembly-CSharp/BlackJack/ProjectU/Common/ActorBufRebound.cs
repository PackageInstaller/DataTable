using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRebound : ActorBufTriggerable
{
	public ActorBufRebound(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		if (!m_owner._0024kgC().ActiveSkill._0024mCA())
		{
			return false;
		}
		return true;
	}

	protected override void _0024ikC()
	{
		FightCtx fightCtx = m_owner._0024kgC();
		if (fightCtx.ActiveSkill != null && fightCtx.ActiveSkillAttackInfo != null)
		{
			int num = 0;
			AttackEffectInfo attackEffectInfo = fightCtx.ActiveSkillAttackInfo._0024WyA(m_owner);
			if (attackEffectInfo.m_damageInfo != null)
			{
				num = attackEffectInfo.m_damageInfo.m_showDamage;
			}
			int num2 = num * _0024XQ() / 10000;
			ActorBufTriggerHelper._0024CU(fightCtx.ActiveSkill._0024ysC(), m_owner, num2, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, new DamageSourceInfo(DamageSourceType.Buff, _0024wK()));
		}
	}

	protected int _0024XQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
