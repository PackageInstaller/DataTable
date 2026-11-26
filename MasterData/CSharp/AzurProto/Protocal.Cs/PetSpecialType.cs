using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetSpecialType
{
	[ProtoEnum(Name = "PST_NORMAL")]
	PstNormal,
	[ProtoEnum(Name = "PST_COLOR")]
	PstColor,
	[ProtoEnum(Name = "PST_FLASH")]
	PstFlash,
	[ProtoEnum(Name = "PST_FLASH_COLOR")]
	PstFlashColor,
	[ProtoEnum(Name = "PST_COLORFUL")]
	PstColorful,
	[ProtoEnum(Name = "PST_FLASH_COLORFUL")]
	PstFlashColorful,
	[ProtoEnum(Name = "PST_NOT_DEFINE")]
	PstNotDefine
}
