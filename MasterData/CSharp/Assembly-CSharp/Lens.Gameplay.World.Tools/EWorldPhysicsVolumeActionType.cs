namespace Lens.Gameplay.World.Tools;

public enum EWorldPhysicsVolumeActionType
{
	[WorldTag("水区域")]
	Water = 1,
	[WorldTag("飞行坐骑-召唤区域")]
	FlyCall = 1000,
	[WorldTag("飞行坐骑-行动区域")]
	FlyAction = 1001,
	[WorldTag("飞行坐骑-召唤区域")]
	FloorCall = 1002,
	[WorldTag("地面坐骑-行动区域")]
	FloorAction = 1003,
	[WorldTag("水下坐骑-召唤区域")]
	WaterCall = 1004,
	[WorldTag("水下坐骑-行动区域")]
	WaterAction = 1005
}
