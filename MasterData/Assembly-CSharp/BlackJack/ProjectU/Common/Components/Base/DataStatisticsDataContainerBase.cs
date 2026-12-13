using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DataStatisticsDataContainerBase : IDataStatisticsDataContainerBase
{
	protected DataStatisticsDataSectionBase m_dsBase;

	public virtual void _0024QWe(DataStatisticsDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024GWe(StatisticalDataType _1, int _1)
	{
		if (!m_dsBase.m_singleData.ContainsKey(_1))
		{
			m_dsBase.m_singleData.Add(_1, _1);
		}
		else
		{
			m_dsBase.m_singleData.get_Item(_1) += _1;
		}
		if (!m_dsBase.m_dailySingleData.ContainsKey(_1))
		{
			m_dsBase.m_dailySingleData.Add(_1, _1);
		}
		else
		{
			m_dsBase.m_dailySingleData.get_Item(_1) += _1;
		}
		m_dsBase._0024uGd();
	}

	public void _0024hWe(StatisticalDataType _1, int _1, int _1)
	{
		if (!m_dsBase.m_keyValueData.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, long>();
			m_dsBase.m_keyValueData.Add(_1, value);
		}
		if (!value.ContainsKey(_1))
		{
			value.Add(_1, _1);
		}
		else
		{
			value.get_Item(_1) += _1;
		}
		if (!m_dsBase.m_dailyKeyValueData.TryGetValue(_1, out var value2))
		{
			value2 = new Dictionary<int, long>();
			m_dsBase.m_dailyKeyValueData.Add(_1, value2);
		}
		if (!value2.ContainsKey(_1))
		{
			value2.Add(_1, _1);
		}
		else
		{
			value2.get_Item(_1) += _1;
		}
		m_dsBase._0024uGd();
	}

	public void _0024HWe(StatisticalDataType _1, long _1)
	{
		if (!m_dsBase.m_singleData.ContainsKey(_1))
		{
			m_dsBase.m_singleData.Add(_1, _1);
		}
		else
		{
			m_dsBase.m_singleData.set_Item(_1, _1);
		}
		m_dsBase._0024uGd();
	}

	public void _0024iWe(StatisticalDataType _1, int _1, long _1)
	{
		if (!m_dsBase.m_keyValueData.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, long>();
			m_dsBase.m_keyValueData.Add(_1, value);
		}
		if (!value.ContainsKey(_1))
		{
			value.Add(_1, _1);
		}
		else
		{
			value.set_Item(_1, _1);
		}
		m_dsBase._0024uGd();
	}

	public long _0024IWe(StatisticalDataType _1)
	{
		if (m_dsBase.m_singleData.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0L;
	}

	public long _0024jWe(StatisticalDataType _1)
	{
		if (m_dsBase.m_dailySingleData.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0L;
	}

	public long _0024JWe(StatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_keyValueData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public long _0024kWe(StatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_dailyKeyValueData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public void _0024KWe()
	{
		m_dsBase.m_dailySingleData.Clear();
		m_dsBase.m_dailyKeyValueData.Clear();
		m_dsBase._0024uGd();
	}

	public void _0024lWe(StatisticalDataType _1)
	{
		m_dsBase.m_dailySingleData.set_Item(_1, 0L);
		m_dsBase._0024uGd();
	}

	public void _0024LWe(StatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_dailyKeyValueData.TryGetValue(_1, out var value))
		{
			value.set_Item(_1, 0L);
			m_dsBase._0024uGd();
		}
	}

	public void _0024mWe(StatisticalDataType _1)
	{
		if (m_dsBase.m_singleData.ContainsKey(_1))
		{
			m_dsBase.m_singleData.set_Item(_1, 0L);
		}
	}

	public void _0024MWe(StatisticalDataType _1)
	{
		if (m_dsBase.m_keyValueData.ContainsKey(_1))
		{
			m_dsBase.m_keyValueData.get_Item(_1).Clear();
		}
	}

	public void _0024nWe(int _1, CharStatisticalDataType _1, int _1)
	{
		long num = _0024oWe(_1, _1);
		_0024pWe(_1, _1, num + _1);
	}

	public void _0024NWe(int _1, CharStatisticalDataType _1, int _1, int _1)
	{
		long num = _0024OWe(_1, _1, _1);
		_0024PWe(_1, _1, _1, num + _1);
	}

	public long _0024oWe(int _1, CharStatisticalDataType _1)
	{
		if (m_dsBase.m_characterData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public long _0024OWe(int _1, CharStatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_characterKeyValueData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2) && value2.TryGetValue(_1, out var value3))
		{
			return value3;
		}
		return 0L;
	}

	public void _0024pWe(int _1, CharStatisticalDataType _1, long _1)
	{
		Dictionary<CharStatisticalDataType, long> value = null;
		if (!m_dsBase.m_characterData.TryGetValue(_1, out value))
		{
			value = new Dictionary<CharStatisticalDataType, long>();
			m_dsBase.m_characterData.Add(_1, value);
		}
		if (!value.ContainsKey(_1))
		{
			value.Add(_1, _1);
		}
		else
		{
			value.set_Item(_1, _1);
		}
		m_dsBase._0024uGd();
	}

	public void _0024PWe(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		Dictionary<CharStatisticalDataType, Dictionary<int, long>> value = null;
		if (!m_dsBase.m_characterKeyValueData.TryGetValue(_1, out value))
		{
			value = new Dictionary<CharStatisticalDataType, Dictionary<int, long>>();
			m_dsBase.m_characterKeyValueData.Add(_1, value);
		}
		if (!value.TryGetValue(_1, out var value2))
		{
			value2 = new Dictionary<int, long>();
			value.Add(_1, value2);
		}
		if (!value2.ContainsKey(_1))
		{
			value2.Add(_1, _1);
		}
		else
		{
			value2.set_Item(_1, _1);
		}
		m_dsBase._0024uGd();
	}

	public void _0024qWe(int _1)
	{
		if (m_dsBase.m_characterData.ContainsKey(_1))
		{
			m_dsBase.m_characterData.Remove(_1);
		}
		if (m_dsBase.m_characterKeyValueData.ContainsKey(_1))
		{
			m_dsBase.m_characterKeyValueData.Remove(_1);
		}
		m_dsBase._0024uGd();
	}
}
