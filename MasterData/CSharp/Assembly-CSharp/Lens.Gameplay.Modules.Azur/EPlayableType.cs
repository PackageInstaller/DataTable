using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public enum EPlayableType
{
	[InspectorName("未定义")]
	Undefined = 0,
	[InspectorName("隐藏宝箱")]
	HiddenChest = 1,
	[InspectorName("坐骑挑战")]
	RiderChallenge = 2,
	[InspectorName("苏亚化挑战")]
	Suyahua = 3,
	[InspectorName("引导水息灵")]
	WaterDewdrop = 4,
	[InspectorName("菜鸡变身")]
	KiboAvatarChange = 5,
	[InspectorName("风铃草顺序")]
	BellFlower = 6,
	[InspectorName("任务玩法")]
	TaskPlay = 7,
	[InspectorName("一笔画玩法")]
	OneStrokePlay = 8,
	[InspectorName("火盆开关玩法")]
	SwitchPlay = 9,
	[InspectorName("旋转石柱玩法")]
	RotateStonePlay = 10,
	[InspectorName("指路草玩法")]
	ShowWayGrass = 11,
	[InspectorName("怪物宝箱")]
	MonsterChest = 12,
	[InspectorName("推箱子玩法")]
	SokobanPlay = 13,
	[InspectorName("龙人祭坛")]
	DragonRemainsPlay = 14,
	[InspectorName("星沙刻痕")]
	RotatePlate = 15,
	[InspectorName("图腾叠叠乐")]
	Jenga = 16,
	[InspectorName("UI解谜开锁")]
	UIPuzzle = 17,
	[InspectorName("花灵变身")]
	Taiko = 18,
	[InspectorName("滚地犰变身")]
	Bowling = 19,
	[InspectorName("大风车POI")]
	WindwillPoi = 20,
	[InspectorName("乌咪拍照")]
	PhotographWumi = 21,
	[InspectorName("风景拍照点")]
	PhotographSights = 22,
	[InspectorName("守护稻草人")]
	GuardScarecrow = 23,
	[InspectorName("打地鼠玩法")]
	WhackMoles = 24,
	[InspectorName("麦田怪圈玩法")]
	CropCircle = 25,
	[InspectorName("赶嘟噜回家")]
	DuluBackHome = 26,
	[InspectorName("任务跟踪玩法")]
	TaskTrace = 27,
	[InspectorName("解救奇波")]
	SaveKibo = 28,
	[InspectorName("奇波群落据点")]
	KiboStronghold = 29,
	[InspectorName("闪避冰刺玩法")]
	RunAwayLittleGal = 30,
	[InspectorName("深藏器中·乌咪")]
	WumiHideInVessel = 31,
	[InspectorName("奇波翻牌")]
	KiboSwap = 32,
	[InspectorName("奇波拼图")]
	KiboJigsawPuzzle = 33,
	[InspectorName("乌咪一笔画")]
	WumiOneTouchDraw = 34,
	[InspectorName("像素连连看")]
	KiboLink = 35,
	[InspectorName("接水管")]
	PlayablePipePuzzle = 36,
	[InspectorName("空战追逐")]
	FlightChase = 37,
	[InspectorName("元素小鸟")]
	GuidePuzzle = 38,
	[InspectorName("旋转光线机关")]
	RotateLightPuzzle = 41,
	[InspectorName("旋转石环机关")]
	RotateRingPuzzle = 42
}
