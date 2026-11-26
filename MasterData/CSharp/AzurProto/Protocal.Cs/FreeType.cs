using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FreeType
{
	[ProtoEnum(Name = "FT_PASSIVE")]
	FtPassive = 1,
	[ProtoEnum(Name = "FT_ACTIVE")]
	FtActive,
	[ProtoEnum(Name = "FT_RECYCBUILD")]
	FtRecycbuild
}
