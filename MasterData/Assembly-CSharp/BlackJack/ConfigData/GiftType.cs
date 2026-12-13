using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GiftType
{
	[OriginalName("GiftType_Unknow")]
	GiftType_Unknow = 0,
	[OriginalName("GiftType_MonthCard")]
	GiftType_MonthCard = 1,
	[OriginalName("GiftType_DailyMail")]
	GiftType_DailyMail = 2,
	[OriginalName("GiftType_Item")]
	GiftType_Item = 3,
	[OriginalName("GiftType_BackFlow")]
	GiftType_BackFlow = 4,
	[OriginalName("GiftType_BattlePass")]
	GiftType_BattlePass = 5,
	[OriginalName("GiftType_Fund")]
	GiftType_Fund = 6,
	[OriginalName("GiftType_Collection")]
	GiftType_Collection = 7,
	[OriginalName("GiftType_RechargeSign")]
	GiftType_RechargeSign = 8,
	[OriginalName("GiftType_NoviceLevelMission")]
	GiftType_NoviceLevelMission = 9,
	[OriginalName("GiftType_LinearActivity")]
	GiftType_LinearActivity = 11,
	[OriginalName("GiftType_BackFlowCardPool")]
	GiftType_BackFlowCardPool = 10
}
