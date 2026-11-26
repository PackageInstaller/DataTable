using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ActivityRewardState
{
	[ProtoEnum(Name = "ARS_NONE")]
	ArsNone,
	[ProtoEnum(Name = "ARS_FINISH")]
	ArsFinish,
	[ProtoEnum(Name = "ARS_REWARDED")]
	ArsRewarded
}
