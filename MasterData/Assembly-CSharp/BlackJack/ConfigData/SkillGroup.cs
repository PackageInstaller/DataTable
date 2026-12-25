using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SkillGroup
{
	[OriginalName("SkillGroup_Attack")]
	SkillGroup_Attack = 0,
	[OriginalName("SkillGroup_Heal")]
	SkillGroup_Heal = 1,
	[OriginalName("SkillGroup_SelfEnhance")]
	SkillGroup_SelfEnhance = 2,
	[OriginalName("SkillGroup_Enhance")]
	SkillGroup_Enhance = 3,
	[OriginalName("SkillGroup_Weak")]
	SkillGroup_Weak = 4,
	[OriginalName("SkillGroup_Teleport")]
	SkillGroup_Teleport = 5,
	[OriginalName("SkillGroup_Physic")]
	SkillGroup_Physic = 6,
	[OriginalName("SkillGroup_Magic")]
	SkillGroup_Magic = 7,
	[OriginalName("SkillGroup_Damage")]
	SkillGroup_Damage = 8,
	[OriginalName("SkillGroup_Absolute")]
	SkillGroup_Absolute = 9,
	[OriginalName("SkillGroup_Normal")]
	SkillGroup_Normal = 10,
	[OriginalName("SkillGroup_Skill")]
	SkillGroup_Skill = 11,
	[OriginalName("SkillGroup_Melee")]
	SkillGroup_Melee = 12,
	[OriginalName("SkillGroup_Range")]
	SkillGroup_Range = 13,
	[OriginalName("SkillGroup_Summon")]
	SkillGroup_Summon = 14,
	[OriginalName("SkillGroup_Battle")]
	SkillGroup_Battle = 15,
	[OriginalName("SkillGroup_ActiveSkill")]
	SkillGroup_ActiveSkill = 16,
	[OriginalName("SkillGroup_Show")]
	SkillGroup_Show = 17,
	[OriginalName("SkillGroup_Limits")]
	SkillGroup_Limits = 18,
	[OriginalName("SkillGroup_Single")]
	SkillGroup_Single = 19,
	[OriginalName("SkillGroup_SingleAttack")]
	SkillGroup_SingleAttack = 21,
	[OriginalName("SkillGroup_SingleHeal")]
	SkillGroup_SingleHeal = 22,
	[OriginalName("SkillGroup_SingleArmorEnhance")]
	SkillGroup_SingleArmorEnhance = 23,
	[OriginalName("SkillGroup_SingleAttackEnhance")]
	SkillGroup_SingleAttackEnhance = 24,
	[OriginalName("SkillGroup_SingleWeak")]
	SkillGroup_SingleWeak = 25,
	[OriginalName("SkillGroup_SingleDisperseBuff")]
	SkillGroup_SingleDisperseBuff = 26,
	[OriginalName("SkillGroup_SingleDisperseDebuff")]
	SkillGroup_SingleDisperseDebuff = 27,
	[OriginalName("SkillGroup_SingleMinusCoolDown")]
	SkillGroup_SingleMinusCoolDown = 28,
	[OriginalName("SkillGroup_AOEAttack")]
	SkillGroup_AOEAttack = 31,
	[OriginalName("SkillGroup_AOEHeal")]
	SkillGroup_AOEHeal = 32,
	[OriginalName("SkillGroup_AOEEnhance")]
	SkillGroup_AOEEnhance = 33,
	[OriginalName("SkillGroup_AOEWeak")]
	SkillGroup_AOEWeak = 34,
	[OriginalName("SkillGroup_AOEDisperseBuff")]
	SkillGroup_AOEDisperseBuff = 35,
	[OriginalName("SkillGroup_AOEDisperseDebuff")]
	SkillGroup_AOEDisperseDebuff = 36,
	[OriginalName("SkillGroup_AOEMinusCoolDown")]
	SkillGroup_AOEMinusCoolDown = 37,
	[OriginalName("SkillGroup_Protected")]
	SkillGroup_Protected = 41,
	[OriginalName("SkillGroup_ActiveAgin")]
	SkillGroup_ActiveAgin = 42,
	[OriginalName("SkillGroup_Aura")]
	SkillGroup_Aura = 43,
	[OriginalName("SkillGroup_Cooperate")]
	SkillGroup_Cooperate = 44,
	[OriginalName("SkillGroup_Trap")]
	SkillGroup_Trap = 45,
	[OriginalName("SkillGroup_CooperateEnhance")]
	SkillGroup_CooperateEnhance = 46,
	[OriginalName("SkillGroup_CooperateAttack")]
	SkillGroup_CooperateAttack = 47,
	[OriginalName("SkillGroup_DamageShare")]
	SkillGroup_DamageShare = 48,
	[OriginalName("SkillGroup_BossAOE")]
	SkillGroup_BossAOE = 49,
	[OriginalName("SkillGroup_Traction")]
	SkillGroup_Traction = 50,
	[OriginalName("SkillGroup_TeleportAttackEnhance")]
	SkillGroup_TeleportAttackEnhance = 51,
	[OriginalName("SkillGroup_TeleportArmorEnhance")]
	SkillGroup_TeleportArmorEnhance = 52,
	[OriginalName("SkillGroup_SuperSingleAttack")]
	SkillGroup_SuperSingleAttack = 53,
	[OriginalName("SkillGroup_SuperBattle")]
	SkillGroup_SuperBattle = 54,
	[OriginalName("SkillGroup_ExtraSkill")]
	SkillGroup_ExtraSkill = 55,
	[OriginalName("SkillGroup_FacilitieWeak")]
	SkillGroup_FacilitieWeak = 56,
	[OriginalName("SkillGroup_FacilitieEnhance")]
	SkillGroup_FacilitieEnhance = 57,
	[OriginalName("SkillGroup_ZhiShi")]
	SkillGroup_ZhiShi = 58,
	[OriginalName("SkillGroup_ArtifactSkill")]
	SkillGroup_ArtifactSkill = 70,
	[OriginalName("SkillGroup_HealAndConvertSummon")]
	SkillGroup_HealAndConvertSummon = 71
}
