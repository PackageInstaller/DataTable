using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BuffFromType
{
	[ProtoEnum(Name = "SKILL")]
	Skill = 1,
	[ProtoEnum(Name = "SCENE")]
	Scene,
	[ProtoEnum(Name = "BEHAVIOR_TREE")]
	BehaviorTree,
	[ProtoEnum(Name = "FSM")]
	Fsm
}
