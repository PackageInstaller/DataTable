using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class RelicBattleDataSectionBase : DataSection
{
	public readonly Dictionary<int, RelicBattleEntryInfo> m_entryInfos = new Dictionary<int, RelicBattleEntryInfo>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_RelicBattle;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
	}
}
