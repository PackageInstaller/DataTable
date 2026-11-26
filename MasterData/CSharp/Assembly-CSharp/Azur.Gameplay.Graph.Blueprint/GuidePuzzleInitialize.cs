using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("领路玩法 初始化", 0)]
[Category("世界/玩法")]
[Description("领路玩法（元素小鸟） 初始化")]
public class GuidePuzzleInitialize : WorldFlowNode
{
	[Name("到达半径", 0)]
	[Tooltip("玩家或小鸟距目标点多远算到达")]
	public BBParameter<float> arrivalRadius = 10f;

	[Name("小鸟活动半径", 0)]
	[Tooltip("小鸟正常活动区域离目标点最多多远")]
	public BBParameter<float> movableRadius = 60f;

	[Name("玩家激活半径", 0)]
	[Tooltip("玩家进入距目标点多远才考虑激活小鸟")]
	public BBParameter<float> activeRadius = 120f;

	[Name("显示终点半径", 0)]
	[Tooltip("玩家进入距目标点多远开始显示终点")]
	public BBParameter<float> showGoalRadius = 80f;

	[Name("玩家激活小鸟最大距离", 0)]
	[Tooltip("如激活小鸟的候选点离玩家超过此距离则不激活")]
	public BBParameter<float> spawnPlayerDist = 100f;

	[Name("玩家驱动距离", 0)]
	[Tooltip("玩家进入距小鸟此范围小鸟开始向前引路")]
	public BBParameter<float> playerActivateDist = 10f;

	[Name("玩家跟随距离", 0)]
	[Tooltip("玩家脱离距小鸟此范围小鸟开始原地盘旋")]
	public BBParameter<float> playerFollowDist = 15f;

	[Name("小鸟最小引路移动速度", 0)]
	[Tooltip("引路动态速度最小多少")]
	public BBParameter<float> navigatorMinWorldMoveSpeed = 4f;

	[Name("小鸟最大超速", 0)]
	[Tooltip("引路动态速度最多超过玩家当前速度多少")]
	public BBParameter<float> navigatorMaxExtraSpeed = 6f;

	[Name("小鸟加速度(0表示默认)", 0)]
	[Tooltip("引路时最大加减速，0表示使用unit表中的配置")]
	public BBParameter<float> navigatorAcceleration = 0f;

	[Name("小鸟盘旋半径", 0)]
	[Tooltip("不适用于终点处盘旋")]
	public BBParameter<float> circlingRadius = 1f;

	[Name("小鸟盘旋速度", 0)]
	[Tooltip("与终点处盘旋共用")]
	public BBParameter<float> circlingSpeed = 4f;

	[Name("小鸟终点处盘旋半径", 0)]
	public BBParameter<float> goalCirclingRadius = 3f;

	[Name("小鸟终点处盘旋高度", 0)]
	[Tooltip("如终点处移动方式为地面则建议设0；如终点处移动方式为空中则建议设正数。（除非有特定地形适配）")]
	public BBParameter<float> goalCirclingHeight = 3f;

	[Name("小鸟盘旋点音效事件", 0)]
	[Tooltip("包括终点处盘旋状态")]
	public BBParameter<string> circlingSound = "";

	[Name("小鸟移动音效事件", 0)]
	[Tooltip("包括向终点起飞路径状态，但不包括各种盘旋状态")]
	public BBParameter<string> moveSound = "";

	[Name("小鸟到达终点音效事件", 0)]
	public BBParameter<string> goalReachSound = "";

	[Name("小鸟音效停止事件", 0)]
	public BBParameter<string> stopSound = "";

	[Name("显示目标内部事件ID", 0)]
	public BBParameter<int> showGoalEventId = 617;

	[Name("到达目标内部事件ID", 0)]
	public BBParameter<int> arrivalEventId = 618;

	[Name("目标点对象Tag", 0)]
	public BBParameter<string> targetTag = "target";

	[Name("引路者对象Tag", 0)]
	public BBParameter<string> navigatorTag = "navigator";

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		DoWork();
		m_FlowOutput.Call(flow);
	}

	private void DoWork()
	{
		if (targetTag != null && navigatorTag != null)
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (playableUnit != null && playableUnit.TryGetFirstPlayableObject(targetTag.value, out var target) && playableUnit.TryGetFirstPlayableObject(navigatorTag.value, out var target2) && target2 is PlayableObjectSpawner { sealedUnit: GuideNavigatorUnit sealedUnit })
			{
				sealedUnit.Initialize(target.Pos, arrivalRadius.value, movableRadius.value, activeRadius.value, showGoalRadius.value, spawnPlayerDist.value, playerActivateDist.value, playerFollowDist.value, navigatorMinWorldMoveSpeed.value, navigatorMaxExtraSpeed.value, navigatorAcceleration.value, circlingRadius.value, circlingSpeed.value, goalCirclingRadius.value, goalCirclingHeight.value, circlingSound.value, moveSound.value, goalReachSound.value, stopSound.value, showGoalEventId.value, arrivalEventId.value);
			}
		}
	}
}
