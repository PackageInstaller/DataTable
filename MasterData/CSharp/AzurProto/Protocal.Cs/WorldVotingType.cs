using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldVotingType
{
	[ProtoEnum(Name = "WorldVotingType_None")]
	WorldVotingTypeNone,
	[ProtoEnum(Name = "WorldVotingType_TimeLine")]
	WorldVotingTypeTimeLine,
	[ProtoEnum(Name = "WorldVotingType_Transfer")]
	WorldVotingTypeTransfer
}
