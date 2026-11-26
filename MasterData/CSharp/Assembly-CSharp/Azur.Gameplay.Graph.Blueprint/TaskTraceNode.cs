using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.TaskTrace;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("跟踪玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("跟踪玩法 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class TaskTraceNode : BasePlayableFlowNode
{
	[Name("玩法Update间隔", 0)]
	public BBParameter<float> playableUpdateInterval;

	[Name("黑屏开启,关闭淡入时间", 0)]
	public BBParameter<float> blackMaskFadeInTime;

	[Name("超出距离跟踪失败", 0)]
	public BBParameter<float> lostDistance;

	[Name("到达目的地距离阈值", 0)]
	public BBParameter<float> arriveDestDisThreshold;

	[Name("到达目的地后延迟时间", 0)]
	public BBParameter<float> arriveDestDelayTime;

	[Header("------ 警戒 -------")]
	[Name("警戒机制 配置", 0)]
	public BBParameter<NpcAlertConfig> npcAlertConfig;

	[Header("------ 音效 -------")]
	[Name("跟踪中bgm", 0)]
	public BBParameter<string> audioName_TraceStart;

	[Name("重置时强制播放bgm", 0)]
	public bool forcePlayBgmOnReset;

	[Name("跟踪失败音效", 0)]
	public BBParameter<string> audioName_TraceFailed;

	[Name("跟踪成功音效", 0)]
	public BBParameter<string> audioName_TraceSuccess;

	[Name("警戒开始音效", 0)]
	public BBParameter<string> audioName_AlertBegin;

	[Name("警戒结束音效", 0)]
	public BBParameter<string> audioName_AlertEnd;

	[Header("------ 剧情 -------")]
	[Name("跟踪开始剧情", 0)]
	public BBParameter<int> startDialogue;

	[Name("警戒剧情", 0)]
	public List<BBParameter<int>> alertDialogueList = new List<BBParameter<int>>();

	[Name("发现玩家剧情", 0)]
	public BBParameter<int> foundDialogue;

	[Name("弱警戒值剧情cd", 0)]
	public BBParameter<float> weakAlertDialogueCD;

	[Header("------ 飘字 -------")]
	[Name("跟踪开始飞字", 0)]
	public BBParameter<string> traceStartMsgKey;

	[Name("跟踪失败飞字", 0)]
	public BBParameter<string> traceFailedMsgKey;

	private FlowOutput m_OutInitialize;

	private FlowOutput m_OutRestartTrace;

	private FlowOutput m_OutTooFarDialogueBegin;

	private FlowOutput m_OutTraceFinish;

	private TaskTraceModule m_Module;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", InInitialize);
		AddFlowInput("重置跟踪", InRestart);
		AddFlowInput("跟踪开始", InStart);
		AddFlowInput("检查点剧情 开始", InCheckpointStoryBegin);
		AddFlowInput("检查点剧情 完成", InCheckpointStoryEnd);
		AddFlowInput("距离过远表演 完成", InTooFarDialogueEnd);
		m_OutInitialize = AddFlowOutput("初始化 完成");
		m_OutRestartTrace = AddFlowOutput("重置跟踪 完成");
		m_OutTooFarDialogueBegin = AddFlowOutput("触发 距离过远表演");
		m_OutTraceFinish = AddFlowOutput("跟踪完成");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("TaskTraceNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("TaskTraceNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_Module = component.AddPlayableModule<TaskTraceModule>();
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
			NpcAlertData npcAlertData = ((npcAlertConfig == null) ? default(NpcAlertData) : npcAlertConfig.value.GetData());
			TaskTraceInitData initData = new TaskTraceInitData
			{
				blackMaskFadeInTime = blackMaskFadeInTime.value,
				lostDistance = lostDistance.value,
				arriveDestDisThreshold = arriveDestDisThreshold.value,
				arriveDestDelayTime = arriveDestDelayTime.value,
				npcAlertData = npcAlertData,
				audioName_TraceStart = audioName_TraceStart.value,
				forcePlayBgmOnReset = forcePlayBgmOnReset,
				audioName_TraceFailed = audioName_TraceFailed.value,
				audioName_TraceSuccess = audioName_TraceSuccess.value,
				audioName_AlertBegin = audioName_AlertBegin.value,
				audioName_AlertEnd = audioName_AlertEnd.value,
				startDialogue = startDialogue.value,
				alertDialogueList = alertDialogueList.ConvertAll((BBParameter<int> x) => x.value),
				foundDialogue = foundDialogue.value,
				weakAlertDialogueCD = weakAlertDialogueCD.value,
				traceStartMsgKey = traceStartMsgKey.value,
				traceFailedMsgKey = traceFailedMsgKey.value,
				playableUpdateInterval = playableUpdateInterval.value,
				initializedAct = OnInitialized,
				restartTraceAct = OutRestartTrace,
				tooFarDialogueBeginAct = OutTooFarDialogueBegin,
				traceFinishAct = OutTraceFinish
			};
			m_Module.Initialize(initData);
		}
	}

	private void InRestart(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.RestartTrace();
		}
	}

	private void InStart(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.StartTrace();
		}
	}

	private void InCheckpointStoryBegin(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.CheckpointStoryBegin();
		}
	}

	private void InCheckpointStoryEnd(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.CheckpointStoryEnd();
		}
	}

	private void InTooFarDialogueEnd(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.TooFarDialogueEnd();
		}
	}

	private void OnInitialized()
	{
		m_OutInitialize.Call(default);
	}

	private void OutRestartTrace()
	{
		m_OutRestartTrace.Call(default);
	}

	private void OutTooFarDialogueBegin()
	{
		m_OutTooFarDialogueBegin.Call(default);
	}

	private void OutTraceFinish()
	{
		m_OutTraceFinish.Call(default);
	}
}
