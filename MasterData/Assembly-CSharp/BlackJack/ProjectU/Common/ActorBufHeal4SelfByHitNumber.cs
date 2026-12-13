using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHeal4SelfByHitNumber(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufHeal4Targets(_1, _1, _1, _1)
{
	private int _0024si = 1;

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024LFC()
	{
		int num = _0024Gp();
		if (num != 0)
		{
			_0024si = num;
			base._0024LFC();
		}
	}

	private int _0024Gp()
	{
		int num = m_confInfo.FuncParams.get_Item(8);
		int num2 = 0;
		FightCtx fightCtx = m_owner._0024OBC();
		if (fightCtx.ActiveSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024UyA())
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

	public override bool _0024BgC()
	{
		return m_confInfo.FuncParams.get_Item(0) == 1;
	}

	protected override int _0024ihC()
	{
		return m_confInfo.FuncParams.get_Item(1) * _0024si;
	}

	protected override int _0024IhC()
	{
		return m_confInfo.FuncParams.get_Item(2) * _0024si;
	}

	protected override int _0024jhC()
	{
		return m_confInfo.FuncParams.get_Item(3) * _0024si;
	}

	protected override int _0024JhC()
	{
		return m_confInfo.FuncParams.get_Item(4) * _0024si;
	}

	protected override int _0024khC()
	{
		return m_confInfo.FuncParams.get_Item(5) * _0024si;
	}

	protected override int _0024KhC()
	{
		return m_confInfo.FuncParams.get_Item(6) * _0024si;
	}

	protected override int _0024lhC()
	{
		return m_confInfo.FuncParams.get_Item(7) * _0024si;
	}
}
