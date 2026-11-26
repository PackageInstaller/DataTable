using System.ComponentModel;

namespace Gameplay.Modules.BigWorld.Core.Enum;

public enum EDirectInjectTargetType
{
	[Description("自身")]
	Self,
	[Description("当前英雄")]
	ControllingHero,
	[Description("前台宠物")]
	ControllingPet,
	[Description("玩家所有角色（不包括联机玩家）")]
	AllHero,
	[Description("玩家所有宠物和友方奇波（不包括联机玩家和巢穴NPC）")]
	AllPet,
	[Description("所有玩家所有宠物和友方奇波（包括联机玩家和巢穴NPC）")]
	AllyKiBo,
	[Description("对战敌方奇波")]
	EnemyKiBo,
	[Description("宠物主人")]
	PetOwner,
	[Description("自带宠物")]
	SelfPet,
	[Description("宠物")]
	Pet,
	[Description("当前生命绝对值最大者")]
	CurrentMaxHp,
	[Description("当前生命绝对值最大者")]
	CurrentMinHp,
	[Description("当前生命百分比最大者")]
	CurrentMaxHpPercent,
	[Description("当前生命百分比最小者")]
	CurrentMinHpPercent,
	[Description("当前距离最近者")]
	ClosetEntity,
	[Description("玩家")]
	Player,
	[Description("所有玩家的所有角色（包括联机玩家）")]
	AllyHero,
	[Description("除自身以外的所有单位")]
	AllEntitiesWithoutSelf,
	[Description("奇波手牌")]
	KiBoCard,
	[Description("所有敌方单位")]
	AllEnemies,
	[Description("天气单位")]
	WeatherEntity,
	[Description("所有友方单位")]
	AllAlly
}
