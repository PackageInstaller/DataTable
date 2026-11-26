namespace Lens.Gameplay.World.Tools;

public enum EWorldDataType
{
	[WorldDataType(EWorldNode.Tag, typeof(WorldDataTag))]
	Tag = 1000,
	[WorldDataType(EWorldNode.Item, typeof(WorldDataNpc))]
	Item = 2000,
	[WorldDataType(EWorldNode.Npc, typeof(WorldDataNpc))]
	Npc = 3000,
	[WorldDataType(EWorldNode.Area, typeof(WorldDataArea))]
	Area = 5000,
	[WorldDataType(EWorldNode.PosPath, typeof(WorldDataPosPath))]
	PosPath = 8000,
	[WorldDataType(EWorldNode.CommonPoint, typeof(WorldDataCommonPoint))]
	CommonPoint = 9000
}
