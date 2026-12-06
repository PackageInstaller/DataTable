using System.ComponentModel;

public enum MEMLGCCABGF
{
	[Description("主要的技能列表")]
	Main,
	[Description("装备技能")]
	Equip,
	[Description("天赋技能")]
	Talent,
	[Description("武器天赋技能")]
	WeaponFeature,
	[Description("配件技能")]
	Accessories,
	[Description("大招")]
	Super,
	[Description("额外主动技能")]
	ExtraActive,
	[Description("额外被动技能")]
	ExtraPassive,
	[Description("阵营技能")]
	Faction,
	[Description("芯片技能")]
	ChipAbilities,
	[Description("Buff技能")]
	BuffCarryAbility,
	[Description("延迟技能")]
	DelayAbilities,
	[Description("支援技能")]
	SupportSkill,
	[Description("特殊技能")]
	SpecialSkill,
	Length
}
