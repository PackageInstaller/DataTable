using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeShortcutBarType
{
	[ProtoEnum(Name = "HSBT_BUILD")]
	HsbtBuild = 1,
	[ProtoEnum(Name = "HSBT_CROP")]
	HsbtCrop
}
