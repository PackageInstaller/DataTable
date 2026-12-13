using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HomeDataContainerBase : IHomeDataContainerBase
{
	private HomeDataSectionBase _0024Vpb;

	public void _0024epc(HomeDataSectionBase _1)
	{
		_0024Vpb = _1;
	}

	public void _0024gue(HomeBuilding _1)
	{
		_0024Vpb._0024Crc(_1);
		_0024Vpb._0024scd();
	}

	public IEnumerable<HomeBuilding> _0024Gue()
	{
		return _0024Vpb._0024drc();
	}

	public HomeBuilding _0024hue(int _1)
	{
		return _0024Vpb._0024drc().Find((HomeBuilding homeBuilding) => homeBuilding.GetId() == _1);
	}

	public void _0024Hue(int _1, DateTime _1)
	{
		HomeBuilding homeBuilding = _0024hue(_1);
		if (homeBuilding != null)
		{
			homeBuilding.StartUpgrade(_1);
			_0024Vpb._0024scd();
		}
	}

	public void _0024iue(int _1)
	{
		HomeBuilding homeBuilding = _0024hue(_1);
		if (homeBuilding != null)
		{
			homeBuilding.UpgradeComplete();
			_0024Vpb._0024scd();
		}
	}

	public void _0024Iue(int _1)
	{
		HomeBuilding homeBuilding = _0024hue(_1);
		if (homeBuilding != null)
		{
			homeBuilding.CancelUpgrade();
			_0024Vpb._0024scd();
		}
	}

	public void _0024Jue(int _1)
	{
		HomeBuilding homeBuilding = _0024hue(_1);
		if (homeBuilding != null)
		{
			homeBuilding.UpgradeToMax();
			_0024Vpb._0024scd();
		}
	}

	public void _0024jue(int _1, int _1, bool _1)
	{
		if (_0024hue(_1) is FlowerPoolHomeBuilding flowerPoolHomeBuilding)
		{
			flowerPoolHomeBuilding.GmSetNodeUnlockStatus(_1, _1);
			_0024Vpb._0024scd();
		}
	}

	public void _0024kue(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectInfo _1)
	{
		if (_0024lue(_1) == null)
		{
			_0024Vpb.m_custsomizeObjectInfos.Add(_1, _1);
			_0024Vpb._0024scd();
		}
	}

	public void _0024Kue(HomeSceneCustsomizePosType _1)
	{
		if (_0024Vpb.m_custsomizeObjectInfos.Remove(_1))
		{
			_0024Vpb._0024scd();
		}
	}

	public HomeSceneCustsomizeObjectInfo _0024lue(HomeSceneCustsomizePosType _1)
	{
		_0024Vpb.m_custsomizeObjectInfos.TryGetValue(_1, out var value);
		return value;
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024Lue()
	{
		return _0024Vpb.m_custsomizeObjectInfos;
	}

	public void _0024mue(HomeSceneCustsomizePosType _1, bool _1)
	{
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024lue(_1);
		if (homeSceneCustsomizeObjectInfo != null && homeSceneCustsomizeObjectInfo.HasGift != _1)
		{
			homeSceneCustsomizeObjectInfo.HasGift = _1;
			_0024Vpb._0024scd();
		}
	}

	public void _0024Mue(int _1, int _1)
	{
		MusicGameSongInfo musicGameSongInfo = _0024nue(_1);
		musicGameSongInfo.CurrScore = _1;
		if (_1 > musicGameSongInfo.HighestScore)
		{
			musicGameSongInfo.HighestScore = _1;
		}
		_0024Vpb._0024scd();
	}

	public MusicGameSongInfo _0024nue(int _1)
	{
		MusicGameSongInfo musicGameSongInfo = _0024Vpb.m_musicGameSongInfos.Find((MusicGameSongInfo musicGameSongInfo2) => musicGameSongInfo2.SongId == _1);
		if (musicGameSongInfo == null)
		{
			musicGameSongInfo = new MusicGameSongInfo
			{
				SongId = _1
			};
			_0024Vpb.m_musicGameSongInfos.Add(musicGameSongInfo);
			_0024Vpb._0024scd();
		}
		return musicGameSongInfo;
	}

	public List<int> _0024Nue()
	{
		return _0024Vpb.m_unlockMusicGameSongIds;
	}

	public bool _0024oue(int _1)
	{
		if (_0024Vpb.m_unlockMusicGameSongIds.Contains(_1))
		{
			return false;
		}
		_0024Vpb.m_unlockMusicGameSongIds.Add(_1);
		_0024Vpb._0024scd();
		return true;
	}

	public void _0024Oue(int _1)
	{
		_0024Vpb.m_currBgmSongId = _1;
		_0024Vpb._0024scd();
	}

	public int _0024pue()
	{
		return _0024Vpb.m_currBgmSongId;
	}

	public List<int> _0024Pue()
	{
		return _0024Vpb.m_unlockBgmSongIds;
	}

	public bool _0024que(int _1)
	{
		if (_0024Vpb.m_unlockBgmSongIds.Contains(_1))
		{
			return false;
		}
		_0024Vpb.m_unlockBgmSongIds.Add(_1);
		_0024Vpb._0024scd();
		return true;
	}

	public bool _0024Que()
	{
		return _0024Vpb.IsCollectionItems;
	}

	public void _0024rue(bool _1)
	{
		_0024Vpb.IsCollectionItems = _1;
		_0024Vpb._0024scd();
	}

	public HomeAutoData _0024Rue()
	{
		return _0024Vpb.m_autoData;
	}

	public void _0024sue(HomeAutoData _1)
	{
		_0024Vpb.m_autoData = _1;
		_0024Vpb._0024scd();
	}

	public void _0024Sue(DateTime _1)
	{
		_0024Vpb.m_autoData.StartTime = _1;
		_0024Vpb._0024scd();
	}

	public void _0024tue(int _1)
	{
		if (!_0024Vpb.m_unlockedAutoFoods.Contains(_1))
		{
			_0024Vpb.m_unlockedAutoFoods.Add(_1);
			_0024Vpb._0024scd();
		}
	}

	public List<int> _0024Tue()
	{
		return _0024Vpb.m_unlockedAutoFoods;
	}
}
