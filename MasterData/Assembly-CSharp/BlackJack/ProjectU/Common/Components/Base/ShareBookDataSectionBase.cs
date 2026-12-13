using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShareBookDataSectionBase : DataSection
{
	public BitArray m_unLockPictureAlbumFlag = new BitArray();

	public BitArray m_sharedPictureAlbumFlag = new BitArray();

	public Dictionary<int, ShareBookPictureAlbumInfo> m_pictureAlbumInfos = new Dictionary<int, ShareBookPictureAlbumInfo>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_ShareBook;
	}

	public override void ClearInitedData()
	{
		m_unLockPictureAlbumFlag.Bits.Clear();
		m_sharedPictureAlbumFlag.Bits.Clear();
		m_pictureAlbumInfos.Clear();
	}
}
