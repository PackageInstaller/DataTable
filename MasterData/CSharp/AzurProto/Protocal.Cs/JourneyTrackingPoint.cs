using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum JourneyTrackingPoint
{
	[ProtoEnum(Name = "JTP_targetFinish")]
	JTPtargetFinish = 1,
	[ProtoEnum(Name = "JTP_targetReward")]
	JTPtargetReward,
	[ProtoEnum(Name = "JTP_pointReward")]
	JTPpointReward,
	[ProtoEnum(Name = "JTP_specialReward")]
	JTPspecialReward,
	[ProtoEnum(Name = "JTP_taskFinish")]
	JTPtaskFinish,
	[ProtoEnum(Name = "JTP_taskReward")]
	JTPtaskReward
}
