using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract(Name = "ACTIVITYMONEY_TYPE")]
public enum ActivitymoneyType
{
	[ProtoEnum(Name = "ACTIVITY_MONEY_NONE")]
	ActivityMoneyNone,
	[ProtoEnum(Name = "ACTIVITY_MONEY_TRAIN")]
	ActivityMoneyTrain,
	[ProtoEnum(Name = "ACTIVITY_MONEY_EVENT")]
	ActivityMoneyEvent,
	[ProtoEnum(Name = "ACTIVITY_MONEY_TRIAL")]
	ActivityMoneyTrial,
	[ProtoEnum(Name = "ACTIVITY_MONEY_REST")]
	ActivityMoneyRest,
	[ProtoEnum(Name = "ACTIVITY_MONEY_OTHER")]
	ActivityMoneyOther
}
