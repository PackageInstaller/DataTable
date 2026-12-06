using System;

namespace HttpProto;

[Serializable]
public class ProtoData_DungeonGeneralResult
{
	public int[] newStarList;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_DungeonGeneralReward reward;

	public ProtoData_LikeResult[] likeInfo;

	public int dailyLimit;
}
