using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SixXuanXuDataSectionBase : DataSection
{
	public Dictionary<int, SixXuanXuEntryInfo> m_entryInfos = new Dictionary<int, SixXuanXuEntryInfo>();

	public override void ClearInitedData()
	{
		m_entryInfos.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_SixXuanXu;
	}

	public void _0024tWc(int p1)
	{
		if (m_entryInfos.Remove(p1))
		{
			_0024wHd();
		}
	}
}
