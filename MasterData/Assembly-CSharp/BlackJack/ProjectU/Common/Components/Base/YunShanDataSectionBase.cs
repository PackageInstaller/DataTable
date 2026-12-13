using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class YunShanDataSectionBase : DataSection
{
	public Dictionary<int, YunShanEntryInfo> m_entries = new Dictionary<int, YunShanEntryInfo>();

	public override void ClearInitedData()
	{
		m_entries.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_YunShan;
	}
}
