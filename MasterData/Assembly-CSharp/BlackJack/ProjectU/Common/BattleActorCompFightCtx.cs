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

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_compPropertiesCalc = m_owner._0024RsC();
		m_compBasicCommon = m_owner._0024SGd();
		m_compPropertiesCalc._0024HpC(delegate
		{
		});
		m_hpMax = _0024epC();
		m_oldHpMax = m_hpMax;
		int num = _0024EpC();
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

	public int _0024zFC()
	{
		return m_hpMax;
	}

	public virtual bool _0024rfC()
	{
		m_hpMax = _0024epC();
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
			_0024cw();
			return true;
		}
		return false;
	}

	private void _0024cw()
	{
		IBattleActorCompShield battleActorCompShield = ((BattleActorChar)m_owner)._0024JJC();
		if (!(battleActorCompShield is BattleActorCompFakeShield))
		{
			battleActorCompShield._0024ZjC();
		}
	}

	public int _0024cpC()
	{
		return m_oldHpMax;
	}

	public int GetCurrHp()
	{
		return m_hpCurr;
	}

	public int GetHpPercent()
	{
		return (int)(long)((Fix64)GetCurrHp() / (Fix64)_0024zFC() * Formula.Fix64_10000);
	}

	public void _0024ZFC(int _1)
	{
		int val = (int)(long)Fix64.Floor(new Fix64(_0024zFC()) * (new Fix64(_1) / Formula.Fix64_10000));
		m_hpCurr = Math.Max(val, 1);
	}

	public void _0024agC(int _1)
	{
		m_hpCurr = _1;
	}

	public int _0024AgC()
	{
		IBattleActorCompShield battleActorCompShield = ((BattleActorChar)m_owner)._0024JJC();
		if (battleActorCompShield == null || !battleActorCompShield._0024VjC())
		{
			return 0;
		}
		return battleActorCompShield._0024XjC();
	}

	public int _0024bgC()
	{
		return m_initHp;
	}

	public BattleActorAttackState _0024BgC()
	{
		return m_attackState;
	}

	public void _0024cgC(BattleActorAttackState _1)
	{
		m_attackState = _1;
	}

	public bool _0024CgC()
	{
		return _0024sK;
	}

	public void _0024dgC(bool _1)
	{
		_0024sK = _1;
	}

	public abstract void _0024DgC(DamageInfo _1);

	public abstract int _0024egC(HealInfo _1, bool _1 = false);

	public abstract int _0024EgC(HealInfo _1);

	public abstract void _0024fgC(BattleActorBase _1, DamageSourceInfo _1);

	public bool _0024FgC()
	{
		return _0024SK;
	}

	public BattleActorBase _0024ggC()
	{
		return _0024tK;
	}

	public ActorSkillBase _0024GgC()
	{
		return _0024TK;
	}

	public bool _0024hgC()
	{
		return _0024uK;
	}

	public BattleActorBase _0024HgC()
	{
		return _0024UK;
	}

	public void _0024igC(ActorSkillBase _1, BattleActorBase _1)
	{
		_0024TK = _1;
		_0024SK = true;
		_0024tK = _1;
	}

	public void _0024IgC(ActorSkillBase _1, BattleActorBase _1)
	{
		_0024TK = _1;
		_0024uK = true;
		_0024UK = _1;
	}

	public void _0024jgC()
	{
		_0024SK = false;
		_0024uK = false;
		_0024UK = null;
		_0024tK = null;
		_0024TK = null;
	}

	public void _0024JgC()
	{
		_0024SK = false;
		_0024uK = false;
		_0024UK = null;
		_0024tK = null;
	}

	public FightCtx _0024kgC()
	{
		return m_env._0024Udd();
	}

	public ActorFightState _0024KgC()
	{
		return _0024vK;
	}

	public void _0024lgC()
	{
		_0024vK._0024bYA(m_owner as BattleActorBase);
	}

	public ActorSkillBase _0024LgC()
	{
		return m_env._0024Xdd();
	}

	public BattleActorSnapshotStatistics _0024PFC()
	{
		return new BattleActorSnapshotStatistics
		{
			CharId = m_compBasicCommon._0024MIC(),
			ActorId = m_compBasicCtx._0024AFC(),
			Hp = GetCurrHp(),
			Shield = _0024AgC(),
			Location = m_compBasicCtx._0024lFC()
		};
	}

	public void _0024CpC(int _1)
	{
		m_hpCurr = _1;
	}

	public void _0024dpC(Fix64 _1)
	{
		m_hpCurr = (int)(long)((Fix64)m_hpCurr * ((Formula.Fix64_10000 + _1) / Formula.Fix64_10000));
		if (m_hpCurr > _0024zFC())
		{
			m_hpCurr = _0024zFC();
		}
	}

	public void _0024DpC()
	{
		m_initHp = m_hpCurr;
	}

	protected void _0024Cw(int _1)
	{
	}

	protected abstract int _0024epC();

	protected abstract int _0024EpC();
}
