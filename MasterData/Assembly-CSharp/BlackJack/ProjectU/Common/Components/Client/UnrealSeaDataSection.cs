using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class UnrealSeaDataSection : UnrealSeaDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		UnrealSeaDataSectionNtf unrealSeaDataSectionNtf = _1 as UnrealSeaDataSectionNtf;
		unrealSeaDataSectionNtf.CompletedDialogSectionIds.ForEach((int item) =>
		{
			m_completedDialogSectionIds.Add(item);
		});
		unrealSeaDataSectionNtf.CompletedTreasureBoxSectionIds.ForEach((int item) =>
		{
			m_completedTreasureBoxSectionIds.Add(item);
		});
		unrealSeaDataSectionNtf.CompletedLevelIds.ForEach((int item) =>
		{
			m_completedLevelIds.Add(item);
		});
		unrealSeaDataSectionNtf.ReceivedStarRewardIds.ForEach((int item) =>
		{
			m_receivedRewardIds.Add(item);
		});
		foreach (KeyValuePair<int, bool> completedNewsId in unrealSeaDataSectionNtf.CompletedNewsIds)
		{
			m_completedNewsIds.set_Item(completedNewsId.Key, completedNewsId.Value);
		}
		unrealSeaDataSectionNtf.CompletedActionIds.ForEach((int item) =>
		{
			m_completedActionIds.Add(item);
		});
	}
}
