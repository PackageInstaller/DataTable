using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ETriggerEffectTargetType
{
	[Description("自身")]
	Self = 0,
	[Description("目标")]
	Target = 1,
	[Description("元素来源")]
	Source = 2,
	[Description("当前英雄")]
	ControllingHero = 3,
	[Description("当前生命绝对值最大者")]
	CurrentMaxHp = 4,
	[Description("当前生命绝对值最大者")]
	CurrentMinHp = 5,
	[Description("当前生命百分比最大者")]
	CurrentMaxHpPercent = 6,
	[Description("当前生命百分比最小者")]
	CurrentMinHpPercent = 7,
	[Description("宠物主人")]
	PetOwner = 8,
	[Description("宠物")]
	Pet = 9,
	[Description("最近的目标")]
	ClosetEntity = 10,
	[Description("元素拥有者")]
	ElementOwner = 11,
	[Description("元素发起者")]
	ElementSource = 12,
	[Description("自带宠物")]
	SelfPet = 13,
	[Description("前台宠物")]
	ControllingPet = 14,
	[Description("玩家所有角色（不包括联机玩家）")]
	AllHero = 15,
	[Description("玩家所有宠物和友方奇波（不包括联机玩家和巢穴NPC）")]
	AllPet = 16,
	[Description("所有玩家所有宠物和友方奇波（包括联机玩家和巢穴NPC）")]
	AllyKiBo = 17,
	[Description("对战敌方奇波")]
	EnemyKiBo = 18,
	[Description("当前对敌目标{锁定目标}")]
	CurEnemyTarget = 19,
	[Description("所有敌人")]
	AllEnemy = 20,
	[Description("后台英雄")]
	BackfieldHeroes = 21,
	[Description("后台宠物")]
	BackfieldPets = 22,
	[Description("所有玩家的所有角色（包括联机玩家）")]
	AllyHero = 23,
	[Description("友方的奇波卡牌")]
	AllyKiBoCard = 24,
	[Description("敌方的奇波卡牌")]
	EnemyKiBoCard = 25,
	[Description("友方的场上奇波")]
	AllyKiBoBattle = 26,
	[Description("敌方的场上奇波")]
	EnemyKiBoBattle = 27,
	[Description("玩家")]
	Player = 100
}
