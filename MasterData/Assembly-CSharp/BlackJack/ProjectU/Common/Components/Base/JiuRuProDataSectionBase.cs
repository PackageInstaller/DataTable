using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class JiuRuProDataSectionBase : DataSection
{
	public Dictionary<int, JiuRuProEntryInfo> m_entryInfos = new Dictionary<int, JiuRuProEntryInfo>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_JiuRuPro;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
	}
}
