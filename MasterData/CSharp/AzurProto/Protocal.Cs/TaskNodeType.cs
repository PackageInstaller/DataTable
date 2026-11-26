using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TaskNodeType
{
	[ProtoEnum(Name = "TNT_START")]
	TntStart = 10,
	[ProtoEnum(Name = "TNT_ACTION")]
	TntAction = 20,
	[ProtoEnum(Name = "TNT_CONDITION")]
	TntCondition = 30,
	[ProtoEnum(Name = "TNT_START_CONDITION")]
	TntStartCondition = 31,
	[ProtoEnum(Name = "TNT_FAIL_CONDITION")]
	TntFailCondition = 32,
	[ProtoEnum(Name = "TNT_COLLECT")]
	TntCollect = 33,
	[ProtoEnum(Name = "TNT_BRANCH")]
	TntBranch = 34,
	[ProtoEnum(Name = "TNT_END")]
	TntEnd = 50,
	[ProtoEnum(Name = "TNT_JUMP")]
	TntJump = 60
}
