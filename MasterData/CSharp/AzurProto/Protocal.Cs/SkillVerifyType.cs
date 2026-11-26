using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum SkillVerifyType
{
	[ProtoEnum(Name = "SkillVerifyType_None")]
	SkillVerifyTypeNone,
	[ProtoEnum(Name = "SkillVerifyType_Skill")]
	SkillVerifyTypeSkill,
	[ProtoEnum(Name = "SkillVerifyType_Elem")]
	SkillVerifyTypeElem,
	[ProtoEnum(Name = "SkillVerifyType_Bullet")]
	SkillVerifyTypeBullet,
	[ProtoEnum(Name = "SkillVerifyType_Summon")]
	SkillVerifyTypeSummon,
	[ProtoEnum(Name = "SkillVerifyType_Behavior")]
	SkillVerifyTypeBehavior,
	[ProtoEnum(Name = "SkillVerifyType_System")]
	SkillVerifyTypeSystem,
	[ProtoEnum(Name = "SkillVerifyType_GM")]
	SkillVerifyTypeGM,
	[ProtoEnum(Name = "SkillVerifyType_HeroGrade")]
	SkillVerifyTypeHeroGrade,
	[ProtoEnum(Name = "SkillVerifyType_Equip")]
	SkillVerifyTypeEquip,
	[ProtoEnum(Name = "SkillVerifyType_SMonster")]
	SkillVerifyTypeSMonster,
	[ProtoEnum(Name = "SkillVerifyType_MapItem")]
	SkillVerifyTypeMapItem,
	[ProtoEnum(Name = "SkillVerifyType_SAdd")]
	SkillVerifyTypeSAdd,
	[ProtoEnum(Name = "SkillVerifyType_SWaitClient")]
	SkillVerifyTypeSWaitClient
}
