using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementTriggerTargetType
{
	[Description("自身")]
	Self = 0,
	[Description("事件对应目标")]
	Target = 1,
	[Description("元素来源")]
	Source = 2,
	[Description("当前英雄")]
	ControllingHero = 3,
	[Description("当前HP绝对值最大者")]
	CurrentMaxHp = 4,
	[Description("当前HP绝对值最小者")]
	CurrentMinHp = 5,
	[Description("当前HP百分比最大者")]
	CurrentMaxHpPercent = 6,
	[Description("当前HP百分比最小者")]
	CurrentMinHpPercent = 7,
	[Description("宠物主人")]
	PetOwner = 8,
	[Description("自带宠物")]
	SelfPet = 9,
	[Description("最近目标")]
	ClosetEntity = 10,
	[Description("玩家所有角色（不包括联机玩家）")]
	AllHero = 11,
	[Description("宠物")]
	Pet = 12,
	[Description("前台宠物")]
	ControllingPet = 13,
	[Description("所有宠物")]
	AllPet = 14,
	[Description("对战己方奇波")]
	AllyKiBo = 15,
	[Description("对战敌方奇波")]
	EnemyKiBo = 16,
	[Description("所有敌人")]
	AllEnemy = 17,
	[Description("后台英雄")]
	BackfieldHeroes = 18,
	[Description("后台宠物")]
	BackfieldPets = 19,
	[Description("玩家")]
	Player = 20,
	[Description("所有玩家的所有角色（包括联机玩家）")]
	AllyHero = 22,
	[Description("召唤物")]
	Summon = 21,
	[Description("友方的奇波卡牌")]
	AllyKiBoCard = 24,
	[Description("敌方的奇波卡牌")]
	EnemyKiBoCard = 25,
	[Description("友方的场上奇波")]
	AllyKiBoBattle = 26,
	[Description("敌方的场上奇波")]
	EnemyKiBoBattle = 27,
	[Description("距离内的所有目标")]
	EntitiesInRange = 100
}
