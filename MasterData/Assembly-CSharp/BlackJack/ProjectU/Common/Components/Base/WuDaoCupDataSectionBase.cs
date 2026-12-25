using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class WuDaoCupDataSectionBase : DataSection
{
	public Dictionary<int, WuDaoCupEntryInfo> m_entryInfos = new Dictionary<int, WuDaoCupEntryInfo>();

	public override void ClearInitedData()
	{
		m_entryInfos.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_WuDaoCup;
	}

	public void _0024dxc(int p1)
	{
		if (m_entryInfos.Remove(p1))
		{
			_0024wHd();
		}
	}

	public void _0024Dxc()
	{
		if (m_entryInfos.Count != 0)
		{
			m_entryInfos.Clear();
			_0024wHd();
		}
	}
}
