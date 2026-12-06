using System;

namespace HttpProto;

[Serializable]
public class ProtoData_DungeonDramaResult
{
	public int[] newStarList;

	public ProtoData_UseItem[] firstUseItems;

	public ProtoData_Item[] firstRewards;

	public ProtoData_LikeResult[] likeInfo;
}
