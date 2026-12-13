using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CTriditionalStyleDataSectionBase : DataSection
{
	public readonly Dictionary<int, CTriditionalStyleEntryInfo> m_entryInfos = new Dictionary<int, CTriditionalStyleEntryInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_CTriditionalStyle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
	}
}
