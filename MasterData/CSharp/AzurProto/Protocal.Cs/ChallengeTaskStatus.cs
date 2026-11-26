using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ChallengeTaskStatus
{
	[ProtoEnum(Name = "CHALLENGE_TASK_STATUS_NONE")]
	ChallengeTaskStatusNone,
	[ProtoEnum(Name = "CHALLENGE_TASK_STATUS_IN_PROGRESS")]
	ChallengeTaskStatusInProgress,
	[ProtoEnum(Name = "CHALLENGE_TASK_STATUS_COMPLETED")]
	ChallengeTaskStatusCompleted,
	[ProtoEnum(Name = "CHALLENGE_TASK_STATUS_FAILED")]
	ChallengeTaskStatusFailed
}
