using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CloudGalleryDataSectionBase : DataSection
{
	public readonly Dictionary<int, CloudGalleryEntryInfo> m_entryInfoDict = new Dictionary<int, CloudGalleryEntryInfo>();

	public override void ClearInitedData()
	{
		m_entryInfoDict.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_CloudGallery;
	}
}
