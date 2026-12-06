using Google.Protobuf.Reflection;

namespace GF2.Data;

public enum DevelopProperty
{
	[OriginalName("DevelopProperty_none")]
	None = 0,
	[OriginalName("develop_property_pow")]
	Pow = 1,
	[OriginalName("develop_property_max_hp")]
	MaxHp = 2,
	[OriginalName("develop_property_max_shield_hp")]
	MaxShieldHp = 3,
	[OriginalName("develop_property_shield_armor")]
	ShieldArmor = 4,
	[OriginalName("develop_property_shield_damage")]
	ShieldDamage = 5,
	[OriginalName("develop_property_max_ap")]
	MaxAp = 6,
	[OriginalName("develop_property_suppress_value")]
	SuppressValue = 7,
	[OriginalName("develop_property_max_will_value")]
	MaxWillValue = 8,
	[OriginalName("develop_property_crit")]
	Crit = 9,
	[OriginalName("develop_property_crit_mult")]
	CritMult = 10,
	[OriginalName("develop_property_hit")]
	Hit = 11,
	[OriginalName("develop_property_dodge")]
	Dodge = 12,
	[OriginalName("develop_property_hit_percentage")]
	HitPercentage = 13,
	[OriginalName("develop_property_dodge_percentage")]
	DodgePercentage = 14,
	[OriginalName("develop_property_scratch")]
	Scratch = 15,
	[OriginalName("develop_property_scratch_reduction")]
	ScratchReduction = 16,
	[OriginalName("develop_property_hit_damage")]
	HitDamage = 17,
	[OriginalName("develop_property_behit_damage")]
	BehitDamage = 18,
	[OriginalName("develop_property_release_heal")]
	ReleaseHeal = 19,
	[OriginalName("develop_property_accept_heal")]
	AcceptHeal = 20,
	[OriginalName("develop_property_life_steal")]
	LifeSteal = 21,
	[OriginalName("develop_property_potential_gain")]
	PotentialGain = 22,
	[OriginalName("develop_property_potential_cost")]
	PotentialCost = 23,
	[OriginalName("develop_property_weight")]
	Weight = 24,
	[OriginalName("develop_property_suppress_damage")]
	SuppressDamage = 25,
	[OriginalName("develop_property_be_suppressed_damage")]
	BeSuppressedDamage = 26,
	[OriginalName("develop_property_release_will_heal")]
	ReleaseWillHeal = 27,
	[OriginalName("develop_property_accept_will_heal")]
	AcceptWillHeal = 28,
	[OriginalName("develop_property_pow_percent")]
	PowPercent = 29,
	[OriginalName("develop_property_max_hp_percent")]
	MaxHpPercent = 30,
	[OriginalName("develop_property_max_will_value_percent")]
	MaxWillValuePercent = 31,
	[OriginalName("develop_property_suppress_value_percent")]
	SuppressValuePercent = 32,
	[OriginalName("develop_property_shield_armor_percent")]
	ShieldArmorPercent = 33,
	[OriginalName("develop_property_max_shield_hp_percent")]
	MaxShieldHpPercent = 34,
	[OriginalName("develop_property_suppress_defend")]
	SuppressDefend = 35,
	[OriginalName("develop_property_element_add_fire")]
	ElementAddFire = 36,
	[OriginalName("develop_property_element_add_electric")]
	ElementAddElectric = 37,
	[OriginalName("develop_property_element_add_ice")]
	ElementAddIce = 38,
	[OriginalName("develop_property_element_add_poison")]
	ElementAddPoison = 39,
	[OriginalName("develop_property_element_add_physics")]
	ElementAddPhysics = 40,
	[OriginalName("develop_property_element_add_soil")]
	ElementAddSoil = 41,
	[OriginalName("develop_property_element_add_grass")]
	ElementAddGrass = 42,
	[OriginalName("develop_property_element_add_water")]
	ElementAddWater = 43,
	[OriginalName("develop_property_element_against_fire")]
	ElementAgainstFire = 44,
	[OriginalName("develop_property_element_against_electric")]
	ElementAgainstElectric = 45,
	[OriginalName("develop_property_element_against_ice")]
	ElementAgainstIce = 46,
	[OriginalName("develop_property_element_against_poison")]
	ElementAgainstPoison = 47,
	[OriginalName("develop_property_element_against_physics")]
	ElementAgainstPhysics = 48,
	[OriginalName("develop_property_element_against_soil")]
	ElementAgainstSoil = 49,
	[OriginalName("develop_property_element_against_grass")]
	ElementAgainstGrass = 50,
	[OriginalName("develop_property_element_against_water")]
	ElementAgainstWater = 51,
	[OriginalName("develop_property_round_potential")]
	RoundPotential = 53,
	[OriginalName("develop_property_darkzone_level")]
	DarkzoneLevel = 54,
	[OriginalName("develop_property_start_potential")]
	StartPotential = 55,
	[OriginalName("develop_property_max_potential")]
	MaxPotential = 56,
	[OriginalName("develop_property_begin_damagepercent")]
	BeginDamagepercent = 57,
	[OriginalName("develop_property_outround_dam")]
	OutroundDam = 58,
	[OriginalName("develop_property_potential_dam")]
	PotentialDam = 59,
	[OriginalName("develop_property_aoe_dam")]
	AoeDam = 60,
	[OriginalName("develop_property_single_dam")]
	SingleDam = 61,
	[OriginalName("develop_property_cd_dam")]
	CdDam = 62,
	[OriginalName("develop_property_potential_behit_dam")]
	PotentialBehitDam = 63,
	[OriginalName("develop_property_aoe_behit_dam")]
	AoeBehitDam = 64,
	[OriginalName("develop_property_single_behit_dam")]
	SingleBehitDam = 65,
	[OriginalName("develop_property_cd_behit_dam")]
	CdBehitDam = 66,
	[OriginalName("develop_property_heal_reverse")]
	HealReverse = 67,
	[OriginalName("develop_property_outround_behit_dam")]
	OutroundBehitDam = 68,
	[OriginalName("develop_property_suppress_dam_addrate")]
	SuppressDamAddrate = 69,
	[OriginalName("develop_property_suppress_dam_times")]
	SuppressDamTimes = 70,
	[OriginalName("develop_property_suppress_resist")]
	SuppressResist = 71,
	[OriginalName("develop_property_suppress_resist_rate")]
	SuppressResistRate = 72,
	[OriginalName("develop_property_suppress_resist_ignore")]
	SuppressResistIgnore = 73,
	[OriginalName("develop_property_cover_resist_rate")]
	CoverResistRate = 74,
	[OriginalName("develop_property_cover_resist_ignore")]
	CoverResistIgnore = 75,
	[OriginalName("develop_property_crit_resist")]
	CritResist = 76,
	[OriginalName("develop_property_fixed_effect_base")]
	FixedEffectBase = 77,
	[OriginalName("develop_property_fixed_dam_add")]
	FixedDamAdd = 78,
	[OriginalName("develop_property_fixed_dam_resist")]
	FixedDamResist = 79,
	[OriginalName("develop_property_assist_atknum")]
	AssistAtknum = 80,
	[OriginalName("develop_property_counter_atknum")]
	CounterAtknum = 81,
	[OriginalName("develop_property_shield_effect_rate")]
	ShieldEffectRate = 82,
	[OriginalName("develop_property_min_hp")]
	MinHp = 83,
	[OriginalName("develop_property_min_will_value")]
	MinWillValue = 84,
	[OriginalName("develop_property_final_behit_damage")]
	FinalBehitDamage = 85,
	[OriginalName("shield_penetration_rate")]
	ShieldPenetrationRate = 86,
	[OriginalName("develop_property_mastery_fire")]
	MasteryFire = 87,
	[OriginalName("develop_property_mastery_electric")]
	MasteryElectric = 88,
	[OriginalName("develop_property_mastery_ice")]
	MasteryIce = 89,
	[OriginalName("develop_property_mastery_poison")]
	MasteryPoison = 90,
	[OriginalName("develop_property_mastery_water")]
	MasteryWater = 91,
	[OriginalName("develop_property_suppression_fire")]
	SuppressionFire = 92,
	[OriginalName("develop_property_suppression_electric")]
	SuppressionElectric = 93,
	[OriginalName("develop_property_suppression_ice")]
	SuppressionIce = 94,
	[OriginalName("develop_property_suppression_poison")]
	SuppressionPoison = 95,
	[OriginalName("develop_property_suppression_water")]
	SuppressionWater = 96,
	[OriginalName("develop_property_release_will_heal_percent")]
	ReleaseWillHealPercent = 97,
	[OriginalName("develop_property_accept_will_heal_percent")]
	AcceptWillHealPercent = 98,
	[OriginalName("develop_property_guard_pow")]
	GuardPow = 201,
	[OriginalName("develop_property_guard_pow1")]
	GuardPow1 = 202,
	[OriginalName("develop_property_scout_pow")]
	ScoutPow = 203,
	[OriginalName("develop_property_scout_pow1")]
	ScoutPow1 = 204,
	[OriginalName("develop_property_assist_pow")]
	AssistPow = 205,
	[OriginalName("develop_property_assist_pow1")]
	AssistPow1 = 206,
	[OriginalName("develop_property_suppress_pow")]
	SuppressPow = 207,
	[OriginalName("develop_property_suppress_pow1")]
	SuppressPow1 = 208,
	[OriginalName("develop_property_guard_max_hp")]
	GuardMaxHp = 209,
	[OriginalName("develop_property_guard_max_hp1")]
	GuardMaxHp1 = 210,
	[OriginalName("develop_property_scout_max_hp")]
	ScoutMaxHp = 211,
	[OriginalName("develop_property_scout_max_hp1")]
	ScoutMaxHp1 = 212,
	[OriginalName("develop_property_assist_max_hp")]
	AssistMaxHp = 213,
	[OriginalName("develop_property_assist_max_hp1")]
	AssistMaxHp1 = 214,
	[OriginalName("develop_property_suppress_max_hp")]
	SuppressMaxHp = 215,
	[OriginalName("develop_property_suppress_max_hp1")]
	SuppressMaxHp1 = 216,
	[OriginalName("develop_property_guard_shield_armor")]
	GuardShieldArmor = 217,
	[OriginalName("develop_property_guard_shield_armor1")]
	GuardShieldArmor1 = 218,
	[OriginalName("develop_property_scout_shield_armor")]
	ScoutShieldArmor = 219,
	[OriginalName("develop_property_scout_shield_armor1")]
	ScoutShieldArmor1 = 220,
	[OriginalName("develop_property_assist_shield_armor")]
	AssistShieldArmor = 221,
	[OriginalName("develop_property_assist_shield_armor1")]
	AssistShieldArmor1 = 222,
	[OriginalName("develop_property_suppress_shield_armor")]
	SuppressShieldArmor = 223,
	[OriginalName("develop_property_suppress_shield_armor1")]
	SuppressShieldArmor1 = 224,
	[OriginalName("develop_property_all_add_pow")]
	AllAddPow = 225,
	[OriginalName("develop_property_all_add_max_hp")]
	AllAddMaxHp = 226,
	[OriginalName("develop_property_all_add_shield_armor")]
	AllAddShieldArmor = 227,
	[OriginalName("develop_property_end")]
	End = 100,
	[OriginalName("develop_property_hp")]
	Hp = 101,
	[OriginalName("develop_property_ap")]
	Ap = 102,
	[OriginalName("develop_property_will_value")]
	WillValue = 103,
	[OriginalName("develop_property_shield_hp")]
	ShieldHp = 104,
	[OriginalName("develop_property_potential")]
	Potential = 105,
	[OriginalName("develop_property_mastery_all_element")]
	MasteryAllElement = 301,
	[OriginalName("develop_property_suppression_all_element")]
	SuppressionAllElement = 302,
	[OriginalName("develop_property_element_add_all")]
	ElementAddAll = 313,
	[OriginalName("develop_property_max_special_energy")]
	MaxSpecialEnergy = 314,
	[OriginalName("develop_property_special_energy")]
	SpecialEnergy = 315,
	[OriginalName("develop_property_all_end")]
	AllEnd = 1000
}
