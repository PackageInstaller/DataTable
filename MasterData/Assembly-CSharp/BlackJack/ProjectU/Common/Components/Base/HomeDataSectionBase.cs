using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class HomeDataSectionBase : DataSection
{
	protected readonly List<HomeBuilding> m_homeBuildings = new List<HomeBuilding>();

	[CompilerGenerated]
	private bool _0024sqb;

	public readonly Dictionary<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> m_custsomizeObjectInfos = new Dictionary<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>();

	public readonly List<MusicGameSongInfo> m_musicGameSongInfos = new List<MusicGameSongInfo>();

	public readonly List<int> m_unlockMusicGameSongIds = new List<int>();

	public readonly List<int> m_unlockBgmSongIds = new List<int>();

	public int m_currBgmSongId;

	public HomeAutoData m_autoData;

	public List<int> m_unlockedAutoFoods = new List<int>();

	public bool IsCollectionItems
	{
		[CompilerGenerated]
		get
		{
			return _0024sqb;
		}
		[CompilerGenerated]
		set
		{
			_0024sqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Home;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_homeBuildings.Clear();
		m_custsomizeObjectInfos.Clear();
		m_musicGameSongInfos.Clear();
		m_unlockBgmSongIds.Clear();
		m_unlockMusicGameSongIds.Clear();
		m_unlockedAutoFoods.Clear();
	}

	public void _0024Crc(HomeBuilding _1)
	{
		if (!m_homeBuildings.Contains(_1))
		{
			_1.RegisterUpdateEvent(() =>
			{
				_0024scd();
			});
			m_homeBuildings.Add(_1);
		}
	}

	public List<HomeBuilding> _0024drc()
	{
		return m_homeBuildings;
	}

	private void _0024Drc()
	{
		_0024scd();
	}
}
