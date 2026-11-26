using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetType
{
	[ProtoEnum(Name = "PT_NORMAL")]
	PtNormal = 0,
	[ProtoEnum(Name = "PT_TRIAL")]
	PtTrial = 2
}
