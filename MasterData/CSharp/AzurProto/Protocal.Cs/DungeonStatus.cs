using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum DungeonStatus
{
	[ProtoEnum(Name = "DUNGEON_STATUS_INIT")]
	DungeonStatusInit,
	[ProtoEnum(Name = "DUNGEON_STATUS_GAME")]
	DungeonStatusGame,
	[ProtoEnum(Name = "DUNGEON_STATUS_END")]
	DungeonStatusEnd
}
