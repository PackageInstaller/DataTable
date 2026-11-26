using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EntrustType
{
	[ProtoEnum(Name = "ET_NONE")]
	EtNone = 0,
	[ProtoEnum(Name = "ET_Dungeon")]
	ETDungeon = 1,
	[ProtoEnum(Name = "ET_TEACHING")]
	EtTeaching = 3,
	[ProtoEnum(Name = "ET_Kibo")]
	ETKibo = 5
}
