using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class HalloweenDataSection : HalloweenDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		HalloweenDataSectionNtf halloweenDataSectionNtf = _1 as HalloweenDataSectionNtf;
		_0024Kcb((ushort)halloweenDataSectionNtf.Version, (ushort)halloweenDataSectionNtf.Version);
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
