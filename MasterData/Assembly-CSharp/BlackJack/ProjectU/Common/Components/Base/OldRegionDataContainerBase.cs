using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OldRegionDataContainerBase : IOldRegionDataContainerBase
{
	private OldRegionDataSectionBase _0024uSb;

	public virtual void _0024TFD(OldRegionDataSectionBase p1)
	{
		_0024uSb = p1;
	}

	public bool _0024neE(int p1)
	{
		return _0024uSb._0024Xwc(p1);
	}

	public int _0024NeE(int p1)
	{
		return _0024uSb._0024Ywc(p1);
	}

	public int _0024oeE(IEnumerable<int> p1)
	{
		return _0024uSb._0024zwc(p1);
	}

	public int _0024peE(int p1)
	{
		return _0024uSb._0024Zwc(p1);
	}

	public void _0024PeE(int p1, int p2)
	{
		_0024uSb._0024bWc(p1, p2);
	}

	public void _0024OeE(int p1, int p2)
	{
		_0024uSb._0024ywc(p1, p2);
	}

	public void _0024qeE()
	{
		_0024uSb.m_highestInfos.Clear();
		_0024uSb._0024wHd();
	}

	public OldRegionHighestInfo _0024QeE(OldRegionCopyBattleType p1)
	{
		return _0024uSb.m_highestInfos.Find((OldRegionHighestInfo oldRegionHighestInfo) => oldRegionHighestInfo.Type == p1);
	}

	public void _0024reE(OldRegionCopyBattleType p1, int p2)
	{
		_0024ZTc(p1);
		_0024QeE(p1).Score = p2;
		_0024uSb._0024wHd();
	}

	public void _0024ReE(OldRegionCopyBattleType p1, IEnumerable<int> p2)
	{
		_0024ZTc(p1);
		bool flag = false;
		OldRegionHighestInfo oldRegionHighestInfo = _0024QeE(p1);
		foreach (int item in p2)
		{
			if (!oldRegionHighestInfo.BattleAchievementIndexes.Contains(item))
			{
				oldRegionHighestInfo.BattleAchievementIndexes.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			_0024uSb._0024wHd();
		}
	}

	public bool _0024seE()
	{
		return _0024uSb.m_isHighestInfosInit;
	}

	public void _0024SeE(bool p1)
	{
		_0024uSb.m_isHighestInfosInit = p1;
		_0024uSb._0024wHd();
	}

	public IEnumerable<OldRegionLevelInfo> _0024teE()
	{
		return _0024uSb._0024AWc();
	}

	protected void _0024ZTc(OldRegionCopyBattleType p1)
	{
		if (_0024QeE(p1) == null)
		{
			_0024uSb.m_highestInfos.Add(new OldRegionHighestInfo(p1));
			_0024uSb._0024wHd();
		}
	}
}
