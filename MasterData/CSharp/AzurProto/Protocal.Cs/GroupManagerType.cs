using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GroupManagerType
{
	[ProtoEnum(Name = "GMT_WORLD")]
	GmtWorld = 1,
	[ProtoEnum(Name = "GMT_ROGUE")]
	GmtRogue = 3,
	[ProtoEnum(Name = "GMT_TOWER")]
	GmtTower = 4,
	[ProtoEnum(Name = "GMT_KIBODUEL_PVP")]
	GmtKiboduelPvp = 5,
	[ProtoEnum(Name = "GMT_KIBODUEL_ARENA")]
	GmtKiboduelArena = 6,
	[ProtoEnum(Name = "GMT_ABYSS")]
	GmtAbyss = 7,
	[ProtoEnum(Name = "GMT_CULTTRIAL")]
	GmtCulttrial = 8,
	[ProtoEnum(Name = "GMT_HOME")]
	GmtHome = 9
}
