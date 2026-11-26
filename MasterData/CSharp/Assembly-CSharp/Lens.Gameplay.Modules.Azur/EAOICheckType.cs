using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public enum EAOICheckType
{
	None,
	[InspectorName("重要怪物")]
	[Description("重要怪物")]
	ImportantMonster,
	[InspectorName("随机事件怪物")]
	[Description("随机事件怪物")]
	RandomEvt,
	[InspectorName("空中飞行怪物")]
	[Description("空中飞行怪物")]
	FlyMonster,
	[InspectorName("玩法怪物")]
	[Description("玩法怪物")]
	PlayableMonster,
	[InspectorName("其他怪物")]
	[Description("其他怪物")]
	OtherMonster,
	[InspectorName("重要NPC")]
	[Description("重要NPC")]
	ImportantNpc,
	[InspectorName("可调节NPC")]
	[Description("可调节NPC")]
	OtherNpc,
	[InspectorName("重要物件")]
	[Description("重要物件")]
	ImportantItem,
	[InspectorName("主视觉物件")]
	[Description("主视觉物件")]
	MainVisualItem,
	[InspectorName("探索引导物件")]
	[Description("探索引导物件")]
	ExploreGuideItem,
	[InspectorName("探索")]
	[Description("探索")]
	ExploreItem,
	[InspectorName("LD采集物")]
	[Description("LD采集物")]
	LDCollectItem,
	[InspectorName("LA采集物")]
	[Description("LA采集物")]
	LACollectItem,
	[InspectorName("玩法物件")]
	[Description("玩法物件")]
	PlayableItem,
	[InspectorName("其他物件")]
	[Description("其他物件")]
	OtherItem,
	[InspectorName("其他玩家")]
	[Description("其他玩家")]
	OtherPlayer,
	Max
}
