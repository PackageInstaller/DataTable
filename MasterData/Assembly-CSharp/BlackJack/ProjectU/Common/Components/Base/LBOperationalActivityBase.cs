using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBOperationalActivityBase : ILBOperationalActivityBase
{
	protected readonly OperationalActivityInfoBase m_readOnlyBase;

	protected readonly ILBOperationalActivityEnv m_env;

	protected readonly ConfigDataOperationalActivityInfo m_config;

	public LBOperationalActivityBase(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
	{
		m_readOnlyBase = p1;
		m_config = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1.ActivityId);
		m_env = p2;
	}

	public virtual void _0024Dke()
	{
		_0024Mec();
	}

	public int _0024eke()
	{
		return m_readOnlyBase.ActivityId;
	}

	public ulong _0024Eke()
	{
		return m_readOnlyBase.InstanceId;
	}

	public OperationalActivityType _0024fke()
	{
		return m_config.ActivityType;
	}

	public ConfigDataOperationalActivityInfo _0024Fke()
	{
		return m_config;
	}

	public DateTime _0024gke()
	{
		return m_readOnlyBase.OperationShowTime;
	}

	public DateTime _0024Gke()
	{
		return m_readOnlyBase.OperationStartTime;
	}

	public DateTime _0024hke()
	{
		return m_readOnlyBase.OperationEndTime;
	}

	public DateTime _0024Hke()
	{
		return m_readOnlyBase.GainRewardEndTime;
	}

	public bool _0024ike(DateTime p1)
	{
		if (_0024Gke() <= p1)
		{
			return p1 < _0024hke();
		}
		return false;
	}

	public bool _0024Ike(DateTime p1)
	{
		if (_0024Gke() <= p1)
		{
			return p1 < _0024Hke();
		}
		return false;
	}

	public bool _0024jke(DateTime p1)
	{
		return p1 >= _0024hke();
	}

	public bool _0024Jke(DateTime p1)
	{
		return p1 >= _0024Hke();
	}

	public bool _0024kke(DateTime p1)
	{
		return p1 >= _0024gke();
	}

	public bool _0024Kke(DateTime p1)
	{
		return p1 >= _0024Gke();
	}

	public virtual void _0024lke()
	{
		if (m_readOnlyBase.TriggerStatus < OperationalActivityEventTriggerStatus.Started)
		{
			DateTime p = m_env._0024ple();
			if (_0024Kke(p))
			{
				_0024tke();
			}
		}
		else if (m_readOnlyBase.TriggerStatus < OperationalActivityEventTriggerStatus.EndReminded)
		{
			_0024nec();
		}
	}

	public bool _0024Lke()
	{
		return OperationalActivityHelper._0024bkb(m_config);
	}

	public bool _0024mke()
	{
		return m_readOnlyBase.IsGMTLock;
	}

	public bool _0024Mke()
	{
		return m_readOnlyBase.IsOpen;
	}

	public virtual bool _0024nke(int p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	public virtual void _0024Nke()
	{
	}

	public OperationalActivityInfoBase _0024mec()
	{
		return m_readOnlyBase;
	}

	protected virtual void _0024tke()
	{
		m_env._0024Ble(this, OperationalActivityEventTriggerStatus.Started);
		m_env._0024cle(this);
		DebugUtility._0024VDb("AcitivityStart ID={0} Now={1}", _0024eke(), m_env._0024ple());
	}

	private void _0024Mec()
	{
		if (m_readOnlyBase.TriggerStatus == OperationalActivityEventTriggerStatus.Invalid)
		{
			if (!m_readOnlyBase.IsOpen)
			{
				m_env._0024Ble(this, OperationalActivityEventTriggerStatus.Init);
				return;
			}
			OperationalActivityEventTriggerStatus p = ((m_env._0024ple() >= m_readOnlyBase.OperationStartTime) ? OperationalActivityEventTriggerStatus.Started : OperationalActivityEventTriggerStatus.Init);
			m_env._0024Ble(this, p);
		}
	}

	private void _0024nec()
	{
		ConfigDataActivityEndRemindInfo configDataActivityEndRemindInfo = ConfigDataLoader.Instance.GetConfigDataActivityEndRemindInfo(m_readOnlyBase.ActivityId);
		if (configDataActivityEndRemindInfo == null)
		{
			return;
		}
		DateTime dateTime = m_env._0024ple();
		if (!(dateTime >= m_readOnlyBase.OperationEndTime))
		{
			int num = (int)Math.Ceiling((m_readOnlyBase.OperationEndTime - dateTime).TotalHours);
			if (configDataActivityEndRemindInfo.BeginTime >= num && num > configDataActivityEndRemindInfo.EndTime)
			{
				m_env._0024Ble(this, OperationalActivityEventTriggerStatus.EndReminded);
				m_env._0024Cle(this, configDataActivityEndRemindInfo.MailTemplateId);
				DebugUtility._0024VDb("MailReminded ID={0} Now={1}", _0024eke(), dateTime);
			}
		}
	}
}
