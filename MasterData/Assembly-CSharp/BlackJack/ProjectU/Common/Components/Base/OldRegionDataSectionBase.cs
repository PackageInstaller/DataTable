using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class OldRegionDataSectionBase : DataSection
{
	protected Dictionary<int, OldRegionLevelInfo> m_passedLevelInfos = new Dictionary<int, OldRegionLevelInfo>();

	protected Dictionary<int, OldRegionCopyInfo> m_copyInfos = new Dictionary<int, OldRegionCopyInfo>();

	public List<OldRegionHighestInfo> m_highestInfos = new List<OldRegionHighestInfo>();

	[CompilerGenerated]
	private bool _0024uqb;

	public bool m_isHighestInfosInit
	{
		[CompilerGenerated]
		get
		{
			return _0024uqb;
		}
		[CompilerGenerated]
		set
		{
			_0024uqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_OldRegion;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_passedLevelInfos.Clear();
		m_copyInfos.Clear();
	}

	public bool _0024Hrc(int _1)
	{
		return m_passedLevelInfos.ContainsKey(_1);
	}

	public void _0024irc(int _1, int _1)
	{
		if (m_passedLevelInfos.TryGetValue(_1, out var value))
		{
			if (value.Score < _1)
			{
				value.Score = _1;
				_0024scd();
			}
		}
		else
		{
			m_passedLevelInfos.set_Item(_1, new OldRegionLevelInfo
			{
				Id = _1,
				Score = _1
			});
			_0024scd();
		}
	}

	public int _0024Irc(int _1)
	{
		if (m_passedLevelInfos.TryGetValue(_1, out var value))
		{
			return value.Score;
		}
		return 0;
	}

	public int _0024jrc(IEnumerable<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			num += _0024Irc(item);
		}
		return num;
	}

	public int _0024Jrc(int _1)
	{
		if (m_copyInfos.TryGetValue(_1, out var value))
		{
			return value.Score;
		}
		return 0;
	}

	public IEnumerable<int> _0024krc()
	{
		return m_passedLevelInfos.Keys;
	}

	public IEnumerable<OldRegionLevelInfo> _0024Krc()
	{
		return m_passedLevelInfos.Values;
	}

	public void _0024lrc(int _1, int _1)
	{
		if (m_copyInfos.TryGetValue(_1, out var value))
		{
			if (value.Score < _1)
			{
				value.Score = _1;
				_0024scd();
			}
		}
		else
		{
			m_copyInfos.set_Item(_1, new OldRegionCopyInfo
			{
				Id = _1,
				Score = _1
			});
			_0024scd();
		}
	}
}
