using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetEggHatchStrategy
{
	[ProtoEnum(Name = "PEHS_GUARANTEE")]
	PehsGuarantee = 1,
	[ProtoEnum(Name = "PEHS_UP")]
	PehsUp,
	[ProtoEnum(Name = "PEHS_RANDOM")]
	PehsRandom
}
