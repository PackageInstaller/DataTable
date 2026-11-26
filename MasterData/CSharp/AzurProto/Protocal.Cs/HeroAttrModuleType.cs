using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HeroAttrModuleType
{
	[ProtoEnum(Name = "HAMT_HERO_BASIC")]
	HamtHeroBasic,
	[ProtoEnum(Name = "HAMT_SOULESSENCE")]
	HamtSoulessence,
	[ProtoEnum(Name = "HAMT_ORNAMENT")]
	HamtOrnament,
	[ProtoEnum(Name = "HAMT_WORLD_BUFF")]
	HamtWorldBuff,
	[ProtoEnum(Name = "HAMT_PET_INHERENT")]
	HamtPetInherent,
	[ProtoEnum(Name = "HAMT_PET_GEN")]
	HamtPetGen,
	[ProtoEnum(Name = "HAMT_PET_SPEED")]
	HamtPetSpeed,
	[ProtoEnum(Name = "HAMT_ELEMENT")]
	HamtElement,
	[ProtoEnum(Name = "HAMT_GLOBAL_BONUS")]
	HamtGlobalBonus,
	[ProtoEnum(Name = "HAMT_HERO_PLAYBALE")]
	HamtHeroPlaybale,
	[ProtoEnum(Name = "HAMT_HERO_GRADE")]
	HamtHeroGrade,
	[ProtoEnum(Name = "HAMT_PET_FAVOR")]
	HamtPetFavor,
	[ProtoEnum(Name = "HAMT_HOME_TOTEM")]
	HamtHomeTotem
}
