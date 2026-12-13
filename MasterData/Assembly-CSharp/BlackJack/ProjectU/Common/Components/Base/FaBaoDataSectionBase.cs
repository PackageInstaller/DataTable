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
	private FaBaoCarryInfo _0024qqb;

	protected readonly Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> m_limitOpenInfos = new Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo>();

	public FaBaoCarryInfo CurCarryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024qqb;
		}
		[CompilerGenerated]
		set
		{
			_0024qqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_FaBao;
	}

	public override void ClearInitedData()
	{
		m_fabaoCache._0024bnb();
		m_id2CacheIndex.Clear();
		m_fabaoLinbaoHandBooks.Clear();
		CurCarryInfo = null;
		m_limitOpenInfos.Clear();
	}

	public void _0024kQc(FaBaoInfo _1)
	{
		int value = m_fabaoCache._0024xMb(_1);
		m_id2CacheIndex.Add(_1.FaBaoId, value);
	}

	public bool _0024KQc(FaBaoInfo _1)
	{
		if (_0024mQc(_1.FaBaoId) != null)
		{
			return false;
		}
		int value = m_fabaoCache._0024yMb(_1);
		m_id2CacheIndex.Add(_1.FaBaoId, value);
		_0024scd();
		return true;
	}

	public bool _0024lQc(FaBaoInfo _1)
	{
		int num = _0024NQc(_1.FaBaoId);
		UpdateCache<FaBaoInfo> updateCache = m_fabaoCache._0024Anb(num);
		if (updateCache == null)
		{
			return false;
		}
		updateCache.Dirty = true;
		_0024scd();
		return true;
	}

	public bool _0024LQc(int _1)
	{
		int num = _0024NQc(_1);
		if (num == -1)
		{
			return false;
		}
		m_fabaoCache._0024zMb(num);
		m_id2CacheIndex.Remove(_1);
		_0024scd();
		return true;
	}

	public FaBaoInfo _0024mQc(int _1)
	{
		if (m_id2CacheIndex.TryGetValue(_1, out var value))
		{
			return m_fabaoCache._0024Anb(value).Data;
		}
		return null;
	}

	public IEnumerable<FaBaoInfo> _0024MQc()
	{
		return m_fabaoCache._0024cnb();
	}

	public void _0024nQc(FaBaoInfo _1)
	{
		int num = _0024NQc(_1.FaBaoId);
		m_fabaoCache._0024Anb(num).Dirty = true;
		_0024scd();
	}

	private int _0024NQc(int _1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(_1, out value))
		{
			return value;
		}
		return -1;
	}

	public Dictionary<FaBaoActivityModeType, FaBaoModeLimitOpenInfo> _0024oQc()
	{
		return m_limitOpenInfos;
	}
}
