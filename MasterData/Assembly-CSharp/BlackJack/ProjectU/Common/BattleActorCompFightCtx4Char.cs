using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompFightCtx4Char : BattleActorCompFightCtx
{
	private IBattleActorCharCompOwner _0024VK;

	private IBattleActorCompShield _0024wK;

	private IBattleActorCompExtraHpBar _0024WK;

	private static readonly List<BufFuncType> _0024xK = new List<BufFuncType> { BufFuncType.BufFuncType_StoreValueBySkillCanBeATrigerOverDamagePercent };

	public BattleActorCompFightCtx4Char(IBattleActorCharCompOwner _1, int _1, int _1)
		: base(_1, _1, _1)
	{
		_0024VK = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024wK = _0024VK._0024nfC();
		_0024WK = _0024VK._0024SfC();
		return true;
	}

	public override void _0024HBC(DamageInfo _1)
	{
		_1.m_showDamage = _1.m_damage;
		if (!_0024wK._0024afC() && !_1.m_isIgnoreShield)
		{
			_0024wK._0024UMC(_1);
		}
		int num = 0;
		if (!_0024Dw(ref _1))
		{
			if (_1.m_damage > m_hpCurr)
			{
				num = _1.m_damage - m_hpCurr;
				_1.m_damage = m_hpCurr;
			}
			if (!_0024ew(_1, _1.m_destActor))
			{
				m_hpCurr -= _1.m_damage;
			}
			else
			{
				_1.m_damage = m_hpCurr - 1;
				m_hpCurr = 1;
			}
		}
		if (m_hpCurr <= 0)
		{
			m_compBasicCtx._0024UkC(_1);
		}
		if (m_compBasicCtx._0024QbC())
		{
			_1.m_damageFlag |= 16;
		}
		if (num > 0)
		{
			_0024fw(num, _1);
		}
	}

	protected bool _0024Dw(ref DamageInfo _1)
	{
		int _2 = _1.m_damage;
		BattleActorBase destActor = _1.m_destActor;
		_1.m_extraHpBarCurIndex = _0024WK._0024FFC();
		List<ActorBufExtraHpBar> list = destActor._0024wBC<ActorBufExtraHpBar>(BufFuncType.BufFuncType_ExtraHpBar);
		foreach (ActorBufExtraHpBar item in list)
		{
			if (item._0024RO(ref _2))
			{
				return true;
			}
		}
		return list.Count > 0;
	}

	protected bool _0024ew(DamageInfo _1, BattleActorBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 is BattleActorChar battleActorChar)
		{
			int num = battleActorChar.GetCurrHp() + battleActorChar._0024BfC();
			if (_1.m_damage < num)
			{
				return false;
			}
		}
		if (_1._0024Ki())
		{
			return true;
		}
		bool flag = _1._0024FcC(FightLogicFlag.FightLogicFlag_DeadProtected);
		if (!flag)
		{
			flag = _0024Ew(_1, BufFuncType.BufFuncType_ReviveAfterDead);
		}
		if (!flag)
		{
			flag = _0024Ew(_1, BufFuncType.BufFuncType_ReviveAfterDeadFinal);
		}
		if (!flag)
		{
			flag = _0024Ew(_1, BufFuncType.BufFuncType_ReviveAfterDeadWithSlaver);
		}
		if (!flag)
		{
			flag = _0024Ew(_1, BufFuncType.BufFuncType_ReplaceOnMasterRevive);
		}
		if (flag)
		{
			_1.m_damageFlag |= 8;
			_1._0024OBC()._0024RyA(_1);
			return true;
		}
		return false;
	}

	public bool _0024Ew(BattleActorBase _1, BufFuncType _1)
	{
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_BanRevive))
		{
			return false;
		}
		foreach (ActorBufTriggerable item in _1._0024WBC<ActorBufTriggerable>(_1))
		{
			if (item != null && item._0024hgC() && item._0024ViC(_1: true))
			{
				if (_1 == BufFuncType.BufFuncType_ReviveAfterDead)
				{
					((ActorBufReviveAfterDead)item).IsRevivePending = true;
				}
				return true;
			}
		}
		return false;
	}

	protected void _0024fw(int _1, DamageInfo _1)
	{
		foreach (ActorBufBase item in _0024VK._0024WNC()._0024YBC(_0024xK))
		{
			if (item._0024CgC() && item is IActorBufOverDamage actorBufOverDamage)
			{
				actorBufOverDamage._0024fiC(_1, _1);
			}
		}
	}

	public override int _0024IBC(HealInfo _1, bool _1 = false)
	{
		m_hpCurr += _1.m_heal;
		if (m_hpCurr > m_hpMax)
		{
			m_hpCurr = m_hpMax;
		}
		return m_hpCurr;
	}

	public override int _0024jBC(HealInfo _1)
	{
		return _0024wK._0024efC(_1);
	}

	public override void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
	}

	protected override int _0024HKC()
	{
		return (int)(long)m_compPropertiesCalc._0024ubC(PropertiesId.PropertiesId_HpMax_F);
	}

	protected override int _0024iKC()
	{
		return (int)(long)m_compPropertiesCalc._0024ubC(PropertiesId.PropertiesId_HpMax_F);
	}
}
