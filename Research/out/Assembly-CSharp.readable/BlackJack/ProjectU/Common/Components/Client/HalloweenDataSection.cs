using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class HalloweenDataSection : HalloweenDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		HalloweenDataSectionNtf halloweenDataSectionNtf = p1 as HalloweenDataSectionNtf;
		_0024PCb((ushort)halloweenDataSectionNtf.Version, (ushort)halloweenDataSectionNtf.Version);
		halloweenDataSectionNtf.CompletedLevelIds.ForEach((int item) =>
		{
			CompletedLevelIds.Add(item);
		});
		halloweenDataSectionNtf.RewardReceivedCampGroupIds.ForEach((int item) =>
		{
			RewardReceivedGroupIds.Add(item);
		});
	}
}
