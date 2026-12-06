using System;

namespace HttpProto;

[Serializable]
public class ProtoData_DungeonResultExtraBonusReward
{
	public ProtoData_Item[] userRewardList;

	public ProtoData_Item[] rewardList;

	public ProtoData_Item[] _userRewardList => userRewardList ?? new ProtoData_Item[0];

	public ProtoData_Item[] _rewardList => rewardList ?? new ProtoData_Item[0];
}
