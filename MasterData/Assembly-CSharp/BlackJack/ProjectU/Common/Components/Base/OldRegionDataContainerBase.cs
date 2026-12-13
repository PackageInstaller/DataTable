using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OldRegionDataContainerBase : IOldRegionDataContainerBase
{
	private OldRegionDataSectionBase _0024bPb;

	public virtual void _0024uZd(OldRegionDataSectionBase _1)
	{
		_0024bPb = _1;
	}

	public bool _0024owe(int _1)
	{
		return _0024bPb._0024Hrc(_1);
	}

	public int _0024Owe(int _1)
	{
		return _0024bPb._0024Irc(_1);
	}

	public int _0024pwe(IEnumerable<int> _1)
	{
		return _0024bPb._0024jrc(_1);
	}

	public int _0024qwe(int _1)
	{
		return _0024bPb._0024Jrc(_1);
	}

	public void _0024Qwe(int _1, int _1)
	{
		_0024bPb._0024lrc(_1, _1);
	}

	public void _0024Pwe(int _1, int _1)
	{
		_0024bPb._0024irc(_1, _1);
	}

	public void _0024rwe()
	{
		_0024bPb.m_highestInfos.Clear();
		_0024bPb._0024scd();
	}

	public OldRegionHighestInfo _0024Rwe(OldRegionCopyBattleType _1)
	{
		return _0024bPb.m_highestInfos.Find((OldRegionHighestInfo oldRegionHighestInfo) => oldRegionHighestInfo.Type == _1);
	}

	public void _0024swe(OldRegionCopyBattleType _1, int _1)
	{
		_0024lpc(_1);
		_0024Rwe(_1).Score = _1;
		_0024bPb._0024scd();
	}

	public void _0024Swe(OldRegionCopyBattleType _1, IEnumerable<int> _1)
	{
		_0024lpc(_1);
		bool flag = false;
		OldRegionHighestInfo oldRegionHighestInfo = _0024Rwe(_1);
		foreach (int item in _1)
		{
			if (!oldRegionHighestInfo.BattleAchievementIndexes.Contains(item))
			{
				oldRegionHighestInfo.BattleAchievementIndexes.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			_0024bPb._0024scd();
		}
	}

	public bool _0024twe()
	{
		return _0024bPb.m_isHighestInfosInit;
	}

	public void _0024Twe(bool _1)
	{
		_0024bPb.m_isHighestInfosInit = _1;
		_0024bPb._0024scd();
	}

	public IEnumerable<OldRegionLevelInfo> _0024uwe()
	{
		return _0024bPb._0024Krc();
	}

	protected void _0024lpc(OldRegionCopyBattleType _1)
	{
		if (_0024Rwe(_1) == null)
		{
			_0024bPb.m_highestInfos.Add(new OldRegionHighestInfo(_1));
			_0024bPb._0024scd();
		}
	}
}
