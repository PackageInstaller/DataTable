using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufBase
{
	protected int m_id;

	protected ISouShenBufOwner m_owner;

	protected ISouShenBufEnv m_env;

	protected ConfigDataSouShenBufInfo m_conf;

	protected readonly List<SouShenBufActiveCondBase> m_activeConds = new List<SouShenBufActiveCondBase>();

	protected int m_triggerCount;

	private PlayCardLock _0024cQ;

	public SouShenBufBase(int _1, ISouShenBufEnv _1)
	{
		m_id = _1;
		m_env = _1;
		m_conf = ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(m_id);
		PlayCardLock playCardLock = _1._0024KWC();
		if (playCardLock._0024OKA())
		{
			_0024cQ = playCardLock;
			_0024cQ._0024pKA(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				_0024cQ._0024PKA(_0024NJA);
				_0024cQ = null;
			});
		}
		_0024UvC();
	}

	public void _0024KJA(ISouShenBufOwner _1)
	{
		m_owner = _1;
	}

	public int _0024lJA()
	{
		return m_id;
	}

	public ConfigDataSouShenBufInfo _0024LJA()
	{
		return m_conf;
	}

	public ISouShenBufOwner _0024mJA()
	{
		return m_owner;
	}

	public ISouShenBufEnv _0024MJA()
	{
		return m_env;
	}

	public bool _0024nJA()
	{
		if (_0024cQ == null)
		{
			return false;
		}
		return _0024cQ._0024OKA();
	}

	private void _0024NJA()
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		_0024cQ._0024PKA(_0024NJA);
		_0024cQ = null;
	}

	protected virtual void _0024UvC()
	{
		foreach (int activeCond in m_conf.ActiveConds)
		{
			SouShenBufActiveCondBase item = SouShenBufActiveCondFactory._0024kJA(ConfigDataLoader.Instance.GetConfigDataSouShenActiveCondInfo(activeCond));
			m_activeConds.Add(item);
		}
		m_activeConds.Sort();
	}

	public virtual bool _0024vvC()
	{
		foreach (SouShenBufActiveCondBase activeCond in m_activeConds)
		{
			try
			{
				if (!activeCond._0024uvC(this))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				DebugUtility._0024rdb("SouShenBufBase::CheckActiveConds exception:{0} bufFuncType:{1} bufId:{2}", ex, _0024LJA().BufType, _0024lJA());
				return false;
			}
		}
		return true;
	}

	public bool _0024oJA()
	{
		if (_0024nJA())
		{
			return false;
		}
		if (_0024PJA())
		{
			return false;
		}
		if (!_0024vvC())
		{
			return false;
		}
		return true;
	}

	public void _0024OJA(BattleEvent _1)
	{
		_0024VvC(_1);
		m_triggerCount++;
	}

	protected virtual void _0024VvC(BattleEvent _1)
	{
	}

	public virtual void _0024wvC()
	{
	}

	public virtual void _0024WvC()
	{
	}

	public bool _0024pJA()
	{
		return _0024PJA();
	}

	private bool _0024PJA()
	{
		int triggerCount = m_conf.TriggerCount;
		if (triggerCount == 0)
		{
			return false;
		}
		return m_triggerCount >= triggerCount;
	}

	public bool _0024qJA()
	{
		if (_0024mJA() == null)
		{
			return false;
		}
		if (!_0024oJA())
		{
			return false;
		}
		if (_0024LJA().BufType == SouShenBufType.SouShenBufType_Deathrattle)
		{
			return true;
		}
		if (_0024LJA().TriggerConds.Count > 0)
		{
			foreach (int triggerCond in _0024LJA().TriggerConds)
			{
				if (ConfigDataLoader.Instance.GetConfigDataSouShenTriggerCondInfo(triggerCond).TriggerStage == SouShenTriggerStage.SouShenTriggerStage_BufOwnerDead)
				{
					return true;
				}
			}
		}
		return false;
	}
}
