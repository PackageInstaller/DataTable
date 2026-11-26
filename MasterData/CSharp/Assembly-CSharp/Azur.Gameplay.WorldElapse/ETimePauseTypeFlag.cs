using UnityEngine;

namespace Azur.Gameplay.WorldElapse;

public enum ETimePauseTypeFlag : long
{
	[InspectorName("无效指令(None)")]
	None = 0L,
	[InspectorName("3C底层模块设置(EE3CMode)")]
	EE3CMode = 10L,
	[InspectorName("全量设置(All)")]
	All = 100L,
	[InspectorName("除了TimeChange之外全量设置")]
	AllWithoutTimeChange = 101L,
	[InspectorName("仅时钟控制(OnlyTick)")]
	OnlyTick = 200L,
	[InspectorName("全屏UI(全屏幕UI控制)(UI)")]
	UI = 300L,
	[InspectorName("UI部分组件控制(UIComp)")]
	UIComp = 301L,
	[InspectorName("半屏UI(HalfUI)")]
	HalfUI = 400L,
	[InspectorName("特殊UI(SpecialUI)")]
	SpecialUI = 500L,
	[InspectorName("引导(Guild)")]
	Guild = 600L,
	[InspectorName("任务强制暂停(Task)")]
	Task = 700L,
	[InspectorName("奇波捕获(CatchPet)")]
	CatchPet = 800L,
	[InspectorName("剧情(Story)")]
	Story = 900L,
	[InspectorName("剧情TimeLine(StroyTimeLine)")]
	StroyTimeLine = 1000L,
	[InspectorName("抱蛋(抱蛋表现流程)(GetEgg)")]
	GetEgg = 1100L,
	[InspectorName("抱蛋(抱蛋表现流程)(PlayableCamera)")]
	PlayableCamera = 1200L,
	[InspectorName("大世界镜头动画(WorldCamera)")]
	WorldCamera = 1300L,
	[InspectorName("大招cutin(UltimateCutin)")]
	UltimateCutin = 1400L,
	[InspectorName("连携技(JointStrike)")]
	JointStrike = 1500L
}
