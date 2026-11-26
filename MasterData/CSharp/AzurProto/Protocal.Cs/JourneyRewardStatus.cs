using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum JourneyRewardStatus
{
	[ProtoEnum(Name = "JRS_CanntReceive")]
	JRSCanntReceive,
	[ProtoEnum(Name = "JRS_CouldReceive")]
	JRSCouldReceive,
	[ProtoEnum(Name = "JRS_AlreadyReceive")]
	JRSAlreadyReceive
}
