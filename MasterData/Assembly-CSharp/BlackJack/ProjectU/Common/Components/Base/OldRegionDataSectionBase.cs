using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class OldRegionDataSectionBase : DataSection
{
	protected Dictionary<int, OldRegionLevelInfo> m_passedLevelInfos = new Dictionary<int, OldRegionLevelInfo>();

	protected Dictionary<int, OldRegionCopyInfo> m_copyInfos = new Dictionary<int, OldRegionCopyInfo>();

	public List<OldRegionHighestInfo> m_highestInfos = new List<OldRegionHighestInfo>();

	[CompilerGenerated]
	private bool _0024NTb;

	public bool m_isHighestInfosInit
	{
		[CompilerGenerated]
		get
		{
			return _0024NTb;
		}
		[CompilerGenerated]
		set
		{
			_0024NTb = value;
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_OldRegion;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_passedLevelInfos.Clear();
		m_copyInfos.Clear();
	}

	public bool _0024Xwc(int p1)
	{
		return m_passedLevelInfos.ContainsKey(p1);
	}

	public void _0024ywc(int p1, int p2)
	{
		if (m_passedLevelInfos.TryGetValue(p1, out var value))
		{
			if (value.Score < p2)
			{
				value.Score = p2;
				_0024wHd();
			}
		}
		else
		{
			m_passedLevelInfos.set_Item(p1, new OldRegionLevelInfo
			{
				Id = p1,
				Score = p2
			});
			_0024wHd();
		}
	}

	public int _0024Ywc(int p1)
	{
		if (m_passedLevelInfos.TryGetValue(p1, out var value))
		{
			return value.Score;
		}
		return 0;
	}

	public int _0024zwc(IEnumerable<int> p1)
	{
		int num = 0;
		foreach (int item in p1)
		{
			num += _0024Ywc(item);
		}
		return num;
	}

	public int _0024Zwc(int p1)
	{
		if (m_copyInfos.TryGetValue(p1, out var value))
		{
			return value.Score;
		}
		return 0;
	}

	public IEnumerable<int> _0024aWc()
	{
		return m_passedLevelInfos.Keys;
	}

	public IEnumerable<OldRegionLevelInfo> _0024AWc()
	{
		return m_passedLevelInfos.Values;
	}

	public void _0024bWc(int p1, int p2)
	{
		if (m_copyInfos.TryGetValue(p1, out var value))
		{
			if (value.Score < p2)
			{
				value.Score = p2;
				_0024wHd();
			}
		}
		else
		{
			m_copyInfos.set_Item(p1, new OldRegionCopyInfo
			{
				Id = p1,
				Score = p2
			});
			_0024wHd();
		}
	}
}
