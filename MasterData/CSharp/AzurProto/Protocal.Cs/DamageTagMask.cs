using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum DamageTagMask
{
	[ProtoEnum(Name = "DamageTagMask_None")]
	DamageTagMaskNone = 0,
	[ProtoEnum(Name = "DamageTagMask_Heal")]
	DamageTagMaskHeal = 1,
	[ProtoEnum(Name = "DamageTagMask_Critical")]
	DamageTagMaskCritical = 2,
	[ProtoEnum(Name = "DamageTagMask_BreakCombine")]
	DamageTagMaskBreakCombine = 4
}
