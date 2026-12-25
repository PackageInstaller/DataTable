using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompFightCtx4Char : BattleActorCompFightCtx
{
	private IBattleActorCharCompOwner _0024wK;

	private IBattleActorCompShield _0024WK;

	private IBattleActorCompExtraHpBar _0024xK;

	private static readonly List<BufFuncType> _0024XK = new List<BufFuncType> { BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverDamagePercent };

	public BattleActorCompFightCtx4Char(IBattleActorCharCompOwner p1, int p2, int p3)
		: base(p1, p2, p3)
	{
		_0024wK = p1;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024WK = _0024wK._0024hKC();
		_0024xK = _0024wK._0024MKC();
		return true;
	}

	public override void _0024zGC(DamageInfo p1)
	{
		p1.m_showDamage = p1.m_damage;
		if (!_0024WK._0024ukC() && !p1.m_isIgnoreShield)
		{
			_0024WK._0024PsC(p1);
		}
		int num = 0;
		if (!_0024Ew(ref p1))
		{
			if (p1.m_damage > m_hpCurr)
			{
				num = p1.m_damage - m_hpCurr;
				p1.m_damage = m_hpCurr;
			}
			if (!_0024fw(p1, p1.m_destActor))
			{
				m_hpCurr -= p1.m_damage;
			}
			else
			{
				p1.m_damage = m_hpCurr - 1;
				m_hpCurr = 1;
			}
		}
		if (m_hpCurr <= 0)
		{
			m_compBasicCtx._0024PPC(p1);
		}
		if (m_compBasicCtx._0024iGC())
		{
			p1.m_damageFlag |= 16;
		}
		if (num > 0)
		{
			_0024gw(num, p1);
		}
	}

	protected bool _0024Ew(ref DamageInfo p1)
	{
		int p2 = p1.m_damage;
		BattleActorBase destActor = p1.m_destActor;
		p1.m_extraHpBarCurIndex = _0024xK._0024ZKC();
		List<ActorBufExtraHpBar> list = destActor._0024NhC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar);
		foreach (ActorBufExtraHpBar item in list)
		{
			if (item._0024RO(ref p2))
			{
				return true;
			}
		}
		return list.Count > 0;
	}

	protected bool _0024fw(DamageInfo p1, BattleActorBase p2)
	{
		if (p2 == null)
		{
			return false;
		}
		if (p2 is BattleActorChar battleActorChar)
		{
			int num = battleActorChar.GetCurrHp() + battleActorChar._0024VkC();
			if (p1.m_damage < num)
			{
				return false;
			}
		}
		if (p2._0024Ki())
		{
			return true;
		}
		bool flag = p2._0024xhC(FightLogicFlag.FightLogicFlag_DeadProtected);
		if (!flag)
		{
			flag = _0024Fw(p2, BufFuncType.BufFuncType_ReviveAfterDead);
		}
		if (!flag)
		{
			flag = _0024Fw(p2, BufFuncType.BufFuncType_ReviveAfterDeadFinal);
		}
		if (!flag)
		{
			flag = _0024Fw(p2, BufFuncType.BufFuncType_ReviveAfterDeadWithSlaver);
		}
		if (!flag)
		{
			flag = _0024Fw(p2, BufFuncType.BufFuncType_ReplaceOnMasterRevive);
		}
		if (flag)
		{
			p1.m_damageFlag |= 8;
			p2._0024ghC()._0024nYA(p2);
			return true;
		}
		return false;
	}

	public bool _0024Fw(BattleActorBase p1, BufFuncType p2)
	{
		if (p1._0024xhC(FightLogicFlag.FightLogicFlag_BanRevive))
		{
			return false;
		}
		foreach (ActorBufTriggerable item in p1._0024ohC<ActorBufTriggerable>(p2))
		{
			if (item != null && item._0024bLC() && item._0024QNC(p1: true))
			{
				if (p2 == BufFuncType.BufFuncType_ReviveAfterDead)
				{
					((ActorBufReviveAfterDead)item).IsRevivePending = true;
				}
				return true;
			}
		}
		return false;
	}

	protected void _0024gw(int p1, DamageInfo p2)
	{
		foreach (ActorBufBase item in _0024wK._0024stC()._0024qhC(_0024XK))
		{
			if (item._0024WlC() && item is IActorBufOverDamage actorBufOverDamage)
			{
				actorBufOverDamage._0024znC(p1, p2);
			}
		}
	}

	public override int _0024ahC(HealInfo p1, bool p2 = false)
	{
		m_hpCurr += p1.m_heal;
		if (m_hpCurr > m_hpMax)
		{
			m_hpCurr = m_hpMax;
		}
		return m_hpCurr;
	}

	public override int _0024AhC(HealInfo p1)
	{
		return _0024WK._0024ykC(p1);
	}

	public override void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
	}

	protected override int _0024CqC()
	{
		return (int)(long)m_compPropertiesCalc._0024LGC(PropertiesId.PropertiesId_HpMax_F);
	}

	protected override int _0024dqC()
	{
		return (int)(long)m_compPropertiesCalc._0024LGC(PropertiesId.PropertiesId_HpMax_F);
	}
}
