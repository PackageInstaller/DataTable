using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OldRegionDataContainerBase : IOldRegionDataContainerBase
{
	private OldRegionDataSectionBase _0024Xsb;

	public virtual void _0024RED(OldRegionDataSectionBase _1)
	{
		_0024Xsb = _1;
	}

	public bool _0024WCE(int _1)
	{
		return _0024Xsb._0024CVc(_1);
	}

	public int _0024xCE(int _1)
	{
		return _0024Xsb._0024DVc(_1);
	}

	public int _0024XCE(IEnumerable<int> _1)
	{
		return _0024Xsb._0024eVc(_1);
	}

	public int _0024YCE(int _1)
	{
		return _0024Xsb._0024EVc(_1);
	}

	public void _0024zCE(int _1, int _1)
	{
		_0024Xsb._0024gVc(_1, _1);
	}

	public void _0024yCE(int _1, int _1)
	{
		_0024Xsb._0024dVc(_1, _1);
	}

	public void _0024ZCE()
	{
		_0024Xsb.m_highestInfos.Clear();
		_0024Xsb._0024uGd();
	}

	public OldRegionHighestInfo _0024adE(OldRegionCopyBattleType _1)
	{
		return _0024Xsb.m_highestInfos.Find((OldRegionHighestInfo oldRegionHighestInfo) => oldRegionHighestInfo.Type == _1);
	}

	public void _0024AdE(OldRegionCopyBattleType _1, int _1)
	{
		_0024ftc(_1);
		_0024adE(_1).Score = _1;
		_0024Xsb._0024uGd();
	}

	public void _0024bdE(OldRegionCopyBattleType _1, IEnumerable<int> _1)
	{
		_0024ftc(_1);
		bool flag = false;
		OldRegionHighestInfo oldRegionHighestInfo = _0024adE(_1);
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
			_0024Xsb._0024uGd();
		}
	}

	public bool _0024BdE()
	{
		return _0024Xsb.m_isHighestInfosInit;
	}

	public void _0024cdE(bool _1)
	{
		_0024Xsb.m_isHighestInfosInit = _1;
		_0024Xsb._0024uGd();
	}

	public IEnumerable<OldRegionLevelInfo> _0024CdE()
	{
		return _0024Xsb._0024FVc();
	}

	protected void _0024ftc(OldRegionCopyBattleType _1)
	{
		if (_0024adE(_1) == null)
		{
			_0024Xsb.m_highestInfos.Add(new OldRegionHighestInfo(_1));
			_0024Xsb._0024uGd();
		}
	}
}
