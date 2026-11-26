using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MallType
{
	[ProtoEnum(Name = "MallType_General")]
	MallTypeGeneral,
	[ProtoEnum(Name = "MallType_Gift")]
	MallTypeGift,
	[ProtoEnum(Name = "MallType_SixYuanNewbie")]
	MallTypeSixYuanNewbie,
	[ProtoEnum(Name = "MallType_Furniture")]
	MallTypeFurniture
}
