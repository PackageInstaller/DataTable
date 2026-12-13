using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBOperationalActivityBase : ILBOperationalActivityBase
{
	protected readonly OperationalActivityInfoBase m_readOnlyBase;

	protected readonly ILBOperationalActivityEnv m_env;

	protected readonly ConfigDataOperationalActivityInfo m_config;

	public LBOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
	{
		m_readOnlyBase = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.ActivityId);
		m_env = _1;
	}

	public virtual void _0024CCe()
	{
		_0024zAc();
	}

	public int _0024dCe()
	{
		return m_readOnlyBase.ActivityId;
	}

	public ulong _0024DCe()
	{
		return m_readOnlyBase.InstanceId;
	}

	public OperationalActivityType _0024eCe()
	{
		return m_config.ActivityType;
	}

	public ConfigDataOperationalActivityInfo _0024ECe()
	{
		return m_config;
	}

	public DateTime _0024fCe()
	{
		return m_readOnlyBase.OperationShowTime;
	}

	public DateTime _0024FCe()
	{
		return m_readOnlyBase.OperationStartTime;
	}

	public DateTime _0024gCe()
	{
		return m_readOnlyBase.OperationEndTime;
	}

	public DateTime _0024GCe()
	{
		return m_readOnlyBase.GainRewardEndTime;
	}

	public bool _0024hCe(DateTime _1)
	{
		if (_0024FCe() <= _1)
		{
			return _1 < _0024gCe();
		}
		return false;
	}

	public bool _0024HCe(DateTime _1)
	{
		if (_0024FCe() <= _1)
		{
			return _1 < _0024GCe();
		}
		return false;
	}

	public bool _0024iCe(DateTime _1)
	{
		return _1 >= _0024gCe();
	}

	public bool _0024ICe(DateTime _1)
	{
		return _1 >= _0024GCe();
	}

	public bool _0024jCe(DateTime _1)
	{
		return _1 >= _0024fCe();
	}

	public bool _0024JCe(DateTime _1)
	{
		return _1 >= _0024FCe();
	}

	public virtual void _0024kCe()
	{
		if (m_readOnlyBase.TriggerStatus < OperationalActivityEventTriggerStatus.Started)
		{
			DateTime dateTime = m_env._0024oDe();
			if (_0024JCe(dateTime))
			{
				_0024sCe();
			}
		}
		else if (m_readOnlyBase.TriggerStatus < OperationalActivityEventTriggerStatus.EndReminded)
		{
			_0024ZAc();
		}
	}

	public bool _0024KCe()
	{
		return OperationalActivityHelper._0024Rjb(m_config);
	}

	public bool _0024lCe()
	{
		return m_readOnlyBase.IsGMTLock;
	}

	public bool _0024LCe()
	{
		return m_readOnlyBase.IsOpen;
	}

	public virtual bool _0024mCe(int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public virtual void _0024MCe()
	{
	}

	public OperationalActivityInfoBase _0024YAc()
	{
		return m_readOnlyBase;
	}

	protected virtual void _0024sCe()
	{
		m_env._0024ADe(this, OperationalActivityEventTriggerStatus.Started);
		m_env._0024bDe(this);
		DebugUtility._0024Odb("AcitivityStart ID={0} Now={1}", _0024dCe(), m_env._0024oDe());
	}

	private void _0024zAc()
	{
		if (m_readOnlyBase.TriggerStatus == OperationalActivityEventTriggerStatus.Invalid)
		{
			if (!m_readOnlyBase.IsOpen)
			{
				m_env._0024ADe(this, OperationalActivityEventTriggerStatus.Init);
				return;
			}
			OperationalActivityEventTriggerStatus operationalActivityEventTriggerStatus = ((m_env._0024oDe() >= m_readOnlyBase.OperationStartTime) ? OperationalActivityEventTriggerStatus.Started : OperationalActivityEventTriggerStatus.Init);
			m_env._0024ADe(this, operationalActivityEventTriggerStatus);
		}
	}

	private void _0024ZAc()
	{
		ConfigDataActivityEndRemindInfo configDataActivityEndRemindInfo = ConfigDataLoader.Instance.GetConfigDataActivityEndRemindInfo(m_readOnlyBase.ActivityId);
		if (configDataActivityEndRemindInfo == null)
		{
			return;
		}
		DateTime dateTime = m_env._0024oDe();
		if (!(dateTime >= m_readOnlyBase.OperationEndTime))
		{
			int num = (int)Math.Ceiling((m_readOnlyBase.OperationEndTime - dateTime).TotalHours);
			if (configDataActivityEndRemindInfo.BeginTime >= num && num > configDataActivityEndRemindInfo.EndTime)
			{
				m_env._0024ADe(this, OperationalActivityEventTriggerStatus.EndReminded);
				m_env._0024BDe(this, configDataActivityEndRemindInfo.MailTemplateId);
				DebugUtility._0024Odb("MailReminded ID={0} Now={1}", _0024dCe(), dateTime);
			}
		}
	}
}
