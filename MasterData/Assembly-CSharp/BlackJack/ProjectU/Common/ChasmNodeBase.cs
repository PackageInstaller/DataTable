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

	public ChasmNodeBase(IGlobalEventOfChasmBase p1, int p2, bool p3, DateTime p4)
	{
		m_nodeId = p2;
		m_isCompleted = p3;
		m_owner = p1;
		m_completedTime = p4;
	}

	public ConfigDataChasmNodeInfo _0024tid()
	{
		return ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(m_nodeId);
	}

	public ChasmNodeType _0024Tid()
	{
		return _0024tid().NodeType;
	}

	public int _0024uid()
	{
		return m_nodeId;
	}

	public bool _0024Uid()
	{
		return m_isCompleted;
	}

	public void _0024vid(bool p1, DateTime p2)
	{
		m_isCompleted = p1;
		m_completedTime = p2;
	}

	public DateTime _0024Vid()
	{
		return m_completedTime;
	}

	public virtual bool _0024wid()
	{
		if (_0024Uid() && _0024tid().DropId > 0)
		{
			return true;
		}
		return false;
	}

	public DateTime? _0024Wid()
	{
		return m_owner._0024EId(this);
	}

	public List<int> _0024xid()
	{
		return _0024tid().EffectList;
	}

	public bool _0024Xid()
	{
		foreach (int item in _0024xid())
		{
			ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(item);
			if (configDataGlobalEventEffectInfo != null && configDataGlobalEventEffectInfo.EffectType == GlobalEventEffectType.GlobalEventEffectType_OldRegion)
			{
				return true;
			}
		}
		return false;
	}

	public DateTime? _0024yid()
	{
		if (!_0024Uid())
		{
			return null;
		}
		DateTime dateTime = _0024Vid();
		foreach (int item in _0024xid())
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
