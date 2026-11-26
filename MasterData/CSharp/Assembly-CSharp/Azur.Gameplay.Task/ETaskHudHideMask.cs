using System;
using UnityEngine;

namespace Azur.Gameplay.Task;

[Flags]
public enum ETaskHudHideMask
{
	[InspectorName("无")]
	None = 0,
	[InspectorName("怪物、NPC实体3D HUD")]
	EntityHud = 2,
	[InspectorName("屏幕边缘警戒、ScreenHud提示")]
	ScreenHud = 4,
	[InspectorName("世界交互按钮和提示")]
	WorldInteract = 8,
	[InspectorName("小地图")]
	MiniMap = 0x10,
	[InspectorName("技能及操作界面")]
	SkillAndOperation = 0x20,
	[InspectorName("任务追踪")]
	TaskTracking = 0x40,
	[InspectorName("其他主界面UI")]
	OtherMainUI = 0x80,
	[InspectorName("全部")]
	All = EntityHud | ScreenHud | WorldInteract | MiniMap | SkillAndOperation | TaskTracking | OtherMainUI
}
