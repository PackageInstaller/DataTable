using System;

namespace HttpProto;

[Serializable]
public class Proto_DungeonRewardData
{
	public ProtoData_Item[] vipRewardList;

	public ProtoData_Item[] effectRewardList;

	public ProtoData_Item[] firstRewardList;

	public ProtoData_Item[] userRewardList;

	public ProtoData_Item[] rewardList;

	public int exp;

	public ProtoData_Item[] _vipRewardList => vipRewardList ?? new ProtoData_Item[0];

	public ProtoData_Item[] _effectRewardList => effectRewardList ?? new ProtoData_Item[0];

	public ProtoData_Item[] _firstRewardList => firstRewardList ?? new ProtoData_Item[0];

	public ProtoData_Item[] _userRewardList => userRewardList ?? new ProtoData_Item[0];

	public ProtoData_Item[] _rewardList => rewardList ?? new ProtoData_Item[0];
}
