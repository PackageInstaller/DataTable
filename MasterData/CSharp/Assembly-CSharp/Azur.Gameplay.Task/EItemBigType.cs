using UnityEngine;

namespace Azur.Gameplay.Task;

public enum EItemBigType
{
	[InspectorName("材料 or 料理")]
	CommonItem = 3,
	[InspectorName("奇波")]
	Pet = 5,
	[InspectorName("货币")]
	Currency = 10,
	[InspectorName("家园建筑")]
	HomeBuilding = 13,
	[InspectorName("奇波蛋")]
	PetEgg = 14,
	[InspectorName("装备")]
	Accessory = 15,
	[InspectorName("任务道具")]
	TaskItem = 20,
	[InspectorName("采集道具")]
	CollectionTool = 24
}
