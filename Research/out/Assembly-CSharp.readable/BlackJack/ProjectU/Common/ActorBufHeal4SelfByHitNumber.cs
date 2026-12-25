using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHeal4SelfByHitNumber(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufHeal4Targets(p1, p2, p3, p4)
{
	private int _0024Si = 1;

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024FlC()
	{
		int num = _0024Gp();
		if (num != 0)
		{
			_0024Si = num;
			base._0024FlC();
		}
	}

	private int _0024Gp()
	{
		int num = m_confInfo.FuncParams.get_Item(8);
		int num2 = 0;
		FightCtx fightCtx = m_owner._0024ghC();
		if (fightCtx.ActiveSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024qYA())
			{
				DamageInfo damageInfo = item.m_damageInfo;
				if (damageInfo != null && damageInfo.m_destActor != null && (damageInfo.m_damageFlag & 2) == 0)
				{
					num2++;
				}
			}
		}
		if (num2 <= num)
		{
			return num2;
		}
		return num;
	}

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(0) == 1;
	}

	protected override int _0024cMC()
	{
		return m_confInfo.FuncParams.get_Item(1) * _0024Si;
	}

	protected override int _0024CMC()
	{
		return m_confInfo.FuncParams.get_Item(2) * _0024Si;
	}

	protected override int _0024dMC()
	{
		return m_confInfo.FuncParams.get_Item(3) * _0024Si;
	}

	protected override int _0024DMC()
	{
		return m_confInfo.FuncParams.get_Item(4) * _0024Si;
	}

	protected override int _0024eMC()
	{
		return m_confInfo.FuncParams.get_Item(5) * _0024Si;
	}

	protected override int _0024EMC()
	{
		return m_confInfo.FuncParams.get_Item(6) * _0024Si;
	}

	protected override int _0024fMC()
	{
		return m_confInfo.FuncParams.get_Item(7) * _0024Si;
	}
}
