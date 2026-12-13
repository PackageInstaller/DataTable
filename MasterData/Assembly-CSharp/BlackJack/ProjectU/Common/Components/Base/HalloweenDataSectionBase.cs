using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HalloweenDataSectionBase : DataSection
{
	public HashSet<int> RewardReceivedGroupIds = new HashSet<int>();

	public HashSet<int> CompletedLevelIds = new HashSet<int>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Halloween;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		RewardReceivedGroupIds.Clear();
		CompletedLevelIds.Clear();
	}
}
