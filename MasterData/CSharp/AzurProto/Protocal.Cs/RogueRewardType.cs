using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum RogueRewardType
{
	[ProtoEnum(Name = "RogueReward_Dragon")]
	RogueRewardDragon = 1,
	[ProtoEnum(Name = "RogueReward_Gather")]
	RogueRewardGather,
	[ProtoEnum(Name = "RogueReward_Score_Normal")]
	RogueRewardScoreNormal
}
