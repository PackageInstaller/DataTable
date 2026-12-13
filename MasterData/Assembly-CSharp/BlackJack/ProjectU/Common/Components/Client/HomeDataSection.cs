using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class HomeDataSection : HomeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		HomeDataSectionNtf homeDataSectionNtf = _1 as HomeDataSectionNtf;
		_0024Kcb((ushort)homeDataSectionNtf.Version, (ushort)homeDataSectionNtf.Version);
		foreach (ProHomeBuilding building in homeDataSectionNtf.Buildings)
		{
			_0024Xvc(PBTransformer._0024hbB(building));
		}
		foreach (KeyValuePair<int, ProHomeSceneCustsomizeObjectInfo> custsomizeObjectInfo in homeDataSectionNtf.CustsomizeObjectInfos)
		{
			m_custsomizeObjectInfos.Add((HomeSceneCustsomizePosType)custsomizeObjectInfo.Key, PBTransformer._0024JbB(custsomizeObjectInfo.Value));
		}
		m_currBgmSongId = homeDataSectionNtf.CurrBgmSongId;
		m_unlockMusicGameSongIds.AddRange(homeDataSectionNtf.UnlockMusicGameSongIds);
		m_unlockBgmSongIds.AddRange(homeDataSectionNtf.UnlockBgmSongIds);
		foreach (ProMusicGameSongInfo musicGameSongInfo in homeDataSectionNtf.MusicGameSongInfos)
		{
			m_musicGameSongInfos.Add(PBTransformer._0024LbB(musicGameSongInfo));
		}
		IsCollectionItems = homeDataSectionNtf.IsCollectionItem;
		m_autoData = PBTransformer._0024WbB(homeDataSectionNtf.AutoData);
		m_unlockedAutoFoods.AddRange(homeDataSectionNtf.UnlockedAutoFoods);
	}
}
