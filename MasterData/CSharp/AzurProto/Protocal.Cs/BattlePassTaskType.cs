using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BattlePassTaskType
{
	[ProtoEnum(Name = "BattlePassTaskType_DAY")]
	BattlePassTaskTypeDAY = 1,
	[ProtoEnum(Name = "BattlePassTaskType_WEEK")]
	BattlePassTaskTypeWEEK,
	[ProtoEnum(Name = "BattlePassTaskType_FOREVER")]
	BattlePassTaskTypeFOREVER,
	[ProtoEnum(Name = "BattlePassTaskType_INVALID")]
	BattlePassTaskTypeINVALID
}
