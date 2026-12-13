using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class WuDaoCupDataSectionBase : DataSection
{
	public Dictionary<int, WuDaoCupEntryInfo> m_entryInfos = new Dictionary<int, WuDaoCupEntryInfo>();

	public override void ClearInitedData()
	{
		m_entryInfos.Clear();
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_WuDaoCup;
	}

	public void _0024iwc(int _1)
	{
		if (m_entryInfos.Remove(_1))
		{
			_0024uGd();
		}
	}

	public void _0024Iwc()
	{
		if (m_entryInfos.Count != 0)
		{
			m_entryInfos.Clear();
			_0024uGd();
		}
	}
}
