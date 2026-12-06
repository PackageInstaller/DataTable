using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Dungeon_getDungeonHistory
{
	public ProtoData_Dungeon_getDungeonHistoryElement[] list;

	public int eclipse_level;
}
