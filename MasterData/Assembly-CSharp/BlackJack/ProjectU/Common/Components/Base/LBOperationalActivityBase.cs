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

	public virtual void _0024OIe()
	{
		_0024Ydc();
	}

	public int _0024pIe()
	{
		return m_readOnlyBase.ActivityId;
	}

	public ulong _0024PIe()
	{
		return m_readOnlyBase.InstanceId;
	}

	public OperationalActivityType _0024qIe()
	{
		return m_config.ActivityType;
	}

	public ConfigDataOperationalActivityInfo _0024QIe()
	{
		return m_config;
	}

	public DateTime _0024rIe()
	{
		return m_readOnlyBase.OperationShowTime;
	}

	public DateTime _0024RIe()
	{
		return m_readOnlyBase.OperationStartTime;
	}

	public DateTime _0024sIe()
	{
		return m_readOnlyBase.OperationEndTime;
	}

	public DateTime _0024SIe()
	{
		return m_readOnlyBase.GainRewardEndTime;
	}

	public bool _0024tIe(DateTime _1)
	{
		if (_0024RIe() <= _1)
		{
			return _1 < _0024sIe();
		}
		return false;
	}

	public bool _0024TIe(DateTime _1)
	{
		if (_0024RIe() <= _1)
		{
			return _1 < _0024SIe();
		}
		return false;
	}

	public bool _0024uIe(DateTime _1)
	{
		return _1 >= _0024sIe();
	}

	public bool _0024UIe(DateTime _1)
	{
		return _1 >= _0024SIe();
	}

	public bool _0024vIe(DateTime _1)
	{
		return _1 >= _0024rIe();
	}

	public bool _0024VIe(DateTime _1)
	{
		return _1 >= _0024RIe();
	}

	public virtual void _0024wIe()
	{
		if (m_readOnlyBase.TriggerStatus < OperationalActivityEventTriggerStatus.Started)
		{
			DateTime dateTime = m_env._0024ake();
			if (_0024VIe(dateTime))
			{
				_0024eje();
			}
		}
		else if (m_readOnlyBase.TriggerStatus < OperationalActivityEventTriggerStatus.EndReminded)
		{
			_0024zdc();
		}
	}

	public bool _0024WIe()
	{
		return OperationalActivityHelper._0024vjb(m_config);
	}

	public bool _0024xIe()
	{
		return m_readOnlyBase.IsGMTLock;
	}

	public bool _0024XIe()
	{
		return m_readOnlyBase.IsOpen;
	}

	public virtual bool _0024yIe(int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public virtual void _0024YIe()
	{
	}

	public OperationalActivityInfoBase _0024ydc()
	{
		return m_readOnlyBase;
	}

	protected virtual void _0024eje()
	{
		m_env._0024MJe(this, OperationalActivityEventTriggerStatus.Started);
		m_env._0024nJe(this);
		DebugUtility._0024qdb("AcitivityStart ID={0} Now={1}", _0024pIe(), m_env._0024ake());
	}

	private void _0024Ydc()
	{
		if (m_readOnlyBase.TriggerStatus == OperationalActivityEventTriggerStatus.Invalid)
		{
			if (!m_readOnlyBase.IsOpen)
			{
				m_env._0024MJe(this, OperationalActivityEventTriggerStatus.Init);
				return;
			}
			OperationalActivityEventTriggerStatus operationalActivityEventTriggerStatus = ((m_env._0024ake() >= m_readOnlyBase.OperationStartTime) ? OperationalActivityEventTriggerStatus.Started : OperationalActivityEventTriggerStatus.Init);
			m_env._0024MJe(this, operationalActivityEventTriggerStatus);
		}
	}

	private void _0024zdc()
	{
		ConfigDataActivityEndRemindInfo configDataActivityEndRemindInfo = ConfigDataLoader.Instance.GetConfigDataActivityEndRemindInfo(m_readOnlyBase.ActivityId);
		if (configDataActivityEndRemindInfo == null)
		{
			return;
		}
		DateTime dateTime = m_env._0024ake();
		if (!(dateTime >= m_readOnlyBase.OperationEndTime))
		{
			int num = (int)Math.Ceiling((m_readOnlyBase.OperationEndTime - dateTime).TotalHours);
			if (configDataActivityEndRemindInfo.BeginTime >= num && num > configDataActivityEndRemindInfo.EndTime)
			{
				m_env._0024MJe(this, OperationalActivityEventTriggerStatus.EndReminded);
				m_env._0024NJe(this, configDataActivityEndRemindInfo.MailTemplateId);
				DebugUtility._0024qdb("MailReminded ID={0} Now={1}", _0024pIe(), dateTime);
			}
		}
	}
}
