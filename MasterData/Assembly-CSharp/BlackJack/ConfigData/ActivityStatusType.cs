using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActivityStatusType
{
	[OriginalName("ActivityStatusType_Unknow")]
	ActivityStatusType_Unknow,
	[OriginalName("ActivityStatusType_Accept")]
	ActivityStatusType_Accept,
	[OriginalName("ActivityStatusType_CanGetReward")]
	ActivityStatusType_CanGetReward,
	[OriginalName("ActivityStatusType_ReceivedReward")]
	ActivityStatusType_ReceivedReward,
	[OriginalName("ActivityStatusType_Expired")]
	ActivityStatusType_Expired
}
