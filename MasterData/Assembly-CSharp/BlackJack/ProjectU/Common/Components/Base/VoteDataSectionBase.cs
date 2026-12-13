using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class VoteDataSectionBase : DataSection
{
	public readonly Dictionary<int, VoteEntryInfo> m_entryInfos = new Dictionary<int, VoteEntryInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Vote;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
	}
}
