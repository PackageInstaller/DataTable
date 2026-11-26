using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetEggRatioType
{
	[ProtoEnum(Name = "PERT_PROBABILITY_R1")]
	PertProbabilityR1 = 1,
	[ProtoEnum(Name = "PERT_PROBABILITY_R2")]
	PertProbabilityR2 = 2,
	[ProtoEnum(Name = "PERT_PROBABILITY_R3")]
	PertProbabilityR3 = 3,
	[ProtoEnum(Name = "PERT_PROBABILITY_R4")]
	PertProbabilityR4 = 4,
	[ProtoEnum(Name = "PERT_PROBABILITY_R5")]
	PertProbabilityR5 = 5,
	[ProtoEnum(Name = "PERT_PROBABILITY_SR")]
	PertProbabilitySr = 11,
	[ProtoEnum(Name = "PERT_PROBABILITY_SSR")]
	PertProbabilitySsr = 21
}
