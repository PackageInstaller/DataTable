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

	private PlayCardLock _0024yq;

	public SouShenBufBase(int _1, ISouShenBufEnv _1)
	{
		m_id = _1;
		m_env = _1;
		m_conf = ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(m_id);
		PlayCardLock playCardLock = _1._0024isC();
		if (playCardLock._0024kKA())
		{
			_0024yq = playCardLock;
			_0024yq._0024KKA(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				_0024yq._0024lKA(_0024jJA);
				_0024yq = null;
			});
		}
		_0024sQC();
	}

	public void _0024gJA(ISouShenBufOwner _1)
	{
		m_owner = _1;
	}

	public int _0024GJA()
	{
		return m_id;
	}

	public ConfigDataSouShenBufInfo _0024hJA()
	{
		return m_conf;
	}

	public ISouShenBufOwner _0024HJA()
	{
		return m_owner;
	}

	public ISouShenBufEnv _0024iJA()
	{
		return m_env;
	}

	public bool _0024IJA()
	{
		if (_0024yq == null)
		{
			return false;
		}
		return _0024yq._0024kKA();
	}

	private void _0024jJA()
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		_0024yq._0024lKA(_0024jJA);
		_0024yq = null;
	}

	protected virtual void _0024sQC()
	{
		foreach (int activeCond in m_conf.ActiveConds)
		{
			SouShenBufActiveCondBase item = SouShenBufActiveCondFactory._0024FJA(ConfigDataLoader.Instance.GetConfigDataSouShenActiveCondInfo(activeCond));
			m_activeConds.Add(item);
		}
		m_activeConds.Sort();
	}

	public virtual bool _0024SQC()
	{
		foreach (SouShenBufActiveCondBase activeCond in m_activeConds)
		{
			try
			{
				if (!activeCond._0024RQC(this))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				DebugUtility._0024Pdb("SouShenBufBase::CheckActiveConds exception:{0} bufFuncType:{1} bufId:{2}", ex, _0024hJA().BufType, _0024GJA());
				return false;
			}
		}
		return true;
	}

	public bool _0024JJA()
	{
		if (_0024IJA())
		{
			return false;
		}
		if (_0024lJA())
		{
			return false;
		}
		if (!_0024SQC())
		{
			return false;
		}
		return true;
	}

	public void _0024kJA(BattleEvent _1)
	{
		_0024tQC(_1);
		m_triggerCount++;
	}

	protected virtual void _0024tQC(BattleEvent _1)
	{
	}

	public virtual void _0024TQC()
	{
	}

	public virtual void _0024uQC()
	{
	}

	public bool _0024KJA()
	{
		return _0024lJA();
	}

	private bool _0024lJA()
	{
		int triggerCount = m_conf.TriggerCount;
		if (triggerCount == 0)
		{
			return false;
		}
		return m_triggerCount >= triggerCount;
	}

	public bool _0024LJA()
	{
		if (_0024HJA() == null)
		{
			return false;
		}
		if (!_0024JJA())
		{
			return false;
		}
		if (_0024hJA().BufType == SouShenBufType.SouShenBufType_Deathrattle)
		{
			return true;
		}
		if (_0024hJA().TriggerConds.Count > 0)
		{
			foreach (int triggerCond in _0024hJA().TriggerConds)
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
