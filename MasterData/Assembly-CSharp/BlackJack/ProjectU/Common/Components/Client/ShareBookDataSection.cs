using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ShareBookDataSection : ShareBookDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ShareBookDataSectionNtf shareBookDataSectionNtf = _1 as ShareBookDataSectionNtf;
		_0024jcb((ushort)shareBookDataSectionNtf.Version, (ushort)shareBookDataSectionNtf.Version);
		ClearInitedData();
		m_unLockPictureAlbumFlag.Bits.AddRange(shareBookDataSectionNtf.UnLockPictureAlbum);
		m_sharedPictureAlbumFlag.Bits.AddRange(shareBookDataSectionNtf.SharedPictureAlbum);
		foreach (ProShareBookPictureAlbumInfo pictureAlbumInfo in shareBookDataSectionNtf.PictureAlbumInfos)
		{
			ShareBookPictureAlbumInfo shareBookPictureAlbumInfo = new ShareBookPictureAlbumInfo();
			foreach (KeyValuePair<int, bool> unlockedActivity in pictureAlbumInfo.UnlockedActivitys)
			{
				shareBookPictureAlbumInfo.UnlockedActivitys.set_Item(unlockedActivity.Key, unlockedActivity.Value);
			}
			m_pictureAlbumInfos.set_Item(pictureAlbumInfo.id, shareBookPictureAlbumInfo);
		}
	}
}
