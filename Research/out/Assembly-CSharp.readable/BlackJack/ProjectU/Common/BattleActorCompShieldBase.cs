using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompShieldBase(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompShield, IBattleActorComp, ICommonActorComp, IBattleActorShield, IBufProvider, ILogicEventListener
{
	protected ICommonActorCompShield m_compShieldCommon;

	private IBattleActorCompBufContainer _0024Do;

	protected ConfigDataBattleActorShieldInfo m_shieldConfInfo;

	private int[] _0024eo;

	private int _0024Eo;

	private int[] _0024fo;

	private int _0024Fo;

	private int _0024go;

	protected int m_curHp;

	protected int m_initHp;

	protected int m_oldHpMax;

	private LogicEventCategory _0024Go = LogicEventCategory.LogicEventCategory_Battle;

	private int _0024ho = -1;

	protected bool m_hasExtraLifeTime;

	protected bool m_delayShieldBroken;

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compShieldCommon = m_owner._0024kgC();
		_0024Do = m_owner._0024stC();
		m_shieldConfInfo = m_compShieldCommon._0024WpC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024ptC()._0024MGC(this);
		_0024Do._0024bOC(this);
		if (m_compShieldCommon._0024VpC())
		{
			_0024eo = m_shieldConfInfo.AttachBufIdOnRestore.ToArray();
			_0024fo = m_shieldConfInfo.AttachBufIdOnBroken.ToArray();
			_0024Eo = m_shieldConfInfo.DisperseBufCategorySetId;
			_0024Fo = ((m_shieldConfInfo.RestoreInterval == -1) ? int.MaxValue : m_shieldConfInfo.RestoreInterval);
		}
		_0024eBA(p1: false);
		m_oldHpMax = _0024xkC();
		return true;
	}

	public bool _0024TkC()
	{
		return m_compShieldCommon._0024VpC();
	}

	public bool _0024ukC()
	{
		return m_curHp == 0;
	}

	public bool _0024UkC()
	{
		if (!_0024ukC())
		{
			return false;
		}
		return _0024go > m_env._0024jad();
	}

	public int _0024vkC()
	{
		if (_0024UkC())
		{
			return _0024go - m_env._0024jad();
		}
		return 0;
	}

	public int _0024VkC()
	{
		return m_curHp;
	}

	public int _0024wkC()
	{
		return m_initHp;
	}

	public void _0024WkC(int p1)
	{
		if (m_curHp != p1 && _0024ho != 0)
		{
			m_curHp = p1;
			_0024CBA();
			if (m_curHp == 0)
			{
				_0024GBA(p1: false);
			}
			else
			{
				_0024HBA();
			}
		}
	}

	public virtual int _0024xkC()
	{
		return 0;
	}

	public void _0024XkC()
	{
		int num = _0024xkC();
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
			_0024HBA();
		}
	}

	public virtual int _0024ykC(HealInfo p1)
	{
		return 0;
	}

	protected void _0024CBA()
	{
		int num = _0024xkC();
		if (m_curHp > num)
		{
			m_curHp = num;
		}
	}

	public virtual void _0024PsC(DamageInfo p1)
	{
	}

	public virtual void _0024qsC(DamageInfo p1)
	{
	}

	public virtual void _0024QsC(bool p1, int p2)
	{
	}

	protected void _0024dBA(DamageInfo p1, int p2)
	{
		if (p2 > m_curHp)
		{
			p1.m_shieldDamage = m_curHp;
			p1.m_damage = p2 - m_curHp;
		}
		else
		{
			p1.m_shieldDamage = p2;
			p1.m_damage = 0;
		}
		m_curHp -= p1.m_shieldDamage;
		if (m_curHp < 0)
		{
			m_curHp = 0;
		}
		if (_0024ukC())
		{
			m_delayShieldBroken = true;
		}
	}

	private void _0024DBA()
	{
		if (m_shieldConfInfo.RestoreInterval != -1 && _0024ukC() && m_env._0024jad() >= _0024go)
		{
			_0024EBA();
		}
	}

	private void _0024eBA(bool p1 = true)
	{
		if (m_shieldConfInfo.HpWhenBattleBegin == 0)
		{
			m_curHp = 0;
		}
		else if (m_shieldConfInfo.HpWhenBattleBegin == 1)
		{
			m_curHp = _0024xkC();
		}
		if (p1)
		{
			_0024HBA();
		}
		m_initHp = m_curHp;
	}

	private void _0024EBA()
	{
		m_curHp = _0024xkC();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024hAb();
		battleActorChar._0024Yab(battleActorChar);
		battleActorChar._0024hAb();
		for (int i = 0; i < _0024eo.Length; i++)
		{
			_0024Do._0024AHC(_0024eo[i], 1, -1, BufSrcType.ShieldApply, m_owner as BattleActorChar, null, null, null);
		}
		for (int j = 0; j < _0024fo.Length; j++)
		{
			_0024Do._0024BHC(_0024fo[j]);
		}
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Eo);
		if (configDataBufCategorySetInfo != null)
		{
			_0024Do._0024dHC(configDataBufCategorySetInfo.Categories, -1, p3: false);
		}
		_0024go = int.MaxValue;
	}

	public int _0024YkC()
	{
		return _0024ho;
	}

	protected void _0024fBA()
	{
		if (m_env._0024kEd() == m_owner)
		{
			m_hasExtraLifeTime = true;
		}
	}

	public void _0024zkC(int p1)
	{
		_0024fBA();
		if (_0024ho != p1 && _0024ho >= -1)
		{
			_0024ho = p1;
			if (_0024ho == 0 && m_curHp > 0)
			{
				m_curHp = 0;
				_0024GBA(p1: false);
			}
		}
	}

	public void _0024ZkC(int p1)
	{
		_0024fBA();
		if (_0024ho == -1 || _0024ho < 0)
		{
			return;
		}
		if (p1 >= 0)
		{
			_0024ho += p1;
			return;
		}
		int num = -p1;
		for (int i = 0; i < num; i++)
		{
			_0024FBA();
		}
		if (!_0024ukC())
		{
			_0024iBA();
		}
	}

	public void _0024aKC()
	{
		if (m_curHp > 0)
		{
			int p = -m_curHp;
			m_curHp = 0;
			_0024GBA(p1: false, p);
		}
	}

	public void _0024ZGC()
	{
		if (m_delayShieldBroken)
		{
			_0024GBA(p1: false);
		}
	}

	public void _0024FBA(bool p1 = false)
	{
		if (p1)
		{
			_0024ZGC();
		}
		if (_0024ho > 0)
		{
			if (p1 && m_hasExtraLifeTime)
			{
				m_hasExtraLifeTime = false;
			}
			else
			{
				_0024ho--;
			}
			if (_0024gBA() && m_curHp > 0)
			{
				m_curHp = 0;
				_0024GBA(p1);
			}
		}
	}

	public bool _0024gBA()
	{
		return _0024ho == 0;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.ShieldApply;
	}

	public IEnumerable<int> _0024JoC()
	{
		return _0024eo;
	}

	private LogicEventCategory _0024rsC()
	{
		return _0024Go;
	}

	LogicEventCategory ILogicEventListener._0024UPC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rsC
		return this._0024rsC();
	}

	private void _0024RsC(LogicEvent p1)
	{
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_CampStart)
		{
			_0024DBA();
		}
		else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleStart)
		{
			_0024eBA();
		}
		else if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExec && !m_compBasicCtx._0024eGC())
		{
			_0024FBA(p1: true);
			if (!_0024ukC())
			{
				_0024iBA();
			}
		}
	}

	void ILogicEventListener._0024vPC(LogicEvent p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RsC
		this._0024RsC(p1);
	}

	protected void _0024GBA(bool p1, int p2 = 0)
	{
		DebugUtility._0024VDb("[Battle][Shield] char:{0} shield broken, hpChange:{1}", m_compBasicCtx._0024wgC(), p2);
		if (!m_delayShieldBroken)
		{
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			battleActorChar._0024hAb();
			battleActorChar._0024zab(battleActorChar, p1 ? 1 : 0, p2);
			battleActorChar._0024hAb();
		}
		m_delayShieldBroken = false;
		for (int i = 0; i < _0024eo.Length; i++)
		{
			_0024Do._0024BHC(_0024eo[i]);
		}
		for (int j = 0; j < _0024fo.Length; j++)
		{
			_0024Do._0024AHC(_0024fo[j], 1, -1, BufSrcType.ShieldApply, m_owner as BattleActorChar, null, null, null);
		}
		_0024go = m_env._0024jad() + _0024Fo;
		_0024hBA();
	}

	private void _0024hBA()
	{
		_0024Do._0024phC(BufFuncType.BufFuncType_AttachBuf4SelfOnShieldBreak, p2: true);
	}

	protected void _0024HBA()
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024vAb(battleActorChar, battleActorChar._0024UGC(), battleActorChar.GetCurrHp());
	}

	protected void _0024iBA()
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024hAb();
		battleActorChar._0024Zab(battleActorChar);
		battleActorChar._0024hAb();
	}
}
