using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CelebrityStoryDataSectionBase : DataSection
{
	public Dictionary<int, CelebrityStoryEntryInfo> m_entryInfos = new Dictionary<int, CelebrityStoryEntryInfo>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_CelebrityStory;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
	}
}
