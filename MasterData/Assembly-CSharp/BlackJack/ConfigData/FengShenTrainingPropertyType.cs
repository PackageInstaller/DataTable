using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FengShenTrainingPropertyType
{
	[OriginalName("FengShenTrainingPropertyType_Unknow")]
	FengShenTrainingPropertyType_Unknow,
	[OriginalName("FengShenTrainingPropertyType_Command")]
	FengShenTrainingPropertyType_Command,
	[OriginalName("FengShenTrainingPropertyType_Intellect")]
	FengShenTrainingPropertyType_Intellect,
	[OriginalName("FengShenTrainingPropertyType_Force")]
	FengShenTrainingPropertyType_Force,
	[OriginalName("FengShenTrainingPropertyType_Charm")]
	FengShenTrainingPropertyType_Charm,
	[OriginalName("FengShenTrainingPropertyType_Morale")]
	FengShenTrainingPropertyType_Morale
}
