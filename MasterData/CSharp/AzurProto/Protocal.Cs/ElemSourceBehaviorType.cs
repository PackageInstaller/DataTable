using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ElemSourceBehaviorType
{
	[ProtoEnum(Name = "ElemSourceBehaviorType_None")]
	ElemSourceBehaviorTypeNone,
	[ProtoEnum(Name = "ElemSourceBehaviorType_SkillId")]
	ElemSourceBehaviorTypeSkillId,
	[ProtoEnum(Name = "ElemSourceBehaviorType_SkillIndex")]
	ElemSourceBehaviorTypeSkillIndex,
	[ProtoEnum(Name = "ElemSourceBehaviorType_ElemConfigId")]
	ElemSourceBehaviorTypeElemConfigId,
	[ProtoEnum(Name = "ElemSourceBehaviorType_BulletUid")]
	ElemSourceBehaviorTypeBulletUid
}
