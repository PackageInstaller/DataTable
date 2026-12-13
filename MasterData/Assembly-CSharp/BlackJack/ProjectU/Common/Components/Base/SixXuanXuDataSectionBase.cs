using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SixXuanXuDataSectionBase : DataSection
{
	public Dictionary<int, SixXuanXuEntryInfo> m_entryInfos = new Dictionary<int, SixXuanXuEntryInfo>();

	public override void ClearInitedData()
	{
		m_entryInfos.Clear();
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_SixXuanXu;
	}

	public void _0024yVc(int _1)
	{
		if (m_entryInfos.Remove(_1))
		{
			_0024uGd();
		}
	}
}
