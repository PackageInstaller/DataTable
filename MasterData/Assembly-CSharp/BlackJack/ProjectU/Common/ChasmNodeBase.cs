using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class ChasmNodeBase : IChasmNodeBase
{
	protected int m_nodeId;

	protected bool m_isCompleted;

	protected IGlobalEventOfChasmBase m_owner;

	protected DateTime m_completedTime = DateTime.MinValue;

	public ChasmNodeBase(IGlobalEventOfChasmBase _1, int _1, bool _1, DateTime _1)
	{
		m_nodeId = _1;
		m_isCompleted = _1;
		m_owner = _1;
		m_completedTime = _1;
	}

	public ConfigDataChasmNodeInfo _0024pCd()
	{
		return ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(m_nodeId);
	}

	public ChasmNodeType _0024PCd()
	{
		return _0024pCd().NodeType;
	}

	public int _0024qCd()
	{
		return m_nodeId;
	}

	public bool _0024QCd()
	{
		return m_isCompleted;
	}

	public void _0024rCd(bool _1, DateTime _1)
	{
		m_isCompleted = _1;
		m_completedTime = _1;
	}

	public DateTime _0024RCd()
	{
		return m_completedTime;
	}

	public virtual bool _0024sCd()
	{
		if (_0024QCd() && _0024pCd().DropId > 0)
		{
			return true;
		}
		return false;
	}

	public DateTime? _0024SCd()
	{
		return m_owner._0024Add(this);
	}

	public List<int> _0024tCd()
	{
		return _0024pCd().EffectList;
	}

	public bool _0024TCd()
	{
		foreach (int item in _0024tCd())
		{
			ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(item);
			if (configDataGlobalEventEffectInfo != null && configDataGlobalEventEffectInfo.EffectType == GlobalEventEffectType.GlobalEventEffectType_OldRegion)
			{
				return true;
			}
		}
		return false;
	}

	public DateTime? _0024uCd()
	{
		if (!_0024QCd())
		{
			return null;
		}
		DateTime dateTime = _0024RCd();
		foreach (int item in _0024tCd())
		{
			ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(item);
			if (configDataGlobalEventEffectInfo == null || configDataGlobalEventEffectInfo.EffectType != GlobalEventEffectType.GlobalEventEffectType_OldRegion)
			{
				continue;
			}
			if (configDataGlobalEventEffectInfo.P1 == 2)
			{
				DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(dateTime);
				DateTime dateTime2 = Convert.ToDateTime($"{initialTimeInOneDay:yyyy-MM-dd} {configDataGlobalEventEffectInfo.P3}");
				if (dateTime >= dateTime2)
				{
					return dateTime2.AddDays(1.0);
				}
				return dateTime2;
			}
			return dateTime;
		}
		return null;
	}
}
