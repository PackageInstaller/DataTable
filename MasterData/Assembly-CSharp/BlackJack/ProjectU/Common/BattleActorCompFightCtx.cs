using System;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompFightCtx : BattleActorCompBase, IBattleActorCompFightCtx, IBattleActorComp, ICommonActorComp, IBattleActorFightCtx
{
	private int _0024RK;

	private int _0024sK;

	protected IBattleActorCompPropertiesCalc m_compPropertiesCalc;

	protected ICommonActorCompBasic m_compBasicCommon;

	private bool _0024lnb;

	protected int m_hpCurr;

	protected int m_initHp;

	protected int m_hpMax;

	protected int m_oldHpMax;

	protected int m_makeDamage;

	protected int m_sufferDamage;

	protected BattleActorAttackState m_attackState;

	private bool _0024SK;

	private bool _0024tK;

	private BattleActorBase _0024TK;

	private ActorSkillBase _0024uK;

	private bool _0024UK;

	private BattleActorBase _0024vK;

	private ActorFightState _0024VK = new ActorFightState();

	public bool IsHpMaxRefreshPaused
	{
		get
		{
			return _0024lnb;
		}
		set
		{
			_0024lnb = value;
		}
	}

	protected BattleActorCompFightCtx(IBattleActorCompOwner p1, int p2, int p3)
		: base(p1)
	{
		_0024RK = p2;
		if (_0024RK >= 10000)
		{
			_0024RK = 0;
		}
		_0024sK = p3;
		if (_0024sK < 0)
		{
			_0024sK = 1;
		}
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_compPropertiesCalc = m_owner._0024qtC();
		m_compBasicCommon = m_owner._0024UHd();
		m_compPropertiesCalc._0024gqC((int p1) =>
		{
		});
		m_hpMax = _0024CqC();
		m_oldHpMax = m_hpMax;
		int num = _0024dqC();
		if (_0024RK == 0)
		{
			if (_0024sK == 0)
			{
				m_hpCurr = num;
			}
			else
			{
				m_hpCurr = Math.Min(_0024sK, num);
			}
		}
		else
		{
			m_hpCurr = (int)(long)((Fix64)num * ((Fix64)_0024RK / Formula.Fix64_10000));
		}
		m_initHp = m_hpCurr;
		return true;
	}

	public int _0024UGC()
	{
		return m_hpMax;
	}

	public virtual bool _0024MgC()
	{
		if (_0024lnb)
		{
			return false;
		}
		m_hpMax = _0024CqC();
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
			_0024Dw();
			return true;
		}
		return false;
	}

	private void _0024Dw()
	{
		IBattleActorCompShield battleActorCompShield = ((BattleActorChar)m_owner)._0024hKC();
		if (!(battleActorCompShield is BattleActorCompFakeShield))
		{
			battleActorCompShield._0024XkC();
		}
	}

	public int _0024AqC()
	{
		return m_oldHpMax;
	}

	public int GetCurrHp()
	{
		return m_hpCurr;
	}

	public int GetHpPercent()
	{
		return (int)(long)((Fix64)GetCurrHp() / (Fix64)_0024UGC() * Formula.Fix64_10000);
	}

	public void _0024vGC(int p1)
	{
		int val = (int)(long)Fix64.Floor(new Fix64(_0024UGC()) * (new Fix64(p1) / Formula.Fix64_10000));
		m_hpCurr = Math.Max(val, 1);
	}

	public void _0024VGC(int p1)
	{
		m_hpCurr = p1;
	}

	public int _0024wGC()
	{
		IBattleActorCompShield battleActorCompShield = ((BattleActorChar)m_owner)._0024hKC();
		if (battleActorCompShield == null || !battleActorCompShield._0024TkC())
		{
			return 0;
		}
		return battleActorCompShield._0024VkC();
	}

	public int _0024WGC()
	{
		return m_initHp;
	}

	public BattleActorAttackState _0024xGC()
	{
		return m_attackState;
	}

	public void _0024XGC(BattleActorAttackState p1)
	{
		m_attackState = p1;
	}

	public bool _0024yGC()
	{
		return _0024SK;
	}

	public void _0024YGC(bool p1)
	{
		_0024SK = p1;
	}

	public abstract void _0024zGC(DamageInfo p1);

	public abstract int _0024ahC(HealInfo p1, bool p2 = false);

	public abstract int _0024AhC(HealInfo p1);

	public abstract void _0024bhC(BattleActorBase p1, DamageSourceInfo p2);

	public bool _0024BhC()
	{
		return _0024tK;
	}

	public BattleActorBase _0024chC()
	{
		return _0024TK;
	}

	public ActorSkillBase _0024ChC()
	{
		return _0024uK;
	}

	public bool _0024dhC()
	{
		return _0024UK;
	}

	public BattleActorBase _0024DhC()
	{
		return _0024vK;
	}

	public void _0024ehC(ActorSkillBase p1, BattleActorBase p2)
	{
		_0024uK = p1;
		_0024tK = true;
		_0024TK = p2;
	}

	public void _0024EhC(ActorSkillBase p1, BattleActorBase p2)
	{
		_0024uK = p1;
		_0024UK = true;
		_0024vK = p2;
	}

	public void _0024fhC()
	{
		_0024tK = false;
		_0024UK = false;
		_0024vK = null;
		_0024TK = null;
		_0024uK = null;
	}

	public void _0024FhC()
	{
		_0024tK = false;
		_0024UK = false;
		_0024vK = null;
		_0024TK = null;
	}

	public FightCtx _0024ghC()
	{
		return m_env._0024Wed();
	}

	public ActorFightState _0024GhC()
	{
		return _0024VK;
	}

	public void _0024hhC()
	{
		_0024VK._0024vYA(m_owner as BattleActorBase);
	}

	public ActorSkillBase _0024HhC()
	{
		return m_env._0024Zed();
	}

	public BattleActorSnapshotStatistics _0024lGC()
	{
		return new BattleActorSnapshotStatistics
		{
			CharId = m_compBasicCommon._0024IJC(),
			ActorId = m_compBasicCtx._0024wgC(),
			Hp = GetCurrHp(),
			Shield = _0024wGC(),
			Location = m_compBasicCtx._0024GGC()
		};
	}

	public void _0024bqC(int p1)
	{
		m_hpCurr = p1;
	}

	public void _0024BqC(Fix64 p1)
	{
		m_hpCurr = (int)(long)((Fix64)m_hpCurr * ((Formula.Fix64_10000 + p1) / Formula.Fix64_10000));
		if (m_hpCurr > _0024UGC())
		{
			m_hpCurr = _0024UGC();
		}
	}

	public void _0024cqC()
	{
		m_initHp = m_hpCurr;
	}

	protected void _0024ew(int p1)
	{
	}

	protected abstract int _0024CqC();

	protected abstract int _0024dqC();
}
