using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRebound : ActorBufTriggerable
{
	public ActorBufRebound(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		if (!m_owner._0024OBC().ActiveSkill._0024OCA())
		{
			return false;
		}
		return true;
	}

	protected override void _0024LFC()
	{
		FightCtx fightCtx = m_owner._0024OBC();
		if (fightCtx.ActiveSkill != null && fightCtx.ActiveSkillAttackInfo != null)
		{
			int num = 0;
			AttackEffectInfo attackEffectInfo = fightCtx.ActiveSkillAttackInfo._0024vyA(m_owner);
			if (attackEffectInfo.m_damageInfo != null)
			{
				num = attackEffectInfo.m_damageInfo.m_showDamage;
			}
			int num2 = num * _0024yQ() / 10000;
			ActorBufTriggerHelper._0024dU(fightCtx.ActiveSkill._0024boC(), m_owner, num2, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, new DamageSourceInfo(DamageSourceType.Buff, _0024wK()));
		}
	}

	protected int _0024yQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
