using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TaiWuXiShuaiDataSectionBase : DataSection
{
	public Dictionary<int, TaiWuXiShuaiEntryInfo> m_entryInfos = new Dictionary<int, TaiWuXiShuaiEntryInfo>();

	public override void ClearInitedData()
	{
		m_entryInfos.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_TaiWuXiShuai;
	}

	public void _0024FRc(int _1)
	{
		if (m_entryInfos.Remove(_1))
		{
			_0024scd();
		}
	}
}
