using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GDTribulationDataSectionBase : DataSection
{
	public readonly Dictionary<int, GDTribulationEntryInfo> m_entryInfos = new Dictionary<int, GDTribulationEntryInfo>();

	public readonly Dictionary<int, GDTribulationChallengeActInfo> m_actInfos = new Dictionary<int, GDTribulationChallengeActInfo>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_GDTribulation;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
		m_actInfos.Clear();
	}
}
