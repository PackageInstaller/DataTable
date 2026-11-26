using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NonMallType
{
	[ProtoEnum(Name = "NonMallType_None")]
	NonMallTypeNone,
	[ProtoEnum(Name = "NonMallType_RechargeDiamond")]
	NonMallTypeRechargeDiamond,
	[ProtoEnum(Name = "NonMallType_MonthlyCard")]
	NonMallTypeMonthlyCard,
	[ProtoEnum(Name = "NonMallType_BattlePass")]
	NonMallTypeBattlePass
}
