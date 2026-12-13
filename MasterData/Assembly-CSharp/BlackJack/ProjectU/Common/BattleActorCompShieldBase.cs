using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompShieldBase(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompShield, IBattleActorComp, ICommonActorComp, IBattleActorShield, IBufProvider, ILogicEventListener
{
	protected ICommonActorCompShield m_compShieldCommon;

	private IBattleActorCompBufContainer _0024Co;

	protected ConfigDataBattleActorShieldInfo m_shieldConfInfo;

	private int[] _0024do;

	private int _0024Do;

	private int[] _0024eo;

	private int _0024Eo;

	private int _0024fo;

	protected int m_curHp;

	protected int m_initHp;

	protected int m_oldHpMax;

	private LogicEventCategory _0024Fo = LogicEventCategory.LogicEventCategory_Battle;

	private int _0024go = -1;

	protected bool m_hasExtraLifeTime;

	protected bool m_delayShieldBroken;

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compShieldCommon = m_owner._0024SAC();
		_0024Co = m_owner._0024WNC();
		m_shieldConfInfo = m_compShieldCommon._0024BkC();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024TNC()._0024vbC(this);
		_0024Co._0024gjC(this);
		if (m_compShieldCommon._0024AkC())
		{
			_0024do = m_shieldConfInfo.AttachBufIdOnRestore.ToArray();
			_0024eo = m_shieldConfInfo.AttachBufIdOnBroken.ToArray();
			_0024Do = m_shieldConfInfo.DisperseBufCategorySetId;
			_0024Eo = ((m_shieldConfInfo.RestoreInterval == -1) ? int.MaxValue : m_shieldConfInfo.RestoreInterval);
		}
		_0024BBA(_1: false);
		m_oldHpMax = _0024dfC();
		return true;
	}

	public bool _0024ZEC()
	{
		return m_compShieldCommon._0024AkC();
	}

	public bool _0024afC()
	{
		return m_curHp == 0;
	}

	public bool _0024AfC()
	{
		if (!_0024afC())
		{
			return false;
		}
		return _0024fo > m_env._0024gUC();
	}

	public int _0024bfC()
	{
		if (_0024AfC())
		{
			return _0024fo - m_env._0024gUC();
		}
		return 0;
	}

	public int _0024BfC()
	{
		return m_curHp;
	}

	public int _0024cfC()
	{
		return m_initHp;
	}

	public void _0024CfC(int _1)
	{
		if (m_curHp != _1 && _0024go != 0)
		{
			m_curHp = _1;
			_0024aBA();
			if (m_curHp == 0)
			{
				_0024eBA(false);
			}
			else
			{
				_0024fBA();
			}
		}
	}

	public virtual int _0024dfC()
	{
		return 0;
	}

	public void _0024DfC()
	{
		int num = _0024dfC();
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
			_0024fBA();
		}
	}

	public virtual int _0024efC(HealInfo _1)
	{
		return 0;
	}

	protected void _0024aBA()
	{
		int num = _0024dfC();
		if (m_curHp > num)
		{
			m_curHp = num;
		}
	}

	public virtual void _0024UMC(DamageInfo _1)
	{
	}

	public virtual void _0024vMC(DamageInfo _1)
	{
	}

	public virtual void _0024VMC(bool _1, int _1)
	{
	}

	protected void _0024ABA(DamageInfo _1, int _1)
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
		if (_0024afC())
		{
			m_delayShieldBroken = true;
		}
	}

	private void _0024bBA()
	{
		if (m_shieldConfInfo.RestoreInterval != -1 && _0024afC() && m_env._0024gUC() >= _0024fo)
		{
			_0024cBA();
		}
	}

	private void _0024BBA(bool _1 = true)
	{
		if (m_shieldConfInfo.HpWhenBattleBegin == 0)
		{
			m_curHp = 0;
		}
		else if (m_shieldConfInfo.HpWhenBattleBegin == 1)
		{
			m_curHp = _0024dfC();
		}
		if (_1)
		{
			_0024fBA();
		}
		m_initHp = m_curHp;
	}

	private void _0024cBA()
	{
		m_curHp = _0024dfC();
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024bab();
		battleActorChar._0024SZA(battleActorChar);
		battleActorChar._0024bab();
		for (int i = 0; i < _0024do.Length; i++)
		{
			_0024Co._0024jcC(_0024do[i], 1, -1, BufSrcType.ShieldApply, m_owner as BattleActorChar, null, null, null);
		}
		for (int j = 0; j < _0024eo.Length; j++)
		{
			_0024Co._0024kcC(_0024eo[j]);
		}
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Do);
		if (configDataBufCategorySetInfo != null)
		{
			_0024Co._0024LcC(configDataBufCategorySetInfo.Categories, -1, _1: false, null, _1: false);
		}
		_0024fo = int.MaxValue;
	}

	public int _0024EfC()
	{
		return _0024go;
	}

	protected void _0024CBA()
	{
		if (m_env._0024gzC() == m_owner)
		{
			m_hasExtraLifeTime = true;
		}
	}

	public void _0024ffC(int _1)
	{
		_0024CBA();
		if (_0024go != _1 && _0024go >= -1)
		{
			_0024go = _1;
			if (_0024go == 0 && m_curHp > 0)
			{
				m_curHp = 0;
				_0024eBA(false);
			}
		}
	}

	public void _0024FfC(int _1)
	{
		_0024CBA();
		if (_0024go == -1 || _0024go < 0)
		{
			return;
		}
		if (_1 >= 0)
		{
			_0024go += _1;
			return;
		}
		int num = -_1;
		for (int i = 0; i < num; i++)
		{
			_0024dBA();
		}
		if (!_0024afC())
		{
			_0024FBA();
		}
	}

	public void _0024gfC()
	{
		if (m_curHp > 0)
		{
			int num = -m_curHp;
			m_curHp = 0;
			_0024eBA(_1: false, num);
		}
	}

	public void _0024iBC()
	{
		if (m_delayShieldBroken)
		{
			_0024eBA(false);
		}
	}

	public void _0024dBA(bool _1 = false)
	{
		if (_1)
		{
			_0024iBC();
		}
		if (_0024go > 0)
		{
			if (_1 && m_hasExtraLifeTime)
			{
				m_hasExtraLifeTime = false;
			}
			else
			{
				_0024go--;
			}
			if (_0024DBA() && m_curHp > 0)
			{
				m_curHp = 0;
				_0024eBA(_1);
			}
		}
	}

	public bool _0024DBA()
	{
		return _0024go == 0;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.ShieldApply;
	}

	public IEnumerable<int> _0024OIC()
	{
		return _0024do;
	}

	private LogicEventCategory _0024wMC()
	{
		return _0024Fo;
	}

	LogicEventCategory ILogicEventListener._0024ZkC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wMC
		return this._0024wMC();
	}

	private void _0024WMC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_CampStart)
		{
			_0024bBA();
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_BattleStart)
		{
			_0024BBA();
		}
		else if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_PostActionExec && !m_compBasicCtx._0024MbC())
		{
			_0024dBA(_1: true);
			if (!_0024afC())
			{
				_0024FBA();
			}
		}
	}

	void ILogicEventListener._0024aKC(LogicEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WMC
		this._0024WMC(_1);
	}

	protected void _0024eBA(bool _1, int _1 = 0)
	{
		DebugUtility._0024Odb("[Battle][Shield] char:{0} shield broken, hpChange:{1}", m_compBasicCtx._0024EbC(), _1);
		if (!m_delayShieldBroken)
		{
			BattleActorChar battleActorChar = m_owner as BattleActorChar;
			battleActorChar._0024bab();
			battleActorChar._0024tZA(battleActorChar, _1 ? 1 : 0, _1);
			battleActorChar._0024bab();
		}
		m_delayShieldBroken = false;
		for (int i = 0; i < _0024do.Length; i++)
		{
			_0024Co._0024kcC(_0024do[i]);
		}
		for (int j = 0; j < _0024eo.Length; j++)
		{
			_0024Co._0024jcC(_0024eo[j], 1, -1, BufSrcType.ShieldApply, m_owner as BattleActorChar, null, null, null);
		}
		_0024fo = m_env._0024gUC() + _0024Eo;
		_0024EBA();
	}

	private void _0024EBA()
	{
		_0024Co._0024XBC(BufFuncType.BufFuncType_AttachBuf4SelfOnShieldBreak, _1: true);
	}

	protected void _0024fBA()
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024pab(battleActorChar, battleActorChar._0024dBC(), battleActorChar.GetCurrHp());
	}

	protected void _0024FBA()
	{
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		battleActorChar._0024bab();
		battleActorChar._0024TZA(battleActorChar);
		battleActorChar._0024bab();
	}
}
