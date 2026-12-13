using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompShieldBase(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompShield, IBattleActorComp, ICommonActorComp, IBattleActorShield, IBufProvider, ILogicEventListener
{
	protected ICommonActorCompShield m_compShieldCommon;

	private IBattleActorCompBufContainer _0024yN;

	protected ConfigDataBattleActorShieldInfo m_shieldConfInfo;

	private int[] _0024YN;

	private int _0024zN;

	private int[] _0024ZN;

	private int _0024ao;

	private int _0024Ao;

	protected int m_curHp;

	protected int m_initHp;

	protected int m_oldHpMax;

	private LogicEventCategory _0024bo = LogicEventCategory.LogicEventCategory_Battle;

	private int _0024Bo = -1;

	protected bool m_hasExtraLifeTime;

	protected bool m_delayShieldBroken;

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compShieldCommon = m_owner._0024OfC();
		_0024yN = m_owner._0024TsC();
		m_shieldConfInfo = m_compShieldCommon._0024yoC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024QsC()._0024rFC(this);
		_0024yN._0024CNC(this);
		if (m_compShieldCommon._0024xoC())
		{
			_0024YN = m_shieldConfInfo.AttachBufIdOnRestore.ToArray();
			_0024ZN = m_shieldConfInfo.AttachBufIdOnBroken.ToArray();
			_0024zN = m_shieldConfInfo.DisperseBufCategorySetId;
			_0024ao = ((m_shieldConfInfo.RestoreInterval == -1) ? int.MaxValue : m_shieldConfInfo.RestoreInterval);
		}
		_0024aBA(_1: false);
		m_oldHpMax = _0024zjC();
		return true;
	}

	public bool _0024VjC()
	{
		return m_compShieldCommon._0024xoC();
	}

	public bool _0024wjC()
	{
		return m_curHp == 0;
	}

	public bool _0024WjC()
	{
		if (!_0024wjC())
		{
			return false;
		}
		return _0024Ao > m_env._0024izC();
	}

	public int _0024xjC()
	{
		if (_0024WjC())
		{
			return _0024Ao - m_env._0024izC();
		}
		return 0;
	}

	public int _0024XjC()
	{
		return m_curHp;
	}

	public int _0024yjC()
	{
		return m_initHp;
	}

	public void _0024YjC(int _1)
	{
		if (m_curHp != _1 && _0024Bo != 0)
		{
			m_curHp = _1;
			_0024YbA();
			if (m_curHp == 0)
			{
				_0024CBA(false);
			}
			else
			{
				_0024DBA();
			}
		}
	}

	public virtual int _0024zjC()
	{
		return 0;
	}

	public void _0024ZjC()
	{
		int num = _0024zjC();
		if (num != m_oldHpMax)
		{
			if (num > m_oldHpMax && m_curHp != 0)
			{
				int num2 = (int)(long)((Fix64)m_curHp / (Fix64)m_oldHpMax * Formula.Fix64_10000);
				num2 = ((num2 == 0) ? 1 : num2);
				m_curHp = (int)(long)((Fix64)num * ((Fix64)num2 / Formula.Fix64_10000));
			}
			if (m_curHp > num)
			{
				m_curHp = num;
			}
			m_oldHpMax = num;
			_0024DBA();
		}
	}

	public virtual int _0024aJC(HealInfo _1)
	{
		return 0;
	}

	protected void _0024YbA()
	{
		int num = _0024zjC();
		if (m_curHp > num)
		{
			m_curHp = num;
		}
	}

	public virtual void _0024rrC(DamageInfo _1)
	{
	}

	public virtual void _0024RrC(DamageInfo _1)
	{
	}

	public virtual void _0024srC(bool _1, int _1)
	{
	}

	protected void _0024zbA(DamageInfo _1, int _1)
	{
		if (_1 > m_curHp)
		{
			_1.m_shieldDamage = m_curHp;
			_1.m_damage = _1 - m_curHp;
		}
		else
		{
			_1.m_shieldDamage = _1;
			_1.m_damage = 0;
		}
		m_curHp -= _1.m_shieldDamage;
		if (m_curHp < 0)
		{
			m_curHp = 0;
		}
		if (_0024wjC())
		{
			m_delayShieldBroken = true;
		}
	}

	private void _0024ZbA()
	{
		if (m_shieldConfInfo.RestoreInterval != -1 && _0024wjC() && m_env._0024izC() >= _0024Ao)
		{
			_0024ABA();
		}
	}

	private void _0024aBA(bool _1 = true)
	{
		if (m_shieldConfInfo.HpWhenBattleBegin == 0)
		{
			m_curHp = 0;
		}
		else if (m_shieldConfInfo.HpWhenBattleBegin == 1)
		{
			m_curHp = _0024zjC();
		}
		if (_1)
		{
			_0024DBA();
		}
		m_initHp = m_curHp;
	}

	private void _0024ABA()
	{
		m_curHp = _0024zjC();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024Cab();
		battleActorChar._0024uZA(battleActorChar);
		battleActorChar._0024Cab();
		for (int i = 0; i < _0024YN.Length; i++)
		{
			_0024yN._0024EGC(_0024YN[i], 1, -1, BufSrcType.ShieldApply, m_owner as BattleActorChar, null, null, null);
		}
		for (int j = 0; j < _0024ZN.Length; j++)
		{
			_0024yN._0024FGC(_0024ZN[j]);
		}
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024zN);
		if (configDataBufCategorySetInfo != null)
		{
			_0024yN._0024hGC(configDataBufCategorySetInfo.Categories, -1, _1: false, null, _1: false);
		}
		_0024Ao = int.MaxValue;
	}

	public int _0024AJC()
	{
		return _0024Bo;
	}

	protected void _0024bBA()
	{
		if (m_env._0024iDd() == m_owner)
		{
			m_hasExtraLifeTime = true;
		}
	}

	public void _0024bJC(int _1)
	{
		_0024bBA();
		if (_0024Bo != _1 && _0024Bo >= -1)
		{
			_0024Bo = _1;
			if (_0024Bo == 0 && m_curHp > 0)
			{
				m_curHp = 0;
				_0024CBA(false);
			}
		}
	}

	public void _0024BJC(int _1)
	{
		_0024bBA();
		if (_0024Bo == -1 || _0024Bo < 0)
		{
			return;
		}
		if (_1 >= 0)
		{
			_0024Bo += _1;
			return;
		}
		int num = -_1;
		for (int i = 0; i < num; i++)
		{
			_0024BBA();
		}
		if (!_0024wjC())
		{
			_0024eBA();
		}
	}

	public void _0024cJC()
	{
		if (m_curHp > 0)
		{
			int num = -m_curHp;
			m_curHp = 0;
			_0024CBA(_1: false, num);
		}
	}

	public void _0024CJC()
	{
		if (m_delayShieldBroken)
		{
			_0024CBA(false);
		}
	}

	public void _0024BBA(bool _1 = false)
	{
		if (_1)
		{
			_0024CJC();
		}
		if (_0024Bo > 0)
		{
			if (_1 && m_hasExtraLifeTime)
			{
				m_hasExtraLifeTime = false;
			}
			else
			{
				_0024Bo--;
			}
			if (_0024cBA() && m_curHp > 0)
			{
				m_curHp = 0;
				_0024CBA(_1);
			}
		}
	}

	public bool _0024cBA()
	{
		return _0024Bo == 0;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.ShieldApply;
	}

	public IEnumerable<int> _0024lnC()
	{
		return _0024YN;
	}

	private LogicEventCategory _0024SrC()
	{
		return _0024bo;
	}

	LogicEventCategory ILogicEventListener._0024wOC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SrC
		return this._0024SrC();
	}

	private void _0024trC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_CampStart)
		{
			_0024ZbA();
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleStart)
		{
			_0024aBA();
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExec && !m_compBasicCtx._0024IFC())
		{
			_0024BBA(_1: true);
			if (!_0024wjC())
			{
				_0024eBA();
			}
		}
	}

	void ILogicEventListener._0024WOC(LogicEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $trC
		this._0024trC(_1);
	}

	protected void _0024CBA(bool _1, int _1 = 0)
	{
		DebugUtility._0024qdb("[Battle][Shield] char:{0} shield broken, hpChange:{1}", m_compBasicCtx._0024AFC(), _1);
		if (!m_delayShieldBroken)
		{
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			battleActorChar._0024Cab();
			battleActorChar._0024UZA(battleActorChar, _1 ? 1 : 0, _1);
			battleActorChar._0024Cab();
		}
		m_delayShieldBroken = false;
		for (int i = 0; i < _0024YN.Length; i++)
		{
			_0024yN._0024FGC(_0024YN[i]);
		}
		for (int j = 0; j < _0024ZN.Length; j++)
		{
			_0024yN._0024EGC(_0024ZN[j], 1, -1, BufSrcType.ShieldApply, m_owner as BattleActorChar, null, null, null);
		}
		_0024Ao = m_env._0024izC() + _0024ao;
		_0024dBA();
	}

	private void _0024dBA()
	{
		_0024yN._0024tgC(BufFuncType.BufFuncType_AttachBuf4SelfOnShieldBreak, _1: true);
	}

	protected void _0024DBA()
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024Qab(battleActorChar, battleActorChar._0024zFC(), battleActorChar.GetCurrHp());
	}

	protected void _0024eBA()
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024Cab();
		battleActorChar._0024vZA(battleActorChar);
		battleActorChar._0024Cab();
	}
}
