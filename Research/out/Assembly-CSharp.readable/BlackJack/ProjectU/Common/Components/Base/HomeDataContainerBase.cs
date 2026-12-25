using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HomeDataContainerBase : IHomeDataContainerBase
{
	private HomeDataSectionBase _0024OSb;

	public void _0024qTc(HomeDataSectionBase p1)
	{
		_0024OSb = p1;
	}

	public void _0024pBE(HomeBuilding p1)
	{
		_0024OSb._0024Swc(p1);
		_0024OSb._0024wHd();
	}

	public IEnumerable<HomeBuilding> _0024PBE()
	{
		return _0024OSb._0024twc();
	}

	public HomeBuilding _0024qBE(int p1)
	{
		return _0024OSb._0024twc().Find((HomeBuilding homeBuilding) => homeBuilding.GetId() == p1);
	}

	public void _0024QBE(int p1, DateTime p2)
	{
		HomeBuilding homeBuilding = _0024qBE(p1);
		if (homeBuilding != null)
		{
			homeBuilding.StartUpgrade(p2);
			_0024OSb._0024wHd();
		}
	}

	public void _0024rBE(int p1)
	{
		HomeBuilding homeBuilding = _0024qBE(p1);
		if (homeBuilding != null)
		{
			homeBuilding.UpgradeComplete();
			_0024OSb._0024wHd();
		}
	}

	public void _0024RBE(int p1)
	{
		HomeBuilding homeBuilding = _0024qBE(p1);
		if (homeBuilding != null)
		{
			homeBuilding.CancelUpgrade();
			_0024OSb._0024wHd();
		}
	}

	public void _0024SBE(int p1)
	{
		HomeBuilding homeBuilding = _0024qBE(p1);
		if (homeBuilding != null)
		{
			homeBuilding.UpgradeToMax();
			_0024OSb._0024wHd();
		}
	}

	public void _0024sBE(int p1, int p2, bool p3)
	{
		if (_0024qBE(p1) is FlowerPoolHomeBuilding flowerPoolHomeBuilding)
		{
			flowerPoolHomeBuilding.GmSetNodeUnlockStatus(p2, p3);
			_0024OSb._0024wHd();
		}
	}

	public void _0024tBE(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectInfo p2)
	{
		if (_0024uBE(p1) == null)
		{
			_0024OSb.m_custsomizeObjectInfos.Add(p1, p2);
			_0024OSb._0024wHd();
		}
	}

	public void _0024TBE(HomeSceneCustsomizePosType p1)
	{
		if (_0024OSb.m_custsomizeObjectInfos.Remove(p1))
		{
			_0024OSb._0024wHd();
		}
	}

	public HomeSceneCustsomizeObjectInfo _0024uBE(HomeSceneCustsomizePosType p1)
	{
		_0024OSb.m_custsomizeObjectInfos.TryGetValue(p1, out var value);
		return value;
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024UBE()
	{
		return _0024OSb.m_custsomizeObjectInfos;
	}

	public void _0024vBE(HomeSceneCustsomizePosType p1, bool p2)
	{
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024uBE(p1);
		if (homeSceneCustsomizeObjectInfo != null && homeSceneCustsomizeObjectInfo.HasGift != p2)
		{
			homeSceneCustsomizeObjectInfo.HasGift = p2;
			_0024OSb._0024wHd();
		}
	}

	public void _0024VBE(int p1, int p2)
	{
		MusicGameSongInfo musicGameSongInfo = _0024wBE(p1);
		musicGameSongInfo.CurrScore = p2;
		if (p2 > musicGameSongInfo.HighestScore)
		{
			musicGameSongInfo.HighestScore = p2;
		}
		_0024OSb._0024wHd();
	}

	public MusicGameSongInfo _0024wBE(int p1)
	{
		MusicGameSongInfo musicGameSongInfo = _0024OSb.m_musicGameSongInfos.Find((MusicGameSongInfo musicGameSongInfo2) => musicGameSongInfo2.SongId == p1);
		if (musicGameSongInfo == null)
		{
			musicGameSongInfo = new MusicGameSongInfo
			{
				SongId = p1
			};
			_0024OSb.m_musicGameSongInfos.Add(musicGameSongInfo);
			_0024OSb._0024wHd();
		}
		return musicGameSongInfo;
	}

	public List<int> _0024WBE()
	{
		return _0024OSb.m_unlockMusicGameSongIds;
	}

	public bool _0024xBE(int p1)
	{
		if (_0024OSb.m_unlockMusicGameSongIds.Contains(p1))
		{
			return false;
		}
		_0024OSb.m_unlockMusicGameSongIds.Add(p1);
		_0024OSb._0024wHd();
		return true;
	}

	public void _0024XBE(int p1)
	{
		_0024OSb.m_currBgmSongId = p1;
		_0024OSb._0024wHd();
	}

	public int _0024yBE()
	{
		return _0024OSb.m_currBgmSongId;
	}

	public List<int> _0024YBE()
	{
		return _0024OSb.m_unlockBgmSongIds;
	}

	public bool _0024zBE(int p1)
	{
		if (_0024OSb.m_unlockBgmSongIds.Contains(p1))
		{
			return false;
		}
		_0024OSb.m_unlockBgmSongIds.Add(p1);
		_0024OSb._0024wHd();
		return true;
	}

	public bool _0024ZBE()
	{
		return _0024OSb.IsCollectionItems;
	}

	public void _0024acE(bool p1)
	{
		_0024OSb.IsCollectionItems = p1;
		_0024OSb._0024wHd();
	}

	public HomeAutoData _0024AcE()
	{
		return _0024OSb.m_autoData;
	}

	public void _0024bcE(HomeAutoData p1)
	{
		_0024OSb.m_autoData = p1;
		_0024OSb._0024wHd();
	}

	public void _0024BcE(DateTime p1)
	{
		_0024OSb.m_autoData.StartTime = p1;
		_0024OSb._0024wHd();
	}

	public void _0024ccE(int p1)
	{
		if (!_0024OSb.m_unlockedAutoFoods.Contains(p1))
		{
			_0024OSb.m_unlockedAutoFoods.Add(p1);
			_0024OSb._0024wHd();
		}
	}

	public List<int> _0024CcE()
	{
		return _0024OSb.m_unlockedAutoFoods;
	}
}
