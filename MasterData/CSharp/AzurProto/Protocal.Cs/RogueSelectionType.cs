using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum RogueSelectionType
{
	[ProtoEnum(Name = "RST_NORMAL")]
	RstNormal,
	[ProtoEnum(Name = "RST_SHOP")]
	RstShop,
	[ProtoEnum(Name = "RST_CARP")]
	RstCarp
}
