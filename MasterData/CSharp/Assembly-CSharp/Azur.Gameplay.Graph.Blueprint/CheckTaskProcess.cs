using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 任务节点完成监听", 0)]
[Category("世界/玩法")]
[Description("监听任务节点状态")]
public class CheckTaskProcess : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OutProcessing;

	private FlowOutput m_OutTaskNotInTrack;

	private ValueInput<int> m_TaskIdInput;

	private ValueInput<int> m_NodeIdInput;

	private ValueInput<long> m_StepIdInput;

	private ValueInput<bool> m_OnlyCheckTaskState;

	private int m_TaskId;

	private int m_NodeId;

	private long m_StepId;

	private int m_CheckNodeId;

	private bool m_Listening;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("任务已完成");
		m_OutProcessing = AddFlowOutput("任务进行中");
		m_OutTaskNotInTrack = AddFlowOutput("任务节点未到达");
		m_TaskIdInput = AddValueInput<int>("任务ID");
		m_NodeIdInput = AddValueInput<int>("节点ID").SetDefaultAndSerializedValue(-1);
		m_StepIdInput = AddValueInput<long>("步骤StepID(可空)").SetDefaultAndSerializedValue(-1L);
		m_OnlyCheckTaskState = AddValueInput<bool>("仅做检查任务状态,不触发任务完成事件").SetDefaultAndSerializedValue(v: false);
	}

	private void OnFlowInput(Flow f)
	{
		StopListenTaskEvent();
		m_TaskId = m_TaskIdInput.value;
		m_NodeId = m_NodeIdInput.value;
		m_StepId = m_StepIdInput.value;
		if (m_TaskId <= 0)
		{
			return;
		}
		m_CheckNodeId = ResolveTargetNodeId();
		if (m_CheckNodeId <= 0)
		{
			return;
		}
		if (IsTargetNodeFinished())
		{
			m_Out.Call(f);
			return;
		}
		if (IsTargetNodeRunning())
		{
			m_OutProcessing.Call(f);
		}
		else
		{
			m_OutTaskNotInTrack.Call(f);
		}
		if (!m_OnlyCheckTaskState.value)
		{
			StartListenTaskEvent();
		}
	}

	protected override void OnStop()
	{
		StopListenTaskEvent();
	}

	private bool IsTargetNodeFinished()
	{
		if (AzurWorld.TaskMgr != null)
		{
			return AzurWorld.TaskMgr.CheckTaskNodeIsFinished(m_TaskId, m_CheckNodeId);
		}
		return false;
	}

	private bool IsTargetNodeRunning()
	{
		if (AzurWorld.TaskMgr != null)
		{
			return AzurWorld.TaskMgr.CheckTaskNodeIsExecuting(m_TaskId, m_CheckNodeId);
		}
		return false;
	}

	private int ResolveTargetNodeId()
	{
		if (m_NodeId > 0)
		{
			return m_NodeId;
		}
		if (m_StepId <= 0)
		{
			return 0;
		}
		TDTaskStep data = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(m_StepId);
		if (data.id <= 0)
		{
			return 0;
		}
		if (data.taskId != m_TaskId)
		{
			return 0;
		}
		return data.nodeId;
	}

	private void StartListenTaskEvent()
	{
		if (!m_Listening && AzurWorld.TaskMgr != null)
		{
			m_Listening = true;
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		}
	}

	private void StopListenTaskEvent()
	{
		if (m_Listening && AzurWorld.TaskMgr != null)
		{
			m_Listening = false;
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		}
	}

	private void OnTaskDataChanged(ETaskEvent evt, VarList args)
	{
		if (m_Listening)
		{
			if (IsTargetNodeRunning())
			{
				m_OutProcessing.Call(default);
			}
			else if (IsTargetNodeFinished())
			{
				m_Out.Call(default);
				StopListenTaskEvent();
			}
		}
	}
}
