using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetAttrCompreCal
{
	[ProtoEnum(Name = "PACC_pet_init")]
	PACCpetinit = 1,
	[ProtoEnum(Name = "PACC_pet_comp")]
	PACCpetcomp
}
