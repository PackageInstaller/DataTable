using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldVotingVal
{
	[ProtoEnum(Name = "WorldVotingVal_None")]
	WorldVotingValNone,
	[ProtoEnum(Name = "WorldVotingVal_Waiver")]
	WorldVotingValWaiver,
	[ProtoEnum(Name = "WorldVotingVal_No")]
	WorldVotingValNo,
	[ProtoEnum(Name = "WorldVotingVal_Yes")]
	WorldVotingValYes
}
