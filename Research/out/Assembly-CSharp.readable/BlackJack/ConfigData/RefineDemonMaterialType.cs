using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum RefineDemonMaterialType
{
	[OriginalName("RefineDemonMaterialType_Unknow")]
	RefineDemonMaterialType_Unknow,
	[OriginalName("RefineDemonMaterialType_Demon")]
	RefineDemonMaterialType_Demon,
	[OriginalName("RefineDemonMaterialType_Color")]
	RefineDemonMaterialType_Color,
	[OriginalName("RefineDemonMaterialType_Armor")]
	RefineDemonMaterialType_Armor,
	[OriginalName("RefineDemonMaterialType_Fire")]
	RefineDemonMaterialType_Fire
}
