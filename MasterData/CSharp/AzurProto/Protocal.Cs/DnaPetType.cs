using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum DnaPetType
{
	[ProtoEnum(Name = "DPT_talent")]
	DPTtalent = 1,
	[ProtoEnum(Name = "DPT_freedom")]
	DPTfreedom
}
