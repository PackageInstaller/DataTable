using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class DataStatisticsDataContainerBase : IDataStatisticsDataContainerBase
{
	protected DataStatisticsDataSectionBase m_dsBase;

	public virtual void _0024Fye(DataStatisticsDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024VXe(StatisticalDataType p1, int p2)
	{
		if (!m_dsBase.m_singleData.ContainsKey(p1))
		{
			m_dsBase.m_singleData.Add(p1, p2);
		}
		else
		{
			m_dsBase.m_singleData.get_Item(p1) += p2;
		}
		if (!m_dsBase.m_dailySingleData.ContainsKey(p1))
		{
			m_dsBase.m_dailySingleData.Add(p1, p2);
		}
		else
		{
			m_dsBase.m_dailySingleData.get_Item(p1) += p2;
		}
		m_dsBase._0024wHd();
	}

	public void _0024wXe(StatisticalDataType p1, int p2, int p3)
	{
		if (!m_dsBase.m_keyValueData.TryGetValue(p1, out var value))
		{
			value = new Dictionary<int, long>();
			m_dsBase.m_keyValueData.Add(p1, value);
		}
		if (!value.ContainsKey(p2))
		{
			value.Add(p2, p3);
		}
		else
		{
			value.get_Item(p2) += p3;
		}
		if (!m_dsBase.m_dailyKeyValueData.TryGetValue(p1, out var value2))
		{
			value2 = new Dictionary<int, long>();
			m_dsBase.m_dailyKeyValueData.Add(p1, value2);
		}
		if (!value2.ContainsKey(p2))
		{
			value2.Add(p2, p3);
		}
		else
		{
			value2.get_Item(p2) += p3;
		}
		m_dsBase._0024wHd();
	}

	public void _0024WXe(StatisticalDataType p1, long p2)
	{
		if (!m_dsBase.m_singleData.ContainsKey(p1))
		{
			m_dsBase.m_singleData.Add(p1, p2);
		}
		else
		{
			m_dsBase.m_singleData.set_Item(p1, p2);
		}
		m_dsBase._0024wHd();
	}

	public void _0024xXe(StatisticalDataType p1, int p2, long p3)
	{
		if (!m_dsBase.m_keyValueData.TryGetValue(p1, out var value))
		{
			value = new Dictionary<int, long>();
			m_dsBase.m_keyValueData.Add(p1, value);
		}
		if (!value.ContainsKey(p2))
		{
			value.Add(p2, p3);
		}
		else
		{
			value.set_Item(p2, p3);
		}
		m_dsBase._0024wHd();
	}

	public long _0024XXe(StatisticalDataType p1)
	{
		if (m_dsBase.m_singleData.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0L;
	}

	public long _0024yXe(StatisticalDataType p1)
	{
		if (m_dsBase.m_dailySingleData.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0L;
	}

	public long _0024YXe(StatisticalDataType p1, int p2)
	{
		if (m_dsBase.m_keyValueData.TryGetValue(p1, out var value) && value.TryGetValue(p2, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public long _0024zXe(StatisticalDataType p1, int p2)
	{
		if (m_dsBase.m_dailyKeyValueData.TryGetValue(p1, out var value) && value.TryGetValue(p2, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public void _0024ZXe()
	{
		m_dsBase.m_dailySingleData.Clear();
		m_dsBase.m_dailyKeyValueData.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024aye(StatisticalDataType p1)
	{
		m_dsBase.m_dailySingleData.set_Item(p1, 0L);
		m_dsBase._0024wHd();
	}

	public void _0024Aye(StatisticalDataType p1, int p2)
	{
		if (m_dsBase.m_dailyKeyValueData.TryGetValue(p1, out var value))
		{
			value.set_Item(p2, 0L);
			m_dsBase._0024wHd();
		}
	}

	public void _0024bye(StatisticalDataType p1)
	{
		if (m_dsBase.m_singleData.ContainsKey(p1))
		{
			m_dsBase.m_singleData.set_Item(p1, 0L);
		}
	}

	public void _0024Bye(StatisticalDataType p1)
	{
		if (m_dsBase.m_keyValueData.ContainsKey(p1))
		{
			m_dsBase.m_keyValueData.get_Item(p1).Clear();
		}
	}

	public void _0024cye(int p1, CharStatisticalDataType p2, int p3)
	{
		long num = _0024dye(p1, p2);
		_0024eye(p1, p2, num + p3);
	}

	public void _0024Cye(int p1, CharStatisticalDataType p2, int p3, int p4)
	{
		long num = _0024Dye(p1, p2, p3);
		_0024Eye(p1, p2, p3, num + p4);
	}

	public long _0024dye(int p1, CharStatisticalDataType p2)
	{
		if (m_dsBase.m_characterData.TryGetValue(p1, out var value) && value.TryGetValue(p2, out var value2))
		{
			return value2;
		}
		return 0L;
	}

	public long _0024Dye(int p1, CharStatisticalDataType p2, int p3)
	{
		if (m_dsBase.m_characterKeyValueData.TryGetValue(p1, out var value) && value.TryGetValue(p2, out var value2) && value2.TryGetValue(p3, out var value3))
		{
			return value3;
		}
		return 0L;
	}

	public void _0024eye(int p1, CharStatisticalDataType p2, long p3)
	{
		Dictionary<CharStatisticalDataType, long> value = null;
		if (!m_dsBase.m_characterData.TryGetValue(p1, out value))
		{
			value = new Dictionary<CharStatisticalDataType, long>();
			m_dsBase.m_characterData.Add(p1, value);
		}
		if (!value.ContainsKey(p2))
		{
			value.Add(p2, p3);
		}
		else
		{
			value.set_Item(p2, p3);
		}
		m_dsBase._0024wHd();
	}

	public void _0024Eye(int p1, CharStatisticalDataType p2, int p3, long p4)
	{
		Dictionary<CharStatisticalDataType, Dictionary<int, long>> value = null;
		if (!m_dsBase.m_characterKeyValueData.TryGetValue(p1, out value))
		{
			value = new Dictionary<CharStatisticalDataType, Dictionary<int, long>>();
			m_dsBase.m_characterKeyValueData.Add(p1, value);
		}
		if (!value.TryGetValue(p2, out var value2))
		{
			value2 = new Dictionary<int, long>();
			value.Add(p2, value2);
		}
		if (!value2.ContainsKey(p3))
		{
			value2.Add(p3, p4);
		}
		else
		{
			value2.set_Item(p3, p4);
		}
		m_dsBase._0024wHd();
	}

	public void _0024fye(int p1)
	{
		if (m_dsBase.m_characterData.ContainsKey(p1))
		{
			m_dsBase.m_characterData.Remove(p1);
		}
		if (m_dsBase.m_characterKeyValueData.ContainsKey(p1))
		{
			m_dsBase.m_characterKeyValueData.Remove(p1);
		}
		m_dsBase._0024wHd();
	}
}
