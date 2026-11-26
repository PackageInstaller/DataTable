using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum SkillTreeType
{
	[ProtoEnum(Name = "STT_Rogue")]
	STTRogue = 1
}
