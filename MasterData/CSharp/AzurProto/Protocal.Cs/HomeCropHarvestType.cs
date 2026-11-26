using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeCropHarvestType
{
	[ProtoEnum(Name = "HCHT_NONE")]
	HchtNone,
	[ProtoEnum(Name = "HCHT_COMMON_PLANT")]
	HchtCommonPlant,
	[ProtoEnum(Name = "HCHT_COMMON_FRUIT_TREE")]
	HchtCommonFruitTree,
	[ProtoEnum(Name = "HCHT_DNA_FRUIT_TREE")]
	HchtDnaFruitTree
}
