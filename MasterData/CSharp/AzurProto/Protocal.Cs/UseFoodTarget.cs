using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum UseFoodTarget
{
	[ProtoEnum(Name = "UFT_HERO")]
	UftHero,
	[ProtoEnum(Name = "UFT_PET")]
	UftPet
}
