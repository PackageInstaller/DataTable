using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BuyRuleType
{
	[OriginalName("BuyRuleType_Unknow")]
	BuyRuleType_Unknow,
	[OriginalName("BuyRuleType_FixedTime")]
	BuyRuleType_FixedTime,
	[OriginalName("BuyRuleType_WeekTime")]
	BuyRuleType_WeekTime,
	[OriginalName("BuyRuleType_MonthTime")]
	BuyRuleType_MonthTime,
	[OriginalName("BuyRuleType_Forever")]
	BuyRuleType_Forever
}
