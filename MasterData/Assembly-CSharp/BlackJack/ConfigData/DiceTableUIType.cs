using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DiceTableUIType
{
	[OriginalName("DiceTableUIType_Unknow")]
	DiceTableUIType_Unknow,
	[OriginalName("DiceTableUIType_CatJourney")]
	DiceTableUIType_CatJourney,
	[OriginalName("DiceTableUIType_CatPickStar")]
	DiceTableUIType_CatPickStar
}
