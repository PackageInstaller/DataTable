using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DataStatisticsDataContainerBase : IDataStatisticsDataContainerBase
{
	protected DataStatisticsDataSectionBase m_dsBase;

	public virtual void _0024Wqe(DataStatisticsDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024Mqe(StatisticalDataType _1, int _1)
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
		m_dsBase._0024scd();
	}

	public void _0024nqe(StatisticalDataType _1, int _1, int _1)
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
		m_dsBase._0024scd();
	}

	public void _0024Nqe(StatisticalDataType _1, long _1)
	{
		if (!m_dsBase.m_singleData.ContainsKey(_1))
		{
			m_dsBase.m_singleData.Add(_1, _1);
		}
		else
		{
			m_dsBase.m_singleData.set_Item(_1, _1);
		}
		m_dsBase._0024scd();
	}

	public void _0024oqe(StatisticalDataType _1, int _1, long _1)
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
		m_dsBase._0024scd();
	}

	public long _0024Oqe(StatisticalDataType _1)
	{
		if (m_dsBase.m_singleData.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0L;
	}

	public long _0024pqe(StatisticalDataType _1)
	{
		if (m_dsBase.m_dailySingleData.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0L;
	}

	public long _0024Pqe(StatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_keyValueData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public long _0024qqe(StatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_dailyKeyValueData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public void _0024Qqe()
	{
		m_dsBase.m_dailySingleData.Clear();
		m_dsBase.m_dailyKeyValueData.Clear();
		m_dsBase._0024scd();
	}

	public void _0024rqe(StatisticalDataType _1)
	{
		m_dsBase.m_dailySingleData.set_Item(_1, 0L);
		m_dsBase._0024scd();
	}

	public void _0024Rqe(StatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_dailyKeyValueData.TryGetValue(_1, out var value))
		{
			value.set_Item(_1, 0L);
			m_dsBase._0024scd();
		}
	}

	public void _0024sqe(StatisticalDataType _1)
	{
		if (m_dsBase.m_singleData.ContainsKey(_1))
		{
			m_dsBase.m_singleData.set_Item(_1, 0L);
		}
	}

	public void _0024Sqe(StatisticalDataType _1)
	{
		if (m_dsBase.m_keyValueData.ContainsKey(_1))
		{
			m_dsBase.m_keyValueData.get_Item(_1).Clear();
		}
	}

	public void _0024tqe(int _1, CharStatisticalDataType _1, int _1)
	{
		long num = _0024uqe(_1, _1);
		_0024vqe(_1, _1, num + _1);
	}

	public void _0024Tqe(int _1, CharStatisticalDataType _1, int _1, int _1)
	{
		long num = _0024Uqe(_1, _1, _1);
		_0024Vqe(_1, _1, _1, num + _1);
	}

	public long _0024uqe(int _1, CharStatisticalDataType _1)
	{
		if (m_dsBase.m_characterData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public long _0024Uqe(int _1, CharStatisticalDataType _1, int _1)
	{
		if (m_dsBase.m_characterKeyValueData.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2) && value2.TryGetValue(_1, out var value3))
		{
			return value3;
		}
		return 0L;
	}

	public void _0024vqe(int _1, CharStatisticalDataType _1, long _1)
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
		m_dsBase._0024scd();
	}

	public void _0024Vqe(int _1, CharStatisticalDataType _1, int _1, long _1)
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
		m_dsBase._0024scd();
	}

	public void _0024wqe(int _1)
	{
		if (m_dsBase.m_characterData.ContainsKey(_1))
		{
			m_dsBase.m_characterData.Remove(_1);
		}
		if (m_dsBase.m_characterKeyValueData.ContainsKey(_1))
		{
			m_dsBase.m_characterKeyValueData.Remove(_1);
		}
		m_dsBase._0024scd();
	}
}
