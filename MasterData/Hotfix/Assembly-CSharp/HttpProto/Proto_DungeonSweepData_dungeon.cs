using System;

namespace HttpProto;

[Serializable]
public class Proto_DungeonSweepData_dungeon
{
	public Proto_DungeonRewardData dungeonReward;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_UseItem[] _useItemList => useItemList ?? new ProtoData_UseItem[0];
}
