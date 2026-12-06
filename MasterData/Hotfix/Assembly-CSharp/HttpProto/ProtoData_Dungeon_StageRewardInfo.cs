using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Dungeon_StageRewardInfo
{
	public int daily_limit_i;

	public ProtoData_Dungeon_ChapterReward[] chapterList;
}
