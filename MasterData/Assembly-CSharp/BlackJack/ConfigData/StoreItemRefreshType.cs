using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreItemRefreshType
{
	[OriginalName("StoreItemRefreshType_Unknow")]
	StoreItemRefreshType_Unknow,
	[OriginalName("StoreItemRefreshType_FixedTime")]
	StoreItemRefreshType_FixedTime,
	[OriginalName("StoreItemRefreshType_WeekTime")]
	StoreItemRefreshType_WeekTime,
	[OriginalName("StoreItemRefreshType_MonthTime")]
	StoreItemRefreshType_MonthTime,
	[OriginalName("StoreItemRefreshType_Forever")]
	StoreItemRefreshType_Forever,
	[OriginalName("StoreItemRefreshType_DiscontinuousFixedTime")]
	StoreItemRefreshType_DiscontinuousFixedTime,
	[OriginalName("StoreItemRefreshType_OperationalActivity")]
	StoreItemRefreshType_OperationalActivity
}
