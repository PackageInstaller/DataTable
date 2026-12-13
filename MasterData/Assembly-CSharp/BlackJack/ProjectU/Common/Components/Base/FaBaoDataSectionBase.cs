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
	private FaBaoCarryInfo _0024Mtb;

	protected readonly Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> m_limitOpenInfos = new Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo>();

	public FaBaoCarryInfo CurCarryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Mtb;
		}
		[CompilerGenerated]
		set
		{
			_0024Mtb = value;
		}
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_FaBao;
	}

	public override void ClearInitedData()
	{
		m_fabaoCache._0024Enb();
		m_id2CacheIndex.Clear();
		m_fabaoLinbaoHandBooks.Clear();
		CurCarryInfo = null;
		m_limitOpenInfos.Clear();
	}

	public void _0024fvc(FaBaoInfo _1)
	{
		int value = m_fabaoCache._0024Anb(_1);
		m_id2CacheIndex.Add(_1.FaBaoId, value);
	}

	public bool _0024Fvc(FaBaoInfo _1)
	{
		if (_0024hvc(_1.FaBaoId) != null)
		{
			return false;
		}
		int value = m_fabaoCache._0024Bnb(_1);
		m_id2CacheIndex.Add(_1.FaBaoId, value);
		_0024uGd();
		return true;
	}

	public bool _0024gvc(FaBaoInfo _1)
	{
		int num = _0024Ivc(_1.FaBaoId);
		UpdateCache<FaBaoInfo> updateCache = m_fabaoCache._0024enb(num);
		if (updateCache == null)
		{
			return false;
		}
		updateCache.Dirty = true;
		_0024uGd();
		return true;
	}

	public bool _0024Gvc(int _1)
	{
		int num = _0024Ivc(_1);
		if (num == -1)
		{
			return false;
		}
		m_fabaoCache._0024Cnb(num);
		m_id2CacheIndex.Remove(_1);
		_0024uGd();
		return true;
	}

	public FaBaoInfo _0024hvc(int _1)
	{
		if (m_id2CacheIndex.TryGetValue(_1, out var value))
		{
			return m_fabaoCache._0024enb(value).Data;
		}
		return null;
	}

	public IEnumerable<FaBaoInfo> _0024Hvc()
	{
		return m_fabaoCache._0024Fnb();
	}

	public void _0024ivc(FaBaoInfo _1)
	{
		int num = _0024Ivc(_1.FaBaoId);
		m_fabaoCache._0024enb(num).Dirty = true;
		_0024uGd();
	}

	private int _0024Ivc(int _1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(_1, out value))
		{
			return value;
		}
		return -1;
	}

	public Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> _0024jvc()
	{
		return m_limitOpenInfos;
	}
}
