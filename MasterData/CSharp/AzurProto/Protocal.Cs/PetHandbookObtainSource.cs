using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PetHandbookObtainSource
{
	[ProtoEnum(Name = "PHOS_NONE")]
	PhosNone,
	[ProtoEnum(Name = "PHOS_STARSOUL")]
	PhosStarsoul,
	[ProtoEnum(Name = "PHOS_HATCH")]
	PhosHatch,
	[ProtoEnum(Name = "PHOS_EVOLVE")]
	PhosEvolve,
	[ProtoEnum(Name = "PHOS_ITEM")]
	PhosItem,
	[ProtoEnum(Name = "PHOS_MONSTER_SURVEY")]
	PhosMonsterSurvey,
	[ProtoEnum(Name = "PHOS_GM")]
	PhosGm,
	[ProtoEnum(Name = "PHOS_OPS")]
	PhosOps
}
