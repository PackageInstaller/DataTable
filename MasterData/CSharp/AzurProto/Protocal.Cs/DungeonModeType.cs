using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum DungeonModeType
{
	[ProtoEnum(Name = "DUNGEON_MODE_NORMAL")]
	DungeonModeNormal = 1,
	[ProtoEnum(Name = "DUNGEON_MODE_ROTATE")]
	DungeonModeRotate
}
