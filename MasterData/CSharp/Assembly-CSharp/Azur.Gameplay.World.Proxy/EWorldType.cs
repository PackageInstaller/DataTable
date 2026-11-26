using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public enum EWorldType
{
	Invalid = 0,
	[InspectorName("大世界")]
	World = 1,
	[InspectorName("副本")]
	Dungeon = 2,
	[InspectorName("家园")]
	Home = 3,
	[InspectorName("多人场景")]
	MultipleWorld = 4,
	[InspectorName("肉鸽")]
	Rogue = 5,
	[InspectorName("家园基础场景")]
	HomeBase = 7,
	[InspectorName("任务副本（预留未启用）")]
	TaskDungeon = 8,
	[InspectorName("序章场景")]
	Interim = 11,
	[InspectorName("多人副本")]
	MultiDungeon = 12,
	[InspectorName("奇波对战")]
	KiboDuel = 13,
	[InspectorName("拍照场景")]
	Photo = 20,
	[InspectorName("家园宿舍场景")]
	HomeDorm = 21,
	[InspectorName("巢穴玩法场景")]
	NestCoop = 22,
	[InspectorName("炸弹水花玩法场景")]
	PopperParty = 24,
	KiboDuelArena = 25,
	[InspectorName("深渊场景")]
	Abyss = 26,
	[InspectorName("养成-试炼场景")]
	CulTrial = 27,
	[InspectorName("家园-宿舍演出场景")]
	HomeStory = 28,
	[InspectorName("养成-主场景")]
	CulMain = 29,
	WhiteBox = 100,
	Prologue = 101,
	BigBattleWorld = 14,
	LevelSimulator = 15,
	StorySimulator = 16,
	KiboDuelSimulator = 17,
	PurifySimulator = 18
}
