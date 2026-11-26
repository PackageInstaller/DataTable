using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldObjSearchType
{
	[ProtoEnum(Name = "WOST_PET_EGG")]
	WostPetEgg = 1,
	[ProtoEnum(Name = "WOST_PET_SPECIAL")]
	WostPetSpecial,
	[ProtoEnum(Name = "WOST_PET_ALL")]
	WostPetAll
}
