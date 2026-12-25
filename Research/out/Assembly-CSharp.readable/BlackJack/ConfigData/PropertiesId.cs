using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PropertiesId
{
	[OriginalName("PropertiesId_Level")]
	PropertiesId_Level = 0,
	[OriginalName("PropertiesId_HpBaseMax")]
	PropertiesId_HpBaseMax = 1,
	[OriginalName("PropertiesId_PhysicDefendBase")]
	PropertiesId_PhysicDefendBase = 2,
	[OriginalName("PropertiesId_MagicDefendBase")]
	PropertiesId_MagicDefendBase = 3,
	[OriginalName("PropertiesId_AttackBase")]
	PropertiesId_AttackBase = 4,
	[OriginalName("PropertiesId_SpiritBase")]
	PropertiesId_SpiritBase = 5,
	[OriginalName("PropertiesId_SpeedBase")]
	PropertiesId_SpeedBase = 6,
	[OriginalName("PropertiesId_MovePointBaseMax")]
	PropertiesId_MovePointBaseMax = 7,
	[OriginalName("PropertiesId_HpMaxGrowth")]
	PropertiesId_HpMaxGrowth = 8,
	[OriginalName("PropertiesId_PhysicDefendGrowth")]
	PropertiesId_PhysicDefendGrowth = 9,
	[OriginalName("PropertiesId_MagicDefendGrowth")]
	PropertiesId_MagicDefendGrowth = 10,
	[OriginalName("PropertiesId_AttackGrowth")]
	PropertiesId_AttackGrowth = 11,
	[OriginalName("PropertiesId_SpiritGrowth")]
	PropertiesId_SpiritGrowth = 12,
	[OriginalName("PropertiesId_CriticalBaseAdd")]
	PropertiesId_CriticalBaseAdd = 13,
	[OriginalName("PropertiesId_HpAdditional_S")]
	PropertiesId_HpAdditional_S = 14,
	[OriginalName("PropertiesId_HpMaxMult_S")]
	PropertiesId_HpMaxMult_S = 15,
	[OriginalName("PropertiesId_PhysicDefendAdditional_S")]
	PropertiesId_PhysicDefendAdditional_S = 16,
	[OriginalName("PropertiesId_PhysicDefendMult_S")]
	PropertiesId_PhysicDefendMult_S = 17,
	[OriginalName("PropertiesId_MagicDefendAdditional_S")]
	PropertiesId_MagicDefendAdditional_S = 18,
	[OriginalName("PropertiesId_MagicDefendMult_S")]
	PropertiesId_MagicDefendMult_S = 19,
	[OriginalName("PropertiesId_AttackAdditional_S")]
	PropertiesId_AttackAdditional_S = 20,
	[OriginalName("PropertiesId_AttackMult_S")]
	PropertiesId_AttackMult_S = 21,
	[OriginalName("PropertiesId_SpiritAdditional_S")]
	PropertiesId_SpiritAdditional_S = 22,
	[OriginalName("PropertiesId_SpiritMult_S")]
	PropertiesId_SpiritMult_S = 23,
	[OriginalName("PropertiesId_SpeedAdditional_S")]
	PropertiesId_SpeedAdditional_S = 24,
	[OriginalName("PropertiesId_SpeedMult_S")]
	PropertiesId_SpeedMult_S = 25,
	[OriginalName("PropertiesId_MovePointAddMax_S")]
	PropertiesId_MovePointAddMax_S = 26,
	[OriginalName("PropertiesId_PhysicDamageAdditionalAdd_S")]
	PropertiesId_PhysicDamageAdditionalAdd_S = 27,
	[OriginalName("PropertiesId_MagicDamageAdditionalAdd_S")]
	PropertiesId_MagicDamageAdditionalAdd_S = 28,
	[OriginalName("PropertiesId_TotalDamageAdd_S")]
	PropertiesId_TotalDamageAdd_S = 29,
	[OriginalName("PropertiesId_HealAdd_S")]
	PropertiesId_HealAdd_S = 30,
	[OriginalName("PropertiesId_PhysicDamageAdditionalSub_S")]
	PropertiesId_PhysicDamageAdditionalSub_S = 31,
	[OriginalName("PropertiesId_MagicDamageAdditionalSub_S")]
	PropertiesId_MagicDamageAdditionalSub_S = 32,
	[OriginalName("PropertiesId_TotalDamageSub_S")]
	PropertiesId_TotalDamageSub_S = 33,
	[OriginalName("PropertiesId_BeHealSub_S")]
	PropertiesId_BeHealSub_S = 34,
	[OriginalName("PropertiesId_Vampire_S")]
	PropertiesId_Vampire_S = 35,
	[OriginalName("PropertiesId_FightbackAttackDamageMult_S")]
	PropertiesId_FightbackAttackDamageMult_S = 36,
	[OriginalName("PropertiesId_DamageFeedback_S")]
	PropertiesId_DamageFeedback_S = 37,
	[OriginalName("PropertiesId_DodgeRateAdditional_S")]
	PropertiesId_DodgeRateAdditional_S = 38,
	[OriginalName("PropertiesId_CriticalRateAdditional_S")]
	PropertiesId_CriticalRateAdditional_S = 39,
	[OriginalName("PropertiesId_CriticalAddAdditional_S")]
	PropertiesId_CriticalAddAdditional_S = 40,
	[OriginalName("PropertiesId_PhysicDefendBreakThroughAdditional_S")]
	PropertiesId_PhysicDefendBreakThroughAdditional_S = 41,
	[OriginalName("PropertiesId_MagicDefendBreakThroughAdditional_S")]
	PropertiesId_MagicDefendBreakThroughAdditional_S = 42,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Fire_S")]
	PropertiesId_ActorSignEnhance_Ice2Fire_S = 43,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Ice_S")]
	PropertiesId_ActorSignEnhance_Electricity2Ice_S = 44,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Electricity_S")]
	PropertiesId_ActorSignEnhance_Fire2Electricity_S = 45,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2Shadow_S")]
	PropertiesId_ActorSignEnhance_Light2Shadow_S = 46,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Light_S")]
	PropertiesId_ActorSignEnhance_Shadow2Light_S = 47,
	[OriginalName("PropertiesId_HpAdditional_D")]
	PropertiesId_HpAdditional_D = 48,
	[OriginalName("PropertiesId_HpMaxMult_D")]
	PropertiesId_HpMaxMult_D = 49,
	[OriginalName("PropertiesId_PhysicDefendAdditional_D")]
	PropertiesId_PhysicDefendAdditional_D = 50,
	[OriginalName("PropertiesId_PhysicDefendMult_D")]
	PropertiesId_PhysicDefendMult_D = 51,
	[OriginalName("PropertiesId_MagicDefendAdditional_D")]
	PropertiesId_MagicDefendAdditional_D = 52,
	[OriginalName("PropertiesId_MagicDefendMult_D")]
	PropertiesId_MagicDefendMult_D = 53,
	[OriginalName("PropertiesId_AttackAdditional_D")]
	PropertiesId_AttackAdditional_D = 54,
	[OriginalName("PropertiesId_AttackMult_D")]
	PropertiesId_AttackMult_D = 55,
	[OriginalName("PropertiesId_SpiritAdditional_D")]
	PropertiesId_SpiritAdditional_D = 56,
	[OriginalName("PropertiesId_SpiritMult_D")]
	PropertiesId_SpiritMult_D = 57,
	[OriginalName("PropertiesId_SpeedAdditional_D")]
	PropertiesId_SpeedAdditional_D = 58,
	[OriginalName("PropertiesId_SpeedMult_D")]
	PropertiesId_SpeedMult_D = 59,
	[OriginalName("PropertiesId_MovePointAddMax_D")]
	PropertiesId_MovePointAddMax_D = 60,
	[OriginalName("PropertiesId_TotalDamageAdd_D")]
	PropertiesId_TotalDamageAdd_D = 61,
	[OriginalName("PropertiesId_HealAdd_D")]
	PropertiesId_HealAdd_D = 62,
	[OriginalName("PropertiesId_PhysicDamageAdditionalSub_D")]
	PropertiesId_PhysicDamageAdditionalSub_D = 63,
	[OriginalName("PropertiesId_MagicDamageAdditionalSub_D")]
	PropertiesId_MagicDamageAdditionalSub_D = 64,
	[OriginalName("PropertiesId_TotalDamageSub_D")]
	PropertiesId_TotalDamageSub_D = 65,
	[OriginalName("PropertiesId_BeHealSub_D")]
	PropertiesId_BeHealSub_D = 66,
	[OriginalName("PropertiesId_Vampire_D")]
	PropertiesId_Vampire_D = 67,
	[OriginalName("PropertiesId_HealByVampireAdditional_D")]
	PropertiesId_HealByVampireAdditional_D = 68,
	[OriginalName("PropertiesId_FightbackAttackDamageMult_D")]
	PropertiesId_FightbackAttackDamageMult_D = 69,
	[OriginalName("PropertiesId_DamageFeedback_D")]
	PropertiesId_DamageFeedback_D = 70,
	[OriginalName("PropertiesId_DodgeRateAdditional_D")]
	PropertiesId_DodgeRateAdditional_D = 71,
	[OriginalName("PropertiesId_CriticalRateAdditional_D")]
	PropertiesId_CriticalRateAdditional_D = 72,
	[OriginalName("PropertiesId_CriticalAddAdditional_D")]
	PropertiesId_CriticalAddAdditional_D = 73,
	[OriginalName("PropertiesId_PhysicDefendBreakThroughAdditional_D")]
	PropertiesId_PhysicDefendBreakThroughAdditional_D = 74,
	[OriginalName("PropertiesId_MagicDefendBreakThroughAdditional_D")]
	PropertiesId_MagicDefendBreakThroughAdditional_D = 75,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Fire_D")]
	PropertiesId_ActorSignEnhance_Ice2Fire_D = 76,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Ice_D")]
	PropertiesId_ActorSignEnhance_Electricity2Ice_D = 77,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Electricity_D")]
	PropertiesId_ActorSignEnhance_Fire2Electricity_D = 78,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2Shadow_D")]
	PropertiesId_ActorSignEnhance_Light2Shadow_D = 79,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Light_D")]
	PropertiesId_ActorSignEnhance_Shadow2Light_D = 80,
	[OriginalName("PropertiesId_HpAdditional_NC")]
	PropertiesId_HpAdditional_NC = 81,
	[OriginalName("PropertiesId_HpMaxMult_NC")]
	PropertiesId_HpMaxMult_NC = 82,
	[OriginalName("PropertiesId_PhysicDefendAdditional_NC")]
	PropertiesId_PhysicDefendAdditional_NC = 83,
	[OriginalName("PropertiesId_PhysicDefendMult_NC")]
	PropertiesId_PhysicDefendMult_NC = 84,
	[OriginalName("PropertiesId_MagicDefendAdditional_NC")]
	PropertiesId_MagicDefendAdditional_NC = 85,
	[OriginalName("PropertiesId_MagicDefendMult_NC")]
	PropertiesId_MagicDefendMult_NC = 86,
	[OriginalName("PropertiesId_AttackAdditional_NC")]
	PropertiesId_AttackAdditional_NC = 87,
	[OriginalName("PropertiesId_AttackMult_NC")]
	PropertiesId_AttackMult_NC = 88,
	[OriginalName("PropertiesId_SpiritAdditional_NC")]
	PropertiesId_SpiritAdditional_NC = 89,
	[OriginalName("PropertiesId_SpiritMult_NC")]
	PropertiesId_SpiritMult_NC = 90,
	[OriginalName("PropertiesId_SpeedAdditional_NC")]
	PropertiesId_SpeedAdditional_NC = 91,
	[OriginalName("PropertiesId_SpeedMult_NC")]
	PropertiesId_SpeedMult_NC = 92,
	[OriginalName("PropertiesId_MovePointAddMax_NC")]
	PropertiesId_MovePointAddMax_NC = 93,
	[OriginalName("PropertiesId_TotalDamageAdd_NC")]
	PropertiesId_TotalDamageAdd_NC = 94,
	[OriginalName("PropertiesId_HealAdd_NC")]
	PropertiesId_HealAdd_NC = 95,
	[OriginalName("PropertiesId_PhysicDamageAdditionalSub_NC")]
	PropertiesId_PhysicDamageAdditionalSub_NC = 96,
	[OriginalName("PropertiesId_MagicDamageAdditionalSub_NC")]
	PropertiesId_MagicDamageAdditionalSub_NC = 97,
	[OriginalName("PropertiesId_TotalDamageSub_NC")]
	PropertiesId_TotalDamageSub_NC = 98,
	[OriginalName("PropertiesId_BeHealSub_NC")]
	PropertiesId_BeHealSub_NC = 99,
	[OriginalName("PropertiesId_Vampire_NC")]
	PropertiesId_Vampire_NC = 100,
	[OriginalName("PropertiesId_HealByVampireAdditional_NC")]
	PropertiesId_HealByVampireAdditional_NC = 101,
	[OriginalName("PropertiesId_FightbackAttackDamageMult_NC")]
	PropertiesId_FightbackAttackDamageMult_NC = 102,
	[OriginalName("PropertiesId_DamageFeedback_NC")]
	PropertiesId_DamageFeedback_NC = 103,
	[OriginalName("PropertiesId_DodgeRateAdditional_NC")]
	PropertiesId_DodgeRateAdditional_NC = 104,
	[OriginalName("PropertiesId_CriticalRateAdditional_NC")]
	PropertiesId_CriticalRateAdditional_NC = 105,
	[OriginalName("PropertiesId_CriticalAddAdditional_NC")]
	PropertiesId_CriticalAddAdditional_NC = 106,
	[OriginalName("PropertiesId_PhysicDefendBreakThroughAdditional_NC")]
	PropertiesId_PhysicDefendBreakThroughAdditional_NC = 107,
	[OriginalName("PropertiesId_MagicDefendBreakThroughAdditional_NC")]
	PropertiesId_MagicDefendBreakThroughAdditional_NC = 108,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Fire_NC")]
	PropertiesId_ActorSignEnhance_Ice2Fire_NC = 109,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Ice_NC")]
	PropertiesId_ActorSignEnhance_Electricity2Ice_NC = 110,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Electricity_NC")]
	PropertiesId_ActorSignEnhance_Fire2Electricity_NC = 111,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2Shadow_NC")]
	PropertiesId_ActorSignEnhance_Light2Shadow_NC = 112,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Light_NC")]
	PropertiesId_ActorSignEnhance_Shadow2Light_NC = 113,
	[OriginalName("PropertiesId_SkillHealByVampire")]
	PropertiesId_SkillHealByVampire = 114,
	[OriginalName("PropertiesId_SkillCriticalRate")]
	PropertiesId_SkillCriticalRate = 115,
	[OriginalName("PropertiesId_SkillCriticalAdd")]
	PropertiesId_SkillCriticalAdd = 116,
	[OriginalName("PropertiesId_SkillPhysicDefendBreakThrough")]
	PropertiesId_SkillPhysicDefendBreakThrough = 117,
	[OriginalName("PropertiesId_SkillMagicDefendBreakThrough")]
	PropertiesId_SkillMagicDefendBreakThrough = 118,
	[OriginalName("PropertiesId_SkillDamageBaseAdd")]
	PropertiesId_SkillDamageBaseAdd = 119,
	[OriginalName("PropertiesId_SkillDamagePropAddParam1")]
	PropertiesId_SkillDamagePropAddParam1 = 120,
	[OriginalName("PropertiesId_SkillDamagePropAddParam2")]
	PropertiesId_SkillDamagePropAddParam2 = 121,
	[OriginalName("PropertiesId_SkillDamagePropAddParam3")]
	PropertiesId_SkillDamagePropAddParam3 = 122,
	[OriginalName("PropertiesId_HpMax_F")]
	PropertiesId_HpMax_F = 123,
	[OriginalName("PropertiesId_PhysicDefend_F")]
	PropertiesId_PhysicDefend_F = 124,
	[OriginalName("PropertiesId_MagicDefend_F")]
	PropertiesId_MagicDefend_F = 125,
	[OriginalName("PropertiesId_Attack_F")]
	PropertiesId_Attack_F = 126,
	[OriginalName("PropertiesId_Spirit_F")]
	PropertiesId_Spirit_F = 127,
	[OriginalName("PropertiesId_Speed_F")]
	PropertiesId_Speed_F = 128,
	[OriginalName("PropertiesId_MovePointMax_F")]
	PropertiesId_MovePointMax_F = 129,
	[OriginalName("PropertiesId_PhysicDamageAdd_F")]
	PropertiesId_PhysicDamageAdd_F = 130,
	[OriginalName("PropertiesId_MagicDamageAdd_F")]
	PropertiesId_MagicDamageAdd_F = 131,
	[OriginalName("PropertiesId_AbsoluteDamageAdd_F")]
	PropertiesId_AbsoluteDamageAdd_F = 132,
	[OriginalName("PropertiesId_HealAdd_F")]
	PropertiesId_HealAdd_F = 133,
	[OriginalName("PropertiesId_PhysicDamageSub_F")]
	PropertiesId_PhysicDamageSub_F = 134,
	[OriginalName("PropertiesId_MagicDamageSub_F")]
	PropertiesId_MagicDamageSub_F = 135,
	[OriginalName("PropertiesId_AbsoluteDamageSub_F")]
	PropertiesId_AbsoluteDamageSub_F = 136,
	[OriginalName("PropertiesId_BeHealSub_F")]
	PropertiesId_BeHealSub_F = 137,
	[OriginalName("PropertiesId_Vampire_F")]
	PropertiesId_Vampire_F = 138,
	[OriginalName("PropertiesId_HealByVampire_F")]
	PropertiesId_HealByVampire_F = 139,
	[OriginalName("PropertiesId_FightbackAttackDamageMult_F")]
	PropertiesId_FightbackAttackDamageMult_F = 140,
	[OriginalName("PropertiesId_DamageFeedback_F")]
	PropertiesId_DamageFeedback_F = 141,
	[OriginalName("PropertiesId_DodgeRate_F")]
	PropertiesId_DodgeRate_F = 142,
	[OriginalName("PropertiesId_CriticalRate_F")]
	PropertiesId_CriticalRate_F = 143,
	[OriginalName("PropertiesId_CriticalAdd_F")]
	PropertiesId_CriticalAdd_F = 144,
	[OriginalName("PropertiesId_PhysicDefendBreakThrough_F")]
	PropertiesId_PhysicDefendBreakThrough_F = 145,
	[OriginalName("PropertiesId_MagicDefendBreakThrough_F")]
	PropertiesId_MagicDefendBreakThrough_F = 146,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Fire_F")]
	PropertiesId_ActorSignEnhance_Ice2Fire_F = 147,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Ice_F")]
	PropertiesId_ActorSignEnhance_Electricity2Ice_F = 148,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Electricity_F")]
	PropertiesId_ActorSignEnhance_Fire2Electricity_F = 149,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2Shadow_F")]
	PropertiesId_ActorSignEnhance_Light2Shadow_F = 150,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Light_F")]
	PropertiesId_ActorSignEnhance_Shadow2Light_F = 151,
	[OriginalName("PropertiesId_OugiPowerPointMaxBase")]
	PropertiesId_OugiPowerPointMaxBase = 152,
	[OriginalName("PropertiesId_OugiPowerPointMaxAdditional_S")]
	PropertiesId_OugiPowerPointMaxAdditional_S = 153,
	[OriginalName("PropertiesId_OugiPowerPointMax_F")]
	PropertiesId_OugiPowerPointMax_F = 154,
	[OriginalName("PropertiesId_OugiPowerPointInitAdditional_S")]
	PropertiesId_OugiPowerPointInitAdditional_S = 155,
	[OriginalName("PropertiesId_OugiPowerPointInit_F")]
	PropertiesId_OugiPowerPointInit_F = 156,
	[OriginalName("PropertiesId_OugiPowerPointAddOnBattleTurnEndBase")]
	PropertiesId_OugiPowerPointAddOnBattleTurnEndBase = 157,
	[OriginalName("PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_S")]
	PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_S = 158,
	[OriginalName("PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_D")]
	PropertiesId_OugiPowerPointAddOnBattleTurnEndAdditional_D = 159,
	[OriginalName("PropertiesId_OugiPowerPointAddOnBattleTurnEnd_F")]
	PropertiesId_OugiPowerPointAddOnBattleTurnEnd_F = 160,
	[OriginalName("PropertiesId_PhysicDefendAura_NC")]
	PropertiesId_PhysicDefendAura_NC = 161,
	[OriginalName("PropertiesId_MagicDefendAura_NC")]
	PropertiesId_MagicDefendAura_NC = 162,
	[OriginalName("PropertiesId_AttackAura_NC")]
	PropertiesId_AttackAura_NC = 163,
	[OriginalName("PropertiesId_SpiritAura_NC")]
	PropertiesId_SpiritAura_NC = 164,
	[OriginalName("PropertiesId_OugiPowerPointAddAfterAttack_NC")]
	PropertiesId_OugiPowerPointAddAfterAttack_NC = 165,
	[OriginalName("PropertiesId_HpBaseMaxMult_S")]
	PropertiesId_HpBaseMaxMult_S = 166,
	[OriginalName("PropertiesId_PhysicDefendBaseMult_S")]
	PropertiesId_PhysicDefendBaseMult_S = 167,
	[OriginalName("PropertiesId_MagicDefendBaseMult_S")]
	PropertiesId_MagicDefendBaseMult_S = 168,
	[OriginalName("PropertiesId_AttackBaseMult_S")]
	PropertiesId_AttackBaseMult_S = 169,
	[OriginalName("PropertiesId_SpiritBaseMult_S")]
	PropertiesId_SpiritBaseMult_S = 170,
	[OriginalName("PropertiesId_CriticalRateBase_S")]
	PropertiesId_CriticalRateBase_S = 171,
	[OriginalName("PropertiesId_HpMaxWeapon_S")]
	PropertiesId_HpMaxWeapon_S = 172,
	[OriginalName("PropertiesId_PhysicDefendWeapon_S")]
	PropertiesId_PhysicDefendWeapon_S = 173,
	[OriginalName("PropertiesId_MagicDefendWeapon_S")]
	PropertiesId_MagicDefendWeapon_S = 174,
	[OriginalName("PropertiesId_AttackWeapon_S")]
	PropertiesId_AttackWeapon_S = 175,
	[OriginalName("PropertiesId_SpiritWeapon_S")]
	PropertiesId_SpiritWeapon_S = 176,
	[OriginalName("PropertiesId_AddParamWeapon_S")]
	PropertiesId_AddParamWeapon_S = 177,
	[OriginalName("PropertiesId_AdditionalCommonSkillSelectRange_D")]
	PropertiesId_AdditionalCommonSkillSelectRange_D = 178,
	[OriginalName("PropertiesId_AdditionalSkillSelectRange_D")]
	PropertiesId_AdditionalSkillSelectRange_D = 179,
	[OriginalName("PropertiesId_AdditionalSkillEffectRange_D")]
	PropertiesId_AdditionalSkillEffectRange_D = 180,
	[OriginalName("PropertiesId_SkillDamagePropAddParam4")]
	PropertiesId_SkillDamagePropAddParam4 = 181,
	[OriginalName("PropertiesId_HigherTotalDamageAdd_D")]
	PropertiesId_HigherTotalDamageAdd_D = 182,
	[OriginalName("PropertiesId_HigherTotalDamageAdd_NC")]
	PropertiesId_HigherTotalDamageAdd_NC = 183,
	[OriginalName("PropertiesId_MovePointBonus_D")]
	PropertiesId_MovePointBonus_D = 184,
	[OriginalName("PropertiesId_SkillDamagePropAddParam5")]
	PropertiesId_SkillDamagePropAddParam5 = 185,
	[OriginalName("PropertiesId_SkillDamagePropAddParam6")]
	PropertiesId_SkillDamagePropAddParam6 = 186,
	[OriginalName("PropertiesId_CriticalRateGrowth_S")]
	PropertiesId_CriticalRateGrowth_S = 187,
	[OriginalName("PropertiesId_FireDamageAdditionalSub_S")]
	PropertiesId_FireDamageAdditionalSub_S = 188,
	[OriginalName("PropertiesId_IceDamageAdditionalSub_S")]
	PropertiesId_IceDamageAdditionalSub_S = 189,
	[OriginalName("PropertiesId_ElectricityDamageAdditionalSub_S")]
	PropertiesId_ElectricityDamageAdditionalSub_S = 190,
	[OriginalName("PropertiesId_LightDamageAdditionalSub_S")]
	PropertiesId_LightDamageAdditionalSub_S = 191,
	[OriginalName("PropertiesId_ShadowDamageAdditionalSub_S")]
	PropertiesId_ShadowDamageAdditionalSub_S = 192,
	[OriginalName("PropertiesId_FireDamageAdditionalSub_D")]
	PropertiesId_FireDamageAdditionalSub_D = 193,
	[OriginalName("PropertiesId_IceDamageAdditionalSub_D")]
	PropertiesId_IceDamageAdditionalSub_D = 194,
	[OriginalName("PropertiesId_ElectricityDamageAdditionalSub_D")]
	PropertiesId_ElectricityDamageAdditionalSub_D = 195,
	[OriginalName("PropertiesId_LightDamageAdditionalSub_D")]
	PropertiesId_LightDamageAdditionalSub_D = 196,
	[OriginalName("PropertiesId_ShadowDamageAdditionalSub_D")]
	PropertiesId_ShadowDamageAdditionalSub_D = 197,
	[OriginalName("PropertiesId_FireDamageAdditionalSub_NC")]
	PropertiesId_FireDamageAdditionalSub_NC = 198,
	[OriginalName("PropertiesId_IceDamageAdditionalSub_NC")]
	PropertiesId_IceDamageAdditionalSub_NC = 199,
	[OriginalName("PropertiesId_ElectricityDamageAdditionalSub_NC")]
	PropertiesId_ElectricityDamageAdditionalSub_NC = 200,
	[OriginalName("PropertiesId_LightDamageAdditionalSub_NC")]
	PropertiesId_LightDamageAdditionalSub_NC = 201,
	[OriginalName("PropertiesId_ShadowDamageAdditionalSub_NC")]
	PropertiesId_ShadowDamageAdditionalSub_NC = 202,
	[OriginalName("PropertiesId_FireDamageAdditionalSub_F")]
	PropertiesId_FireDamageAdditionalSub_F = 203,
	[OriginalName("PropertiesId_IceDamageAdditionalSub_F")]
	PropertiesId_IceDamageAdditionalSub_F = 204,
	[OriginalName("PropertiesId_ElectricityDamageAdditionalSub_F")]
	PropertiesId_ElectricityDamageAdditionalSub_F = 205,
	[OriginalName("PropertiesId_LightDamageAdditionalSub_F")]
	PropertiesId_LightDamageAdditionalSub_F = 206,
	[OriginalName("PropertiesId_ShadowDamageAdditionalSub_F")]
	PropertiesId_ShadowDamageAdditionalSub_F = 207,
	[OriginalName("PropertiesId_HpMaxWhite_F")]
	PropertiesId_HpMaxWhite_F = 208,
	[OriginalName("PropertiesId_PhysicDefendWhite_F")]
	PropertiesId_PhysicDefendWhite_F = 209,
	[OriginalName("PropertiesId_MagicDefendWhite_F")]
	PropertiesId_MagicDefendWhite_F = 210,
	[OriginalName("PropertiesId_AttackWhite_F")]
	PropertiesId_AttackWhite_F = 211,
	[OriginalName("PropertiesId_SpiritWhite_F")]
	PropertiesId_SpiritWhite_F = 212,
	[OriginalName("PropertiesId_CriticalRateWhite_F")]
	PropertiesId_CriticalRateWhite_F = 213,
	[OriginalName("PropertiesId_HpMaxWeapon_F")]
	PropertiesId_HpMaxWeapon_F = 214,
	[OriginalName("PropertiesId_PhysicDefendWeapon_F")]
	PropertiesId_PhysicDefendWeapon_F = 215,
	[OriginalName("PropertiesId_MagicDefendWeapon_F")]
	PropertiesId_MagicDefendWeapon_F = 216,
	[OriginalName("PropertiesId_AttackWeapon_F")]
	PropertiesId_AttackWeapon_F = 217,
	[OriginalName("PropertiesId_SpiritWeapon_F")]
	PropertiesId_SpiritWeapon_F = 218,
	[OriginalName("PropertiesId_CriticalRateWeapon_F")]
	PropertiesId_CriticalRateWeapon_F = 219,
	[OriginalName("PropertiesId_SkillDamagePropAddParam7")]
	PropertiesId_SkillDamagePropAddParam7 = 220,
	[OriginalName("PropertiesId_HpMaxWeaponBase_S")]
	PropertiesId_HpMaxWeaponBase_S = 221,
	[OriginalName("PropertiesId_PhysicDefendWeaponBase_S")]
	PropertiesId_PhysicDefendWeaponBase_S = 222,
	[OriginalName("PropertiesId_MagicDefendWeaponBase_S")]
	PropertiesId_MagicDefendWeaponBase_S = 223,
	[OriginalName("PropertiesId_AttackWeaponBase_S")]
	PropertiesId_AttackWeaponBase_S = 224,
	[OriginalName("PropertiesId_SpiritWeaponBase_S")]
	PropertiesId_SpiritWeaponBase_S = 225,
	[OriginalName("PropertiesId_CriticalRateWeaponBase_S")]
	PropertiesId_CriticalRateWeaponBase_S = 226,
	[OriginalName("PropertiesId_PhysicDefendAdditionalLevel3_NC")]
	PropertiesId_PhysicDefendAdditionalLevel3_NC = 227,
	[OriginalName("PropertiesId_MagicDefendAdditionalLevel3_NC")]
	PropertiesId_MagicDefendAdditionalLevel3_NC = 228,
	[OriginalName("PropertiesId_AttackAdditionalLevel3_NC")]
	PropertiesId_AttackAdditionalLevel3_NC = 229,
	[OriginalName("PropertiesId_SpiritAdditionalLevel3_NC")]
	PropertiesId_SpiritAdditionalLevel3_NC = 230,
	[OriginalName("PropertiesId_PhysicDefendAdditionalLevel2_NC")]
	PropertiesId_PhysicDefendAdditionalLevel2_NC = 231,
	[OriginalName("PropertiesId_PhysicDefendMultLevel2_NC")]
	PropertiesId_PhysicDefendMultLevel2_NC = 232,
	[OriginalName("PropertiesId_MagicDefendAdditionalLevel2_NC")]
	PropertiesId_MagicDefendAdditionalLevel2_NC = 233,
	[OriginalName("PropertiesId_MagicDefendMultLevel2_NC")]
	PropertiesId_MagicDefendMultLevel2_NC = 234,
	[OriginalName("PropertiesId_AttackAdditionalLevel2_NC")]
	PropertiesId_AttackAdditionalLevel2_NC = 235,
	[OriginalName("PropertiesId_AttackMultLevel2_NC")]
	PropertiesId_AttackMultLevel2_NC = 236,
	[OriginalName("PropertiesId_SpiritAdditionalLevel2_NC")]
	PropertiesId_SpiritAdditionalLevel2_NC = 237,
	[OriginalName("PropertiesId_SpiritMultLevel2_NC")]
	PropertiesId_SpiritMultLevel2_NC = 238,
	[OriginalName("PropertiesId_PhysicDamageAdditionalAddLevel2_NC")]
	PropertiesId_PhysicDamageAdditionalAddLevel2_NC = 239,
	[OriginalName("PropertiesId_MagicDamageAdditionalAddLevel2_NC")]
	PropertiesId_MagicDamageAdditionalAddLevel2_NC = 240,
	[OriginalName("PropertiesId_TotalDamageAddLevel2_NC")]
	PropertiesId_TotalDamageAddLevel2_NC = 241,
	[OriginalName("PropertiesId_HealAddLevel2_NC")]
	PropertiesId_HealAddLevel2_NC = 242,
	[OriginalName("PropertiesId_PhysicDamageAdditionalSubLevel2_NC")]
	PropertiesId_PhysicDamageAdditionalSubLevel2_NC = 243,
	[OriginalName("PropertiesId_MagicDamageAdditionalSubLevel2_NC")]
	PropertiesId_MagicDamageAdditionalSubLevel2_NC = 244,
	[OriginalName("PropertiesId_TotalDamageSubLevel2_NC")]
	PropertiesId_TotalDamageSubLevel2_NC = 245,
	[OriginalName("PropertiesId_BeHealSubLevel2_NC")]
	PropertiesId_BeHealSubLevel2_NC = 246,
	[OriginalName("PropertiesId_FightbackAttackDamageMultLevel2_NC")]
	PropertiesId_FightbackAttackDamageMultLevel2_NC = 247,
	[OriginalName("PropertiesId_DodgeRateAdditionalLevel2_NC")]
	PropertiesId_DodgeRateAdditionalLevel2_NC = 248,
	[OriginalName("PropertiesId_CriticalRateAdditionalLevel2_NC")]
	PropertiesId_CriticalRateAdditionalLevel2_NC = 249,
	[OriginalName("PropertiesId_CriticalAddAdditionalLevel2_NC")]
	PropertiesId_CriticalAddAdditionalLevel2_NC = 250,
	[OriginalName("PropertiesId_PhysicDefendBreakThroughAdditionalLevel2_NC")]
	PropertiesId_PhysicDefendBreakThroughAdditionalLevel2_NC = 251,
	[OriginalName("PropertiesId_MagicDefendBreakThroughAdditionalLevel2_NC")]
	PropertiesId_MagicDefendBreakThroughAdditionalLevel2_NC = 252,
	[OriginalName("PropertiesId_ShieldHpBaseMax")]
	PropertiesId_ShieldHpBaseMax = 253,
	[OriginalName("PropertiesId_ShieldHpMaxGrowth")]
	PropertiesId_ShieldHpMaxGrowth = 254,
	[OriginalName("PropertiesId_ShieldHpMax_F")]
	PropertiesId_ShieldHpMax_F = 255,
	[OriginalName("PropertiesId_DoubleHitAttackDamageMult_S")]
	PropertiesId_DoubleHitAttackDamageMult_S = 256,
	[OriginalName("PropertiesId_DoubleHitAttackDamageMult_D")]
	PropertiesId_DoubleHitAttackDamageMult_D = 257,
	[OriginalName("PropertiesId_DoubleHitAttackDamageMult_NC")]
	PropertiesId_DoubleHitAttackDamageMult_NC = 258,
	[OriginalName("PropertiesId_DoubleHitAttackDamageMultLevel2_NC")]
	PropertiesId_DoubleHitAttackDamageMultLevel2_NC = 259,
	[OriginalName("PropertiesId_DoubleHitAttackDamageMult_F")]
	PropertiesId_DoubleHitAttackDamageMult_F = 260,
	[OriginalName("PropertiesId_ChaseHitAttackDamageMult_S")]
	PropertiesId_ChaseHitAttackDamageMult_S = 261,
	[OriginalName("PropertiesId_ChaseHitAttackDamageMult_D")]
	PropertiesId_ChaseHitAttackDamageMult_D = 262,
	[OriginalName("PropertiesId_ChaseHitAttackDamageMult_NC")]
	PropertiesId_ChaseHitAttackDamageMult_NC = 263,
	[OriginalName("PropertiesId_ChaseHitAttackDamageMultLevel2_NC")]
	PropertiesId_ChaseHitAttackDamageMultLevel2_NC = 264,
	[OriginalName("PropertiesId_ChaseHitAttackDamageMult_F")]
	PropertiesId_ChaseHitAttackDamageMult_F = 265,
	[OriginalName("PropertiesId_CriticalRateMult_S")]
	PropertiesId_CriticalRateMult_S = 266,
	[OriginalName("PropertiesId_CriticalRateMult_D")]
	PropertiesId_CriticalRateMult_D = 267,
	[OriginalName("PropertiesId_CriticalRateMult_NC")]
	PropertiesId_CriticalRateMult_NC = 268,
	[OriginalName("PropertiesId_CriticalRateMult2_NC")]
	PropertiesId_CriticalRateMult2_NC = 269,
	[OriginalName("PropertiesId_RealCriticalRate_D")]
	PropertiesId_RealCriticalRate_D = 270,
	[OriginalName("PropertiesId_RealCriticalRate_F")]
	PropertiesId_RealCriticalRate_F = 271,
	[OriginalName("PropertiesId_CriticalRateSub_S")]
	PropertiesId_CriticalRateSub_S = 272,
	[OriginalName("PropertiesId_CriticalRateSub_D")]
	PropertiesId_CriticalRateSub_D = 273,
	[OriginalName("PropertiesId_CriticalRateSub_NC")]
	PropertiesId_CriticalRateSub_NC = 274,
	[OriginalName("PropertiesId_CriticalRateSub_F")]
	PropertiesId_CriticalRateSub_F = 275,
	[OriginalName("PropertiesId_CriticalAddSub_S")]
	PropertiesId_CriticalAddSub_S = 276,
	[OriginalName("PropertiesId_CriticalAddSub_D")]
	PropertiesId_CriticalAddSub_D = 277,
	[OriginalName("PropertiesId_CriticalAddSub_NC")]
	PropertiesId_CriticalAddSub_NC = 278,
	[OriginalName("PropertiesId_CriticalAddSub_F")]
	PropertiesId_CriticalAddSub_F = 279,
	[OriginalName("PropertiesId_HpMultDamageSub_S")]
	PropertiesId_HpMultDamageSub_S = 280,
	[OriginalName("PropertiesId_HpMultDamageSub_D")]
	PropertiesId_HpMultDamageSub_D = 281,
	[OriginalName("PropertiesId_HpMultDamageSub_F")]
	PropertiesId_HpMultDamageSub_F = 282,
	[OriginalName("PropertiesId_HigherTotalDamageSub_D")]
	PropertiesId_HigherTotalDamageSub_D = 283,
	[OriginalName("PropertiesId_HigherTotalDamageSub_NC")]
	PropertiesId_HigherTotalDamageSub_NC = 284,
	[OriginalName("PropertiesId_TotalSignEnhance_S")]
	PropertiesId_TotalSignEnhance_S = 285,
	[OriginalName("PropertiesId_TotalSignEnhance_D")]
	PropertiesId_TotalSignEnhance_D = 286,
	[OriginalName("PropertiesId_TotalSignEnhance_NC")]
	PropertiesId_TotalSignEnhance_NC = 287,
	[OriginalName("PropertiesId_DoubleHitAttackBaseDamageMult_S")]
	PropertiesId_DoubleHitAttackBaseDamageMult_S = 288,
	[OriginalName("PropertiesId_DoubleHitAttackBaseDamageMult_D")]
	PropertiesId_DoubleHitAttackBaseDamageMult_D = 289,
	[OriginalName("PropertiesId_DoubleHitAttackBaseDamageMult_NC")]
	PropertiesId_DoubleHitAttackBaseDamageMult_NC = 290,
	[OriginalName("PropertiesId_DoubleHitAttackBaseDamageMultLevel2_NC")]
	PropertiesId_DoubleHitAttackBaseDamageMultLevel2_NC = 291,
	[OriginalName("PropertiesId_ChaseHitAttackBaseDamageMult_S")]
	PropertiesId_ChaseHitAttackBaseDamageMult_S = 292,
	[OriginalName("PropertiesId_ChaseHitAttackBaseDamageMult_D")]
	PropertiesId_ChaseHitAttackBaseDamageMult_D = 293,
	[OriginalName("PropertiesId_ChaseHitAttackBaseDamageMult_NC")]
	PropertiesId_ChaseHitAttackBaseDamageMult_NC = 294,
	[OriginalName("PropertiesId_ChaseHitAttackBaseDamageMultLevel2_NC")]
	PropertiesId_ChaseHitAttackBaseDamageMultLevel2_NC = 295,
	[OriginalName("PropertiesId_FightbackAttackBaseDamageMult_S")]
	PropertiesId_FightbackAttackBaseDamageMult_S = 296,
	[OriginalName("PropertiesId_FightbackAttackBaseDamageMult_D")]
	PropertiesId_FightbackAttackBaseDamageMult_D = 297,
	[OriginalName("PropertiesId_FightbackAttackBaseDamageMult_NC")]
	PropertiesId_FightbackAttackBaseDamageMult_NC = 298,
	[OriginalName("PropertiesId_FightbackAttackBaseDamageMultLevel2_NC")]
	PropertiesId_FightbackAttackBaseDamageMultLevel2_NC = 299,
	[OriginalName("PropertiesId_AbsoluteDamageAdditionalSub_D")]
	PropertiesId_AbsoluteDamageAdditionalSub_D = 300,
	[OriginalName("PropertiesId_AbsoluteDamageAdditionalSub_NC")]
	PropertiesId_AbsoluteDamageAdditionalSub_NC = 301,
	[OriginalName("PropertiesId_AbsoluteDamageAdditionalSubLevel2_NC")]
	PropertiesId_AbsoluteDamageAdditionalSubLevel2_NC = 302,
	[OriginalName("PropertiesId_AdditionalSingleSkillSelectRange_D")]
	PropertiesId_AdditionalSingleSkillSelectRange_D = 303,
	[OriginalName("PropertiesId_AdditionalAOESkillSelectRange_D")]
	PropertiesId_AdditionalAOESkillSelectRange_D = 304,
	[OriginalName("PropertiesId_CriticalRateBaseMult_S")]
	PropertiesId_CriticalRateBaseMult_S = 305,
	[OriginalName("PropertiesId_ShieldHpAddByHpMaxPercent")]
	PropertiesId_ShieldHpAddByHpMaxPercent = 362,
	[OriginalName("PropertiesId_ShieldHealAdd_F")]
	PropertiesId_ShieldHealAdd_F = 363,
	[OriginalName("PropertiesId_ShieldHealAdd_NC")]
	PropertiesId_ShieldHealAdd_NC = 364,
	[OriginalName("PropertiesId_PhysicDamageAdd_AdditionalLevel3_NC")]
	PropertiesId_PhysicDamageAdd_AdditionalLevel3_NC = 400,
	[OriginalName("PropertiesId_MagicDamageAdd_AdditionalLevel3_NC")]
	PropertiesId_MagicDamageAdd_AdditionalLevel3_NC = 401,
	[OriginalName("PropertiesId_PhysicDefendBreakThrough_AdditionalLevel3_NC")]
	PropertiesId_PhysicDefendBreakThrough_AdditionalLevel3_NC = 402,
	[OriginalName("PropertiesId_MagicDefendBreakThrough_AdditionalLevel3_NC")]
	PropertiesId_MagicDefendBreakThrough_AdditionalLevel3_NC = 403,
	[OriginalName("PropertiesId_MovePointMax_D")]
	PropertiesId_MovePointMax_D = 404,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2Light_S")]
	PropertiesId_ActorSignEnhance_Dusk2Light_S = 410,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Dusk_S")]
	PropertiesId_ActorSignEnhance_Shadow2Dusk_S = 411,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2Light_D")]
	PropertiesId_ActorSignEnhance_Dusk2Light_D = 412,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Dusk_D")]
	PropertiesId_ActorSignEnhance_Shadow2Dusk_D = 413,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2Light_NC")]
	PropertiesId_ActorSignEnhance_Dusk2Light_NC = 414,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Dusk_NC")]
	PropertiesId_ActorSignEnhance_Shadow2Dusk_NC = 415,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2Light_F")]
	PropertiesId_ActorSignEnhance_Dusk2Light_F = 416,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2Dusk_F")]
	PropertiesId_ActorSignEnhance_Shadow2Dusk_F = 417,
	[OriginalName("PropertiesId_DuskDamageAdditionalSub_S")]
	PropertiesId_DuskDamageAdditionalSub_S = 418,
	[OriginalName("PropertiesId_DuskDamageAdditionalSub_D")]
	PropertiesId_DuskDamageAdditionalSub_D = 419,
	[OriginalName("PropertiesId_DuskDamageAdditionalSub_NC")]
	PropertiesId_DuskDamageAdditionalSub_NC = 420,
	[OriginalName("PropertiesId_DuskDamageAdditionalSub_F")]
	PropertiesId_DuskDamageAdditionalSub_F = 421,
	[OriginalName("PropertiesId_TearlessGateDamageAdd_NC")]
	PropertiesId_TearlessGateDamageAdd_NC = 422,
	[OriginalName("PropertiesId_TearlessGateChasingStrikeDamageAdd_NC")]
	PropertiesId_TearlessGateChasingStrikeDamageAdd_NC = 423,
	[OriginalName("PropertiesId_TearlessGateAbsoluteDamageAdd_NC")]
	PropertiesId_TearlessGateAbsoluteDamageAdd_NC = 424,
	[OriginalName("PropertiesId_TearlessGateDamageCount")]
	PropertiesId_TearlessGateDamageCount = 425,
	[OriginalName("PropertiesId_TearlessGateDamageCountAdd_NC")]
	PropertiesId_TearlessGateDamageCountAdd_NC = 426,
	[OriginalName("PropertiesId_TearlessGateDamageCount_F")]
	PropertiesId_TearlessGateDamageCount_F = 427,
	[OriginalName("PropertiesId_TearlessGateDamageProbability")]
	PropertiesId_TearlessGateDamageProbability = 428,
	[OriginalName("PropertiesId_TearlessGateDamageProbabilityAdd_NC")]
	PropertiesId_TearlessGateDamageProbabilityAdd_NC = 429,
	[OriginalName("PropertiesId_TearlessGateDamageProbability_F")]
	PropertiesId_TearlessGateDamageProbability_F = 430,
	[OriginalName("PropertiesId_TearlessGateDamageCritical")]
	PropertiesId_TearlessGateDamageCritical = 431,
	[OriginalName("PropertiesId_TearlessGateDamageCriticalAdd_NC")]
	PropertiesId_TearlessGateDamageCriticalAdd_NC = 432,
	[OriginalName("PropertiesId_TearlessGateDamageCritical_F")]
	PropertiesId_TearlessGateDamageCritical_F = 433,
	[OriginalName("PropertiesId_TearlessGateCriticalDamageMultiplier")]
	PropertiesId_TearlessGateCriticalDamageMultiplier = 434,
	[OriginalName("PropertiesId_TearlessGateCriticalDamageMultiplierAdd_NC")]
	PropertiesId_TearlessGateCriticalDamageMultiplierAdd_NC = 435,
	[OriginalName("PropertiesId_TearlessGateCriticalDamageMultiplier_F")]
	PropertiesId_TearlessGateCriticalDamageMultiplier_F = 436,
	[OriginalName("PropertiesId_TearlessGateTotalDamageSub")]
	PropertiesId_TearlessGateTotalDamageSub = 437,
	[OriginalName("PropertiesId_TearlessGateTotalSignEnhance_NC")]
	PropertiesId_TearlessGateTotalSignEnhance_NC = 438,
	[OriginalName("PropertiesId_FaBaoEnergyRestore_NC")]
	PropertiesId_FaBaoEnergyRestore_NC = 439,
	[OriginalName("PropertiesId_FaBaoEnergyInit_NC")]
	PropertiesId_FaBaoEnergyInit_NC = 440,
	[OriginalName("PropertiesId_FaBaoEnergyRestore_F")]
	PropertiesId_FaBaoEnergyRestore_F = 441,
	[OriginalName("PropertiesId_FaBaoEnergyInit_F")]
	PropertiesId_FaBaoEnergyInit_F = 442,
	[OriginalName("PropertiesId_TearlessGateInvincibleHpLockPercentAdd_NC")]
	PropertiesId_TearlessGateInvincibleHpLockPercentAdd_NC = 443,
	[OriginalName("PropertiesId_TearlessGateDamageMulti_NC")]
	PropertiesId_TearlessGateDamageMulti_NC = 444,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2Fire_S")]
	PropertiesId_ActorSignEnhance_Any2Fire_S = 445,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2Ice_S")]
	PropertiesId_ActorSignEnhance_Any2Ice_S = 446,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2Electricity_S")]
	PropertiesId_ActorSignEnhance_Any2Electricity_S = 447,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2Shadow_S")]
	PropertiesId_ActorSignEnhance_Any2Shadow_S = 448,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2Light_S")]
	PropertiesId_ActorSignEnhance_Any2Light_S = 449,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2Dusk_S")]
	PropertiesId_ActorSignEnhance_Any2Dusk_S = 450,
	[OriginalName("PropertiesId_CommonSkillSelectRangeMax_D")]
	PropertiesId_CommonSkillSelectRangeMax_D = 451,
	[OriginalName("PropertiesId_SkillSelectRangeMax_D")]
	PropertiesId_SkillSelectRangeMax_D = 452,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2God_S")]
	PropertiesId_ActorSignEnhance_Any2God_S = 453,
	[OriginalName("PropertiesId_ActorSignEnhance_Any2Demon_S")]
	PropertiesId_ActorSignEnhance_Any2Demon_S = 454,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Demon_F")]
	PropertiesId_ActorSignEnhance_Fire2Demon_F = 455,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Demon_F")]
	PropertiesId_ActorSignEnhance_Ice2Demon_F = 456,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Demon_F")]
	PropertiesId_ActorSignEnhance_Electricity2Demon_F = 457,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2God_F")]
	PropertiesId_ActorSignEnhance_Light2God_F = 458,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2God_F")]
	PropertiesId_ActorSignEnhance_Shadow2God_F = 459,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2God_F")]
	PropertiesId_ActorSignEnhance_Dusk2God_F = 460,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Fire_F")]
	PropertiesId_ActorSignEnhance_God2Fire_F = 461,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Ice_F")]
	PropertiesId_ActorSignEnhance_God2Ice_F = 462,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Electricity_F")]
	PropertiesId_ActorSignEnhance_God2Electricity_F = 463,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Light_F")]
	PropertiesId_ActorSignEnhance_Demon2Light_F = 464,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Shadow_F")]
	PropertiesId_ActorSignEnhance_Demon2Shadow_F = 465,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Dusk_F")]
	PropertiesId_ActorSignEnhance_Demon2Dusk_F = 466,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Fire_D")]
	PropertiesId_ActorSignEnhance_God2Fire_D = 467,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Ice_D")]
	PropertiesId_ActorSignEnhance_God2Ice_D = 468,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Electricity_D")]
	PropertiesId_ActorSignEnhance_God2Electricity_D = 469,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Light_D")]
	PropertiesId_ActorSignEnhance_Demon2Light_D = 470,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Shadow_D")]
	PropertiesId_ActorSignEnhance_Demon2Shadow_D = 471,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Dusk_D")]
	PropertiesId_ActorSignEnhance_Demon2Dusk_D = 472,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2God_D")]
	PropertiesId_ActorSignEnhance_Light2God_D = 473,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2God_D")]
	PropertiesId_ActorSignEnhance_Shadow2God_D = 474,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2God_D")]
	PropertiesId_ActorSignEnhance_Dusk2God_D = 475,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Demon_D")]
	PropertiesId_ActorSignEnhance_Fire2Demon_D = 476,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Demon_D")]
	PropertiesId_ActorSignEnhance_Ice2Demon_D = 477,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Demon_D")]
	PropertiesId_ActorSignEnhance_Electricity2Demon_D = 478,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Demon_S")]
	PropertiesId_ActorSignEnhance_Fire2Demon_S = 479,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Demon_S")]
	PropertiesId_ActorSignEnhance_Ice2Demon_S = 480,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Demon_S")]
	PropertiesId_ActorSignEnhance_Electricity2Demon_S = 481,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2God_S")]
	PropertiesId_ActorSignEnhance_Light2God_S = 482,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2God_S")]
	PropertiesId_ActorSignEnhance_Shadow2God_S = 483,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2God_S")]
	PropertiesId_ActorSignEnhance_Dusk2God_S = 484,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Fire_S")]
	PropertiesId_ActorSignEnhance_God2Fire_S = 485,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Ice_S")]
	PropertiesId_ActorSignEnhance_God2Ice_S = 486,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Electricity_S")]
	PropertiesId_ActorSignEnhance_God2Electricity_S = 487,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Light_S")]
	PropertiesId_ActorSignEnhance_Demon2Light_S = 488,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Shadow_S")]
	PropertiesId_ActorSignEnhance_Demon2Shadow_S = 489,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Dusk_S")]
	PropertiesId_ActorSignEnhance_Demon2Dusk_S = 490,
	[OriginalName("PropertiesId_ActorSignEnhance_Fire2Demon_NC")]
	PropertiesId_ActorSignEnhance_Fire2Demon_NC = 491,
	[OriginalName("PropertiesId_ActorSignEnhance_Ice2Demon_NC")]
	PropertiesId_ActorSignEnhance_Ice2Demon_NC = 492,
	[OriginalName("PropertiesId_ActorSignEnhance_Electricity2Demon_NC")]
	PropertiesId_ActorSignEnhance_Electricity2Demon_NC = 493,
	[OriginalName("PropertiesId_ActorSignEnhance_Light2God_NC")]
	PropertiesId_ActorSignEnhance_Light2God_NC = 494,
	[OriginalName("PropertiesId_ActorSignEnhance_Shadow2God_NC")]
	PropertiesId_ActorSignEnhance_Shadow2God_NC = 495,
	[OriginalName("PropertiesId_ActorSignEnhance_Dusk2God_NC")]
	PropertiesId_ActorSignEnhance_Dusk2God_NC = 496,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Fire_NC")]
	PropertiesId_ActorSignEnhance_God2Fire_NC = 497,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Ice_NC")]
	PropertiesId_ActorSignEnhance_God2Ice_NC = 498,
	[OriginalName("PropertiesId_ActorSignEnhance_God2Electricity_NC")]
	PropertiesId_ActorSignEnhance_God2Electricity_NC = 499,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Light_NC")]
	PropertiesId_ActorSignEnhance_Demon2Light_NC = 500,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Shadow_NC")]
	PropertiesId_ActorSignEnhance_Demon2Shadow_NC = 501,
	[OriginalName("PropertiesId_ActorSignEnhance_Demon2Dusk_NC")]
	PropertiesId_ActorSignEnhance_Demon2Dusk_NC = 502,
	[OriginalName("PropertiesId_GodDamageAdditionalSub_S")]
	PropertiesId_GodDamageAdditionalSub_S = 503,
	[OriginalName("PropertiesId_GodDamageAdditionalSub_D")]
	PropertiesId_GodDamageAdditionalSub_D = 504,
	[OriginalName("PropertiesId_GodDamageAdditionalSub_NC")]
	PropertiesId_GodDamageAdditionalSub_NC = 505,
	[OriginalName("PropertiesId_GodDamageAdditionalSub_F")]
	PropertiesId_GodDamageAdditionalSub_F = 506,
	[OriginalName("PropertiesId_DemonDamageAdditionalSub_S")]
	PropertiesId_DemonDamageAdditionalSub_S = 507,
	[OriginalName("PropertiesId_DemonDamageAdditionalSub_D")]
	PropertiesId_DemonDamageAdditionalSub_D = 508,
	[OriginalName("PropertiesId_DemonDamageAdditionalSub_NC")]
	PropertiesId_DemonDamageAdditionalSub_NC = 509,
	[OriginalName("PropertiesId_DemonDamageAdditionalSub_F")]
	PropertiesId_DemonDamageAdditionalSub_F = 510,
	[OriginalName("PropertiesId_ActorFogVisualFieldAdd")]
	PropertiesId_ActorFogVisualFieldAdd = 511,
	[OriginalName("PropertiesId_SkillDamagePropAddParam8")]
	PropertiesId_SkillDamagePropAddParam8 = 512,
	[OriginalName("PropertiesId_BeShieldHealSub_NC")]
	PropertiesId_BeShieldHealSub_NC = 513,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Ice2Fire_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Ice2Fire_D = 514,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Electricity2Ice_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Electricity2Ice_D = 515,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Fire2Electricity_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Fire2Electricity_D = 516,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Light2Shadow_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Light2Shadow_D = 517,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Dusk2Light_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Dusk2Light_D = 518,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Shadow2Dusk_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Shadow2Dusk_D = 519,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_God2Fire_D")]
	PropertiesId_ActorSignEnhanceAsTarget_God2Fire_D = 520,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_God2Ice_D")]
	PropertiesId_ActorSignEnhanceAsTarget_God2Ice_D = 521,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_God2Electricity_D")]
	PropertiesId_ActorSignEnhanceAsTarget_God2Electricity_D = 522,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Demon2Light_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Demon2Light_D = 523,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Demon2Shadow_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Demon2Shadow_D = 524,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Demon2Dusk_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Demon2Dusk_D = 525,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Light2God_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Light2God_D = 526,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Shadow2God_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Shadow2God_D = 527,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Dusk2God_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Dusk2God_D = 528,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Fire2Demon_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Fire2Demon_D = 529,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Ice2Demon_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Ice2Demon_D = 530,
	[OriginalName("PropertiesId_ActorSignEnhanceAsTarget_Electricity2Demon_D")]
	PropertiesId_ActorSignEnhanceAsTarget_Electricity2Demon_D = 531
}
