using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HomeDataContainerBase : IHomeDataContainerBase
{
	private HomeDataSectionBase _0024ssb;

	public void _0024wSc(HomeDataSectionBase _1)
	{
		_0024ssb = _1;
	}

	public void _0024aAE(HomeBuilding _1)
	{
		_0024ssb._0024Xvc(_1);
		_0024ssb._0024uGd();
	}

	public IEnumerable<HomeBuilding> _0024AAE()
	{
		return _0024ssb._0024yvc();
	}

	public HomeBuilding _0024bAE(int _1)
	{
		return _0024ssb._0024yvc().Find((HomeBuilding homeBuilding) => homeBuilding.GetId() == _1);
	}

	public void _0024BAE(int _1, DateTime _1)
	{
		HomeBuilding homeBuilding = _0024bAE(_1);
		if (homeBuilding != null)
		{
			homeBuilding.StartUpgrade(_1);
			_0024ssb._0024uGd();
		}
	}

	public void _0024cAE(int _1)
	{
		HomeBuilding homeBuilding = _0024bAE(_1);
		if (homeBuilding != null)
		{
			homeBuilding.UpgradeComplete();
			_0024ssb._0024uGd();
		}
	}

	public void _0024CAE(int _1)
	{
		HomeBuilding homeBuilding = _0024bAE(_1);
		if (homeBuilding != null)
		{
			homeBuilding.CancelUpgrade();
			_0024ssb._0024uGd();
		}
	}

	public void _0024DAE(int _1)
	{
		HomeBuilding homeBuilding = _0024bAE(_1);
		if (homeBuilding != null)
		{
			homeBuilding.UpgradeToMax();
			_0024ssb._0024uGd();
		}
	}

	public void _0024dAE(int _1, int _1, bool _1)
	{
		if (_0024bAE(_1) is FlowerPoolHomeBuilding flowerPoolHomeBuilding)
		{
			flowerPoolHomeBuilding.GmSetNodeUnlockStatus(_1, _1);
			_0024ssb._0024uGd();
		}
	}

	public void _0024eAE(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectInfo _1)
	{
		if (_0024fAE(_1) == null)
		{
			_0024ssb.m_custsomizeObjectInfos.Add(_1, _1);
			_0024ssb._0024uGd();
		}
	}

	public void _0024EAE(HomeSceneCustsomizePosType _1)
	{
		if (_0024ssb.m_custsomizeObjectInfos.Remove(_1))
		{
			_0024ssb._0024uGd();
		}
	}

	public HomeSceneCustsomizeObjectInfo _0024fAE(HomeSceneCustsomizePosType _1)
	{
		_0024ssb.m_custsomizeObjectInfos.TryGetValue(_1, out var value);
		return value;
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024FAE()
	{
		return _0024ssb.m_custsomizeObjectInfos;
	}

	public void _0024gAE(HomeSceneCustsomizePosType _1, bool _1)
	{
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024fAE(_1);
		if (homeSceneCustsomizeObjectInfo != null && homeSceneCustsomizeObjectInfo.HasGift != _1)
		{
			homeSceneCustsomizeObjectInfo.HasGift = _1;
			_0024ssb._0024uGd();
		}
	}

	public void _0024GAE(int _1, int _1)
	{
		MusicGameSongInfo musicGameSongInfo = _0024hAE(_1);
		musicGameSongInfo.CurrScore = _1;
		if (_1 > musicGameSongInfo.HighestScore)
		{
			musicGameSongInfo.HighestScore = _1;
		}
		_0024ssb._0024uGd();
	}

	public MusicGameSongInfo _0024hAE(int _1)
	{
		MusicGameSongInfo musicGameSongInfo = _0024ssb.m_musicGameSongInfos.Find((MusicGameSongInfo musicGameSongInfo2) => musicGameSongInfo2.SongId == _1);
		if (musicGameSongInfo == null)
		{
			musicGameSongInfo = new MusicGameSongInfo
			{
				SongId = _1
			};
			_0024ssb.m_musicGameSongInfos.Add(musicGameSongInfo);
			_0024ssb._0024uGd();
		}
		return musicGameSongInfo;
	}

	public List<int> _0024HAE()
	{
		return _0024ssb.m_unlockMusicGameSongIds;
	}

	public bool _0024iAE(int _1)
	{
		if (_0024ssb.m_unlockMusicGameSongIds.Contains(_1))
		{
			return false;
		}
		_0024ssb.m_unlockMusicGameSongIds.Add(_1);
		_0024ssb._0024uGd();
		return true;
	}

	public void _0024IAE(int _1)
	{
		_0024ssb.m_currBgmSongId = _1;
		_0024ssb._0024uGd();
	}

	public int _0024jAE()
	{
		return _0024ssb.m_currBgmSongId;
	}

	public List<int> _0024JAE()
	{
		return _0024ssb.m_unlockBgmSongIds;
	}

	public bool _0024kAE(int _1)
	{
		if (_0024ssb.m_unlockBgmSongIds.Contains(_1))
		{
			return false;
		}
		_0024ssb.m_unlockBgmSongIds.Add(_1);
		_0024ssb._0024uGd();
		return true;
	}

	public bool _0024KAE()
	{
		return _0024ssb.IsCollectionItems;
	}

	public void _0024lAE(bool _1)
	{
		_0024ssb.IsCollectionItems = _1;
		_0024ssb._0024uGd();
	}

	public HomeAutoData _0024LAE()
	{
		return _0024ssb.m_autoData;
	}

	public void _0024mAE(HomeAutoData _1)
	{
		_0024ssb.m_autoData = _1;
		_0024ssb._0024uGd();
	}

	public void _0024MAE(DateTime _1)
	{
		_0024ssb.m_autoData.StartTime = _1;
		_0024ssb._0024uGd();
	}

	public void _0024nAE(int _1)
	{
		if (!_0024ssb.m_unlockedAutoFoods.Contains(_1))
		{
			_0024ssb.m_unlockedAutoFoods.Add(_1);
			_0024ssb._0024uGd();
		}
	}

	public List<int> _0024NAE()
	{
		return _0024ssb.m_unlockedAutoFoods;
	}
}
