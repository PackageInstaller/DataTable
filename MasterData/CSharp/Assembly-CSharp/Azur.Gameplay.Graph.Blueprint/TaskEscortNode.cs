using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.TaskEscort;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("护送玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("护送玩法 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class TaskEscortNode : BasePlayableFlowNode
{
	[Name("玩法Update间隔", 0)]
	public BBParameter<float> playableUpdateInterval;

	[Header("------ 护送目标 -------")]
	[Name("护送目标Tag", 0)]
	public BBParameter<string> targetTag;

	[Name("追踪icon Id", 0)]
	public BBParameter<int> trackIconId;

	[Name("交互id", 0)]
	public BBParameter<int> interactId;

	[Name("交互按钮text", 0)]
	public BBParameter<string> interactButtonText;

	[Name("需要开始前表演", 0)]
	[GatherPortsCallback]
	public bool needBeforeEscortPerformance;

	[Name("检查点数据", 0)]
	public BBParameter<List<CheckpointConfig>> checkpointConfigs;

	private FlowOutput m_OutInteractStartTask;

	private FlowOutput m_OutBeforeEscortPerformance;

	private FlowOutput m_OutOnFinishTask;

	private TaskEscortModule m_Module;

	private List<FlowOutput> m_OutCheckpointPerformanceList = new List<FlowOutput>();

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", InInitialize);
		AddFlowInput("检查点表演完成", InCheckpointPerformanceComplete);
		m_OutBeforeEscortPerformance = null;
		if (needBeforeEscortPerformance)
		{
			m_OutBeforeEscortPerformance = AddFlowOutput("护送前表演开始");
			AddFlowInput("护送前表演完成", InBeforeEscortPerformanceComplete);
		}
		m_OutInteractStartTask = AddFlowOutput("触发交互: 护送开始");
		m_OutCheckpointPerformanceList.Clear();
		for (int i = 0; i < checkpointConfigs.value.Count; i++)
		{
			m_OutCheckpointPerformanceList.Add(AddFlowOutput($"检查点{i} 开始播放剧情"));
		}
		m_OutOnFinishTask = AddFlowOutput("护送完成");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("TaskEscortNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("TaskEscortNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_Module = component.AddPlayableModule<TaskEscortModule>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Module = null;
	}

	private void InInitialize(Flow flow)
	{
		if (m_Module != null)
		{
			TaskEscortInitData initData = new TaskEscortInitData
			{
				playableUpdateInterval = playableUpdateInterval.value,
				targetTag = targetTag.value,
				trackIconId = trackIconId.value,
				interactId = interactId.value,
				interactButtonText = interactButtonText.value,
				needBeforeEscortPerformance = needBeforeEscortPerformance,
				checkpointDatas = checkpointConfigs.value.ConvertAll((CheckpointConfig config) => config.GetCheckpointData()),
				OnInteractStartTask = OutInteractStartTask,
				OnBeforeEscortPerformanceBegin = OutBeforeEscortPerformanceBegin,
				OnOutOnFinishTask = OutFinishTask,
				OnCheckpointPerformanceBegin = OutCheckpointPerformanceBegin
			};
			m_Module.Initialize(initData);
		}
	}

	private void InCheckpointPerformanceComplete(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.CheckpointPerformanceComplete();
		}
	}

	private void InBeforeEscortPerformanceComplete(Flow flow)
	{
		m_Module?.BeforeEscortPerformanceComplete();
	}

	private void OutBeforeEscortPerformanceBegin()
	{
		m_OutBeforeEscortPerformance?.Call(default);
	}

	private void OutInteractStartTask()
	{
		m_OutInteractStartTask.Call(default);
	}

	private void OutFinishTask()
	{
		m_OutOnFinishTask.Call(default);
	}

	private void OutCheckpointPerformanceBegin(int checkpointIndex)
	{
		if (checkpointIndex < 0 || checkpointIndex >= m_OutCheckpointPerformanceList.Count)
		{
			MJLog.LogError("TaskEscortNode OutCheckpointPerformanceBegin 检查点索引超出范围!checkpointIndex:{0}", checkpointIndex, ELogModule.Playable);
		}
		else
		{
			m_OutCheckpointPerformanceList.get_Item(checkpointIndex).Call(default);
		}
	}
}
