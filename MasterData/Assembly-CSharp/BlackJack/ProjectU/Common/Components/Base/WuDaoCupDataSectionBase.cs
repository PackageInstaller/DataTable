using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class WuDaoCupDataSectionBase : DataSection
{
	public Dictionary<int, WuDaoCupEntryInfo> m_entryInfos = new Dictionary<int, WuDaoCupEntryInfo>();

	public override void ClearInitedData()
	{
		m_entryInfos.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_WuDaoCup;
	}

	public void _0024mRc(int _1)
	{
		if (m_entryInfos.Remove(_1))
		{
			_0024scd();
		}
	}

	public void _0024MRc()
	{
		if (m_entryInfos.Count != 0)
		{
			m_entryInfos.Clear();
			_0024scd();
		}
	}
}
