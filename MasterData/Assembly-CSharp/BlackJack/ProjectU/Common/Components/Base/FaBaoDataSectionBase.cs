using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FaBaoDataSectionBase : DataSection
{
	protected readonly FaBaoInfoUpdateCache m_fabaoCache = new FaBaoInfoUpdateCache();

	protected Dictionary<int, int> m_id2CacheIndex = new Dictionary<int, int>();

	public Dictionary<int, FaBaoLinbaoHandBookInfo> m_fabaoLinbaoHandBooks = new Dictionary<int, FaBaoLinbaoHandBookInfo>();

	[CompilerGenerated]
	private FaBaoCarryInfo _0024jTb;

	protected readonly Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> m_limitOpenInfos = new Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo>();

	public FaBaoCarryInfo CurCarryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024jTb;
		}
		[CompilerGenerated]
		set
		{
			_0024jTb = value;
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_FaBao;
	}

	public override void ClearInitedData()
	{
		m_fabaoCache._0024KNb();
		m_id2CacheIndex.Clear();
		m_fabaoLinbaoHandBooks.Clear();
		CurCarryInfo = null;
		m_limitOpenInfos.Clear();
	}

	public void _0024awc(FaBaoInfo p1)
	{
		int value = m_fabaoCache._0024GNb(p1);
		m_id2CacheIndex.Add(p1.FaBaoId, value);
	}

	public bool _0024Awc(FaBaoInfo p1)
	{
		if (_0024cwc(p1.FaBaoId) != null)
		{
			return false;
		}
		int value = m_fabaoCache._0024HNb(p1);
		m_id2CacheIndex.Add(p1.FaBaoId, value);
		_0024wHd();
		return true;
	}

	public bool _0024bwc(FaBaoInfo p1)
	{
		int p2 = _0024Dwc(p1.FaBaoId);
		UpdateCache<FaBaoInfo> updateCache = m_fabaoCache._0024kNb(p2);
		if (updateCache == null)
		{
			return false;
		}
		updateCache.Dirty = true;
		_0024wHd();
		return true;
	}

	public bool _0024Bwc(int p1)
	{
		int num = _0024Dwc(p1);
		if (num == -1)
		{
			return false;
		}
		m_fabaoCache._0024INb(num);
		m_id2CacheIndex.Remove(p1);
		_0024wHd();
		return true;
	}

	public FaBaoInfo _0024cwc(int p1)
	{
		if (m_id2CacheIndex.TryGetValue(p1, out var value))
		{
			return m_fabaoCache._0024kNb(value).Data;
		}
		return null;
	}

	public IEnumerable<FaBaoInfo> _0024Cwc()
	{
		return m_fabaoCache._0024LNb();
	}

	public void _0024dwc(FaBaoInfo p1)
	{
		int p2 = _0024Dwc(p1.FaBaoId);
		m_fabaoCache._0024kNb(p2).Dirty = true;
		_0024wHd();
	}

	private int _0024Dwc(int p1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(p1, out value))
		{
			return value;
		}
		return -1;
	}

	public Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> _0024ewc()
	{
		return m_limitOpenInfos;
	}
}
