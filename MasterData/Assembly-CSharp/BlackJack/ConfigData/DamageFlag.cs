using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DamageFlag
{
	[OriginalName("DamageFlag_Unknow")]
	DamageFlag_Unknow = 0,
	[OriginalName("DamageFlag_Critical")]
	DamageFlag_Critical = 1,
	[OriginalName("DamageFlag_Dodge")]
	DamageFlag_Dodge = 2,
	[OriginalName("DamageFlag_Immune")]
	DamageFlag_Immune = 4,
	[OriginalName("DamageFlag_TriggerDeadProtect")]
	DamageFlag_TriggerDeadProtect = 8,
	[OriginalName("DamageFlag_Death")]
	DamageFlag_Death = 0x10,
	[OriginalName("DamageFlag_Damage")]
	DamageFlag_Damage = 0x20,
	[OriginalName("DamageFlag_FirstAttack")]
	DamageFlag_FirstAttack = 0x40,
	[OriginalName("DamageFlag_DoubleAttack")]
	DamageFlag_DoubleAttack = 0x80,
	[OriginalName("DamageFlag_ChaseAttack")]
	DamageFlag_ChaseAttack = 0x100,
	[OriginalName("DamageFlag_Fightback")]
	DamageFlag_Fightback = 0x200,
	[OriginalName("DamageFlag_CooperateAttack")]
	DamageFlag_CooperateAttack = 0x400
}
