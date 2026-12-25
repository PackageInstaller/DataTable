using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRebound : ActorBufTriggerable
{
	public ActorBufRebound(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		if (!m_owner._0024ghC().ActiveSkill._0024rCA())
		{
			return false;
		}
		return true;
	}

	protected override void _0024FlC()
	{
		FightCtx fightCtx = m_owner._0024ghC();
		if (fightCtx.ActiveSkill != null && fightCtx.ActiveSkillAttackInfo != null)
		{
			int num = 0;
			AttackEffectInfo attackEffectInfo = fightCtx.ActiveSkillAttackInfo._0024QYA(m_owner);
			if (attackEffectInfo.m_damageInfo != null)
			{
				num = attackEffectInfo.m_damageInfo.m_showDamage;
			}
			int p = num * _0024YQ() / 10000;
			ActorBufTriggerHelper._0024eU(fightCtx.ActiveSkill._0024WtC(), m_owner, p, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, new DamageSourceInfo(DamageSourceType.Buff, _0024wK()));
		}
	}

	protected int _0024YQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
