using System;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompFightCtx : BattleActorCompBase, IBattleActorCompFightCtx, IBattleActorComp, ICommonActorComp, IBattleActorFightCtx
{
	private int _0024rK;

	private int _0024RK;

	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected ICommonActorCompBasic m_compBasicCommon;

	protected int m_hpCurr;

	protected int m_initHp;

	protected int m_hpMax;

	protected int m_oldHpMax;

	protected int m_makeDamage;

	protected int m_sufferDamage;

	protected BattleActorAttackState m_attackState;

	private bool _0024sK;

	private bool _0024SK;

	private BattleActorBase _0024tK;

	private ActorSkillBase _0024TK;

	private bool _0024uK;

	private BattleActorBase _0024UK;

	private ActorFightState _0024vK = new ActorFightState();

	protected BattleActorCompFightCtx(IBattleActorCompOwner _1, int _1, int _1)
		: base(_1)
	{
		_0024rK = _1;
		if (_0024rK >= 10000)
		{
			_0024rK = 0;
		}
		_0024RK = _1;
		if (_0024RK < 0)
		{
			_0024RK = 1;
		}
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_compPropertiesCalc = m_owner._0024UNC();
		m_compBasicCommon = m_owner._0024Qcd();
		m_compPropertiesCalc._0024lKC(delegate
		{
		});
		m_hpMax = _0024HKC();
		m_oldHpMax = m_hpMax;
		int num = _0024iKC();
		if (_0024rK == 0)
		{
			if (_0024RK == 0)
			{
				m_hpCurr = num;
			}
			else
			{
				m_hpCurr = Math.Min(_0024RK, num);
			}
		}
		else
		{
			m_hpCurr = (int)(long)((Fix64)num * ((Fix64)_0024rK / Formula.Fix64_10000));
		}
		m_initHp = m_hpCurr;
		return true;
	}

	public int _0024dBC()
	{
		return m_hpMax;
	}

	public virtual bool _0024vAC()
	{
		m_hpMax = _0024HKC();
		if (m_hpMax != m_oldHpMax)
		{
			int num = (int)(long)((Fix64)m_hpCurr / (Fix64)m_oldHpMax * Formula.Fix64_10000);
			num = ((num == 0) ? 1 : num);
			if (m_hpMax > m_oldHpMax)
			{
				m_hpCurr = (int)(long)((Fix64)m_hpMax * ((Fix64)num / Formula.Fix64_10000));
				m_hpCurr = ((m_hpCurr == 0) ? 1 : m_hpCurr);
			}
			if (m_hpCurr > m_hpMax)
			{
				m_hpCurr = m_hpMax;
			}
			m_oldHpMax = m_hpMax;
			_0024Cw();
			return true;
		}
		return false;
	}

	private void _0024Cw()
	{
		IBattleActorCompShield battleActorCompShield = ((BattleActorChar)m_owner)._0024nfC();
		if (!(battleActorCompShield is BattleActorCompFakeShield))
		{
			battleActorCompShield._0024DfC();
		}
	}

	public int _0024FKC()
	{
		return m_oldHpMax;
	}

	public int GetCurrHp()
	{
		return m_hpCurr;
	}

	public int GetHpPercent()
	{
		return (int)(long)((Fix64)GetCurrHp() / (Fix64)_0024dBC() * Formula.Fix64_10000);
	}

	public void _0024DBC(int _1)
	{
		int val = (int)(long)Fix64.Floor(new Fix64(_0024dBC()) * (new Fix64(_1) / Formula.Fix64_10000));
		m_hpCurr = Math.Max(val, 1);
	}

	public void _0024eBC(int _1)
	{
		m_hpCurr = _1;
	}

	public int _0024EBC()
	{
		IBattleActorCompShield battleActorCompShield = ((BattleActorChar)m_owner)._0024nfC();
		if (battleActorCompShield == null || !battleActorCompShield._0024ZEC())
		{
			return 0;
		}
		return battleActorCompShield._0024BfC();
	}

	public int _0024fBC()
	{
		return m_initHp;
	}

	public BattleActorAttackState _0024FBC()
	{
		return m_attackState;
	}

	public void _0024gBC(BattleActorAttackState _1)
	{
		m_attackState = _1;
	}

	public bool _0024GBC()
	{
		return _0024sK;
	}

	public void _0024hBC(bool _1)
	{
		_0024sK = _1;
	}

	public abstract void _0024HBC(DamageInfo _1);

	public abstract int _0024IBC(HealInfo _1, bool _1 = false);

	public abstract int _0024jBC(HealInfo _1);

	public abstract void _0024JBC(BattleActorBase _1, DamageSourceInfo _1);

	public bool _0024kBC()
	{
		return _0024SK;
	}

	public BattleActorBase _0024KBC()
	{
		return _0024tK;
	}

	public ActorSkillBase _0024lBC()
	{
		return _0024TK;
	}

	public bool _0024LBC()
	{
		return _0024uK;
	}

	public BattleActorBase _0024mBC()
	{
		return _0024UK;
	}

	public void _0024MBC(ActorSkillBase _1, BattleActorBase _1)
	{
		_0024TK = _1;
		_0024SK = true;
		_0024tK = _1;
	}

	public void _0024nBC(ActorSkillBase _1, BattleActorBase _1)
	{
		_0024TK = _1;
		_0024uK = true;
		_0024UK = _1;
	}

	public void _0024NBC()
	{
		_0024SK = false;
		_0024uK = false;
		_0024UK = null;
		_0024tK = null;
		_0024TK = null;
	}

	public void _0024oBC()
	{
		_0024SK = false;
		_0024uK = false;
		_0024UK = null;
		_0024tK = null;
	}

	public FightCtx _0024OBC()
	{
		return m_env._0024SYC();
	}

	public ActorFightState _0024pBC()
	{
		return _0024vK;
	}

	public void _0024PBC()
	{
		_0024vK._0024ZyA(m_owner as BattleActorBase);
	}

	public ActorSkillBase _0024qBC()
	{
		return m_env._0024VYC();
	}

	public BattleActorSnapshotStatistics _0024TbC()
	{
		return new BattleActorSnapshotStatistics
		{
			CharId = m_compBasicCommon._0024QeC(),
			ActorId = m_compBasicCtx._0024EbC(),
			Hp = GetCurrHp(),
			Shield = _0024EBC(),
			Location = m_compBasicCtx._0024pbC()
		};
	}

	public void _0024gKC(int _1)
	{
		m_hpCurr = _1;
	}

	public void _0024GKC(Fix64 _1)
	{
		m_hpCurr = (int)(long)((Fix64)m_hpCurr * ((Formula.Fix64_10000 + _1) / Formula.Fix64_10000));
		if (m_hpCurr > _0024dBC())
		{
			m_hpCurr = _0024dBC();
		}
	}

	public void _0024hKC()
	{
		m_initHp = m_hpCurr;
	}

	protected void _0024dw(int _1)
	{
	}

	protected abstract int _0024HKC();

	protected abstract int _0024iKC();
}
