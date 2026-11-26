using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FurnitureType
{
	[ProtoEnum(Name = "FT_TOBEGIVEN")]
	FtTobegiven,
	[ProtoEnum(Name = "FT_ACCEPT")]
	FtAccept
}
