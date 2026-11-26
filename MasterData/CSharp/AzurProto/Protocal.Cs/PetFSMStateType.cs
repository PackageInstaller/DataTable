using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetFSMStateType
{
	[ProtoEnum(Name = "PFST_NORMAL")]
	PfstNormal,
	[ProtoEnum(Name = "PFST_WORK")]
	PfstWork,
	[ProtoEnum(Name = "PFST_EAT")]
	PfstEat,
	[ProtoEnum(Name = "PFST_PAUSE")]
	PfstPause,
	[ProtoEnum(Name = "PFST_HUB")]
	PfstHub
}
