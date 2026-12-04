using UnityEngine;

namespace CustomGamePlay;

public enum EModuleCfgType
{
	[InspectorName("无类型")]
	None,
	[InspectorName("AI")]
	AI,
	[InspectorName("交互物")]
	Interact,
	[InspectorName("角色")]
	Pawn,
	[InspectorName("掉落物")]
	Drop,
	[InspectorName("废弃")]
	Trigger,
	[InspectorName("暂时无用")]
	ClearAllMons,
	[InspectorName("守卫目标")]
	Guard,
	[InspectorName("传送门")]
	Portal,
	[InspectorName("空气墙")]
	AirBox,
	[InspectorName("占领区域")]
	OccupationArea,
	[InspectorName("导航相关数据")]
	NavMeshData,
	[InspectorName("引导相关数据")]
	Guide,
	[InspectorName("移动平台")]
	DriftPlatform,
	[InspectorName("Turret")]
	Turret,
	[InspectorName("音效")]
	Sound,
	[InspectorName("复合机关")]
	CompositeOrgan,
	[InspectorName("载具")]
	Vehicle
}
