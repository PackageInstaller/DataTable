using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum FettersConditionType
{
	[OriginalName("FettersConditionType_Unknow")]
	FettersConditionType_Unknow,
	[OriginalName("FettersConditionType_Star")]
	FettersConditionType_Star,
	[OriginalName("FettersConditionType_StargazingLevel")]
	FettersConditionType_StargazingLevel
}
