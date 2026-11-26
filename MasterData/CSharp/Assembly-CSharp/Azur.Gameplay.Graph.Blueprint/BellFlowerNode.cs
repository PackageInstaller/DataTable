using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.BellFlower;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("风铃草玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("风铃草玩法 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class BellFlowerNode : BasePlayableFlowNode
{
	[Header("------ 奇波 -------")]
	[Name("奇波tag", 0)]
	public BBParameter<string> qiboTag;

	[Name("控制entity分帧更新距离", 0)]
	[Description("优化相关节点,控制entity不进行分帧更新时离主控的距离,在希望部分entity能够保持不分帧达到比较好的表现时使用")]
	public BBParameter<float> frameUpdatePriorityDistance;

	[Name("交互按钮id", 0)]
	public BBParameter<int> interactId;

	[Name("交互按钮text", 0)]
	public BBParameter<string> interactButtonText;

	[Name("是否播放交互动画", 0)]
	public BBParameter<bool> isInteractPlayAnim;

	[Name("奇波移动时间", 0)]
	public BBParameter<float> moveTime;

	[Name("完成时奇波目的地tag", 0)]
	public BBParameter<string> qiboDesTag;

	[Name("奇波销毁延迟时间", 0)]
	public BBParameter<float> qiboDestroyDelayTime;

	[Header("------ 花 -------")]
	[Name("花tag", 0)]
	public BBParameter<string> flowerTag;

	[Name("花触发器子节点名称", 0)]
	public BBParameter<string> flowerTriggerChildName;

	[Name("是否为触发器", 0)]
	public BBParameter<bool> flowerIsTrigger;

	[Header("------ 输出到黑板 -------")]
	[Name("停留风铃草index", 0)]
	public BBParameter<int> moveFlowerIndex;

	[Name("奇波进入风铃草Obj", 0)]
	public BBParameter<PlayableObjectBase> qiboEnterFlowerObj;

	[Name("奇波退出风铃草Obj", 0)]
	public BBParameter<PlayableObjectBase> qiboExitFlowerObj;

	[Name("玩家进入正确风铃草index", 0)]
	public BBParameter<int> heroEnterCorrectFlowerIndex;

	[Name("玩家进入正确风铃草Obj", 0)]
	public BBParameter<PlayableObjectBase> heroEnterCorrectFlowerObj;

	private FlowOutput m_OutFlowerCreatedComplete;

	private FlowOutput m_OutInteractStartTask;

	private FlowOutput m_OutStayFlowerBegin;

	private FlowOutput m_OutQiboEnterFlower;

	private FlowOutput m_OutQiboExitFlower;

	private FlowOutput m_OutHeroEnterCorrectFlower;

	private FlowOutput m_OutPerformanceBegin;

	private BellFlowerModule m_Module;

	private EntityHandle flowerCreatedEntityHandle;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", InInitialize);
		AddFlowInput("玩法开始失败", InPlayableStartFail);
		AddFlowInput("停留延迟完成", InStayDelayOver);
		m_OutFlowerCreatedComplete = AddFlowOutput("风铃草创建完成");
		m_OutInteractStartTask = AddFlowOutput("触发开始交互");
		m_OutStayFlowerBegin = AddFlowOutput("停留表现开始");
		m_OutQiboEnterFlower = AddFlowOutput("奇波进入风铃草");
		m_OutQiboExitFlower = AddFlowOutput("奇波退出风铃草");
		m_OutHeroEnterCorrectFlower = AddFlowOutput("玩家进入正确风铃草");
		m_OutPerformanceBegin = AddFlowOutput("玩法完成表演开始");
		AddValueOutput("创建风铃草entityHandle", () => flowerCreatedEntityHandle);
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("BellFlowerNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("BellFlowerNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_Module = component.AddPlayableModule<BellFlowerModule>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Module = null;
		qiboEnterFlowerObj.value = null;
		qiboExitFlowerObj.value = null;
		heroEnterCorrectFlowerObj.value = null;
	}

	private void InInitialize(Flow flow)
	{
		if (m_Module != null)
		{
			BellFlowerInitData initData = new BellFlowerInitData
			{
				qiboTag = qiboTag.value,
				frameUpdatePriorityDistance = frameUpdatePriorityDistance.value,
				interactId = interactId.value,
				interactButtonText = interactButtonText.value,
				isInteractPlayAnim = isInteractPlayAnim.value,
				moveTime = moveTime.value,
				qiboDesTag = qiboDesTag.value,
				qiboDestroyDelayTime = qiboDestroyDelayTime.value,
				flowerTag = flowerTag.value,
				flowerTriggerChildName = flowerTriggerChildName.value,
				flowerIsTrigger = flowerIsTrigger.value,
				onFlowerCreatedComplete = OutFlowerCreatedComplete,
				onInteractStartTask = OutInteractStartTask,
				onStayFlowerBegin = OutStayFlowerBegin,
				onQiboEnterFlower = OutQiboEnterFlower,
				onQiboExitFlower = OutQiboExitFlower,
				onHeroEnterCorrectFlower = OutHeroEnterCorrectFlower,
				onPerformanceBegin = OutPerformanceBegin
			};
			m_Module.Initialize(initData);
		}
	}

	private void InPlayableStartFail(Flow flow)
	{
		m_Module?.OnPlayableStartFail();
	}

	private void InStayDelayOver(Flow flow)
	{
		m_Module?.OnStayDelayOver();
	}

	private void OutFlowerCreatedComplete(EntityHandle entityHandle)
	{
		flowerCreatedEntityHandle = entityHandle;
		m_OutFlowerCreatedComplete.Call(default);
	}

	private void OutInteractStartTask()
	{
		m_OutInteractStartTask.Call(default);
	}

	private void OutStayFlowerBegin(int index, PlayableObjectBase playableObjectBase)
	{
		moveFlowerIndex.value = index;
		m_OutStayFlowerBegin.Call(default);
	}

	private void OutQiboEnterFlower(PlayableObjectBase playableObjectBase)
	{
		qiboEnterFlowerObj.value = playableObjectBase;
		m_OutQiboEnterFlower.Call(default);
	}

	private void OutQiboExitFlower(PlayableObjectBase playableObjectBase)
	{
		qiboExitFlowerObj.value = playableObjectBase;
		m_OutQiboExitFlower.Call(default);
	}

	private void OutHeroEnterCorrectFlower(int index, PlayableObjectBase playableObjectBase)
	{
		heroEnterCorrectFlowerIndex.value = index;
		heroEnterCorrectFlowerObj.value = playableObjectBase;
		m_OutHeroEnterCorrectFlower.Call(default);
	}

	private void OutPerformanceBegin()
	{
		m_OutPerformanceBegin.Call(default);
	}
}
