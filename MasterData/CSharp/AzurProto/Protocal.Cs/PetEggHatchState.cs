using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetEggHatchState
{
	[ProtoEnum(Name = "PEHS_NORMAL")]
	PehsNormal,
	[ProtoEnum(Name = "PEHS_IN_HATCH_QUEUE")]
	PehsInHatchQueue,
	[ProtoEnum(Name = "PEHS_START_HATCH")]
	PehsStartHatch,
	[ProtoEnum(Name = "PEHS_FINISH_HATCH")]
	PehsFinishHatch
}
