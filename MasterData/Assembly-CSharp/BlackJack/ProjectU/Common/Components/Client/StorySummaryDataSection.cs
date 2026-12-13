using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StorySummaryDataSection : StorySummaryDataSectionBase, IClientDataSection, IDataSection
{
	public StorySummaryEntryOfClientInfo m_entryInfoOfClient = new StorySummaryEntryOfClientInfo();

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfoOfClient = new StorySummaryEntryOfClientInfo();
	}

	public void InitFromPB(object _1)
	{
		ClearInitedData();
		StorySummaryDataSectionNtf storySummaryDataSectionNtf = _1 as StorySummaryDataSectionNtf;
		_0024jcb((ushort)storySummaryDataSectionNtf.Version, (ushort)storySummaryDataSectionNtf.Version);
		foreach (ProStorySummaryItemOfClientInfo itemInfo in storySummaryDataSectionNtf.ItemInfos)
		{
			StorySummaryItemOfClientInfo storySummaryItemOfClientInfo = PBTransformer._0024vEB(itemInfo);
			if (storySummaryItemOfClientInfo != null)
			{
				m_entryInfoOfClient.ItemInfos.set_Item(storySummaryItemOfClientInfo.ItemId, storySummaryItemOfClientInfo);
			}
		}
		foreach (KeyValuePair<int, int> cataLogReward in storySummaryDataSectionNtf.CataLogRewards)
		{
			m_cataLogRewards.set_Item(cataLogReward.Key, cataLogReward.Value);
		}
	}
}
