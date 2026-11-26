using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapPlayerDirtyType
{
	[ProtoEnum(Name = "WMPDT_MOVE")]
	WmpdtMove,
	[ProtoEnum(Name = "WMPDT_STATUS")]
	WmpdtStatus,
	[ProtoEnum(Name = "WMPDT_PET")]
	WmpdtPet,
	[ProtoEnum(Name = "WMPDT_MOUNT")]
	WmpdtMount,
	[ProtoEnum(Name = "WMPDT_GROUP")]
	WmpdtGroup,
	[ProtoEnum(Name = "WMPDT_NAME")]
	WmpdtName,
	[ProtoEnum(Name = "WMPDT_FACE")]
	WmpdtFace,
	[ProtoEnum(Name = "WMPDT_PLATFORM")]
	WmpdtPlatform
}
