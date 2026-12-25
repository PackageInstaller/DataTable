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

	private PlayCardLock _0024mQ;

	public SouShenBufBase(int p1, ISouShenBufEnv p2)
	{
		m_id = p1;
		m_env = p2;
		m_conf = ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(m_id);
		PlayCardLock playCardLock = p2._0024lXC();
		if (playCardLock._0024ElA())
		{
			_0024mQ = playCardLock;
			_0024mQ._0024flA(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				_0024mQ._0024FlA(_0024DkA);
				_0024mQ = null;
			});
		}
		_0024vwC();
	}

	public void _0024AkA(ISouShenBufOwner p1)
	{
		m_owner = p1;
	}

	public int _0024bkA()
	{
		return m_id;
	}

	public ConfigDataSouShenBufInfo _0024BkA()
	{
		return m_conf;
	}

	public ISouShenBufOwner _0024ckA()
	{
		return m_owner;
	}

	public ISouShenBufEnv _0024CkA()
	{
		return m_env;
	}

	public bool _0024dkA()
	{
		if (_0024mQ == null)
		{
			return false;
		}
		return _0024mQ._0024ElA();
	}

	private void _0024DkA()
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		_0024mQ._0024FlA(_0024DkA);
		_0024mQ = null;
	}

	protected virtual void _0024vwC()
	{
		foreach (int activeCond in m_conf.ActiveConds)
		{
			SouShenBufActiveCondBase item = SouShenBufActiveCondFactory._0024akA(ConfigDataLoader.Instance.GetConfigDataSouShenActiveCondInfo(activeCond));
			m_activeConds.Add(item);
		}
		m_activeConds.Sort();
	}

	public virtual bool _0024VwC()
	{
		foreach (SouShenBufActiveCondBase activeCond in m_activeConds)
		{
			try
			{
				if (!activeCond._0024UwC(this))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				DebugUtility._0024WDb("SouShenBufBase::CheckActiveConds exception:{0} bufFuncType:{1} bufId:{2}", ex, _0024BkA().BufType, _0024bkA());
				return false;
			}
		}
		return true;
	}

	public bool _0024ekA()
	{
		if (_0024dkA())
		{
			return false;
		}
		if (_0024FkA())
		{
			return false;
		}
		if (!_0024VwC())
		{
			return false;
		}
		return true;
	}

	public void _0024EkA(BattleEvent p1)
	{
		_0024wwC(p1);
		m_triggerCount++;
	}

	protected virtual void _0024wwC(BattleEvent p1)
	{
	}

	public virtual void _0024WwC()
	{
	}

	public virtual void _0024xwC()
	{
	}

	public bool _0024fkA()
	{
		return _0024FkA();
	}

	private bool _0024FkA()
	{
		int triggerCount = m_conf.TriggerCount;
		if (triggerCount == 0)
		{
			return false;
		}
		return m_triggerCount >= triggerCount;
	}

	public bool _0024gkA()
	{
		if (_0024ckA() == null)
		{
			return false;
		}
		if (!_0024ekA())
		{
			return false;
		}
		if (_0024BkA().BufType == SouShenBufType.SouShenBufType_Deathrattle)
		{
			return true;
		}
		if (_0024BkA().TriggerConds.Count > 0)
		{
			foreach (int triggerCond in _0024BkA().TriggerConds)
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
