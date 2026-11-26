using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 检查其他玩法状态", 0)]
[Color("ff78e5")]
[Category("世界/玩法流程")]
[Description("检查指定的其他玩法状态，也可以在状态改变时触发后续节点")]
public class CheckOtherPlayableStateChangeNode : BasePlayableFlowNode
{
	[Name("目标玩法Id", 0)]
	public BBParameter<int> otherPlayableId;

	private ValueOutput<bool> m_HasStarted;

	private ValueOutput<bool> m_IsFinished;

	private ValueOutput<bool> m_IsTargetValid;

	private ValueOutput<bool> m_IsTargetUnitCreated;

	private FlowOutput m_OnStart;

	private FlowOutput m_OnStop;

	private FlowOutput m_Out;

	private bool m_HasRegistered;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始等待状态变化", OnStartWaitFlowInput);
		AddFlowInput("停止等待", OnStopWaitFlowInput);
		m_OnStart = AddFlowOutput("开始时");
		m_OnStop = AddFlowOutput("结束时");
		m_Out = AddFlowOutput("Out");
		m_HasStarted = AddValueOutput("是否已开始", IsTargetOtherPlayableStarted);
		m_IsFinished = AddValueOutput("是否已结束", IsTargetOtherPlayableFinished);
		m_IsTargetValid = AddValueOutput("目标玩法存在", IsTargetOtherPlayableUnitValid);
		m_IsTargetUnitCreated = AddValueOutput("目标玩法unit已创建", IsTargetOtherPlayableUnitCreated);
	}

	protected override void OnStart()
	{
		m_HasRegistered = false;
	}

	protected override void OnStop()
	{
		UnregisterCallbacks();
	}

	private void OnStartWaitFlowInput(Flow f)
	{
		if (!IsTargetOtherPlayableUnitValid())
		{
			m_Out.Call(f);
			return;
		}
		RegisterCallbacks();
		if (IsTargetOtherPlayableStarted() && m_OnStart.isConnected)
		{
			m_OnStart.Call(f);
		}
		m_Out.Call(f);
	}

	private void OnStopWaitFlowInput(Flow f)
	{
		UnregisterCallbacks();
	}

	private bool IsTargetOtherPlayableStarted()
	{
		return AzurWorld.PlayableUnitMgr.IsPlayableRunning(otherPlayableId?.value ?? 0);
	}

	private bool IsTargetOtherPlayableFinished()
	{
		if (!IsTargetOtherPlayableUnitValid())
		{
			return false;
		}
		return PlayableUnitHelper.CheckPlayableFinish(otherPlayableId.value);
	}

	private bool IsTargetOtherPlayableUnitValid()
	{
		if (otherPlayableId != null && otherPlayableId.value != 0)
		{
			return TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(otherPlayableId.value) != null;
		}
		return false;
	}

	private bool IsTargetOtherPlayableUnitCreated()
	{
		return GetTargetOtherPlayableUnit() != null;
	}

	private PlayableUnit GetTargetOtherPlayableUnit()
	{
		if (otherPlayableId == null || otherPlayableId.value == 0)
		{
			return null;
		}
		return AzurWorld.PlayableUnitMgr.GetUnit(otherPlayableId.value);
	}

	private void RegisterCallbacks()
	{
		if (m_OnStart.isConnected)
		{
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableStarted, OnTargetOtherPlayableStart);
		}
		if (m_OnStop.isConnected)
		{
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableStopped, OnTargetOtherPlayableStop);
		}
		m_HasRegistered = true;
	}

	private void UnregisterCallbacks()
	{
		if (m_HasRegistered)
		{
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStarted, OnTargetOtherPlayableStart);
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStopped, OnTargetOtherPlayableStop);
			m_HasRegistered = false;
		}
	}

	private void OnTargetOtherPlayableStart(EPlayableEvent eventType, VarList args)
	{
		if (args.GetInt(0) == otherPlayableId.value)
		{
			m_OnStart.Call(default);
		}
	}

	private void OnTargetOtherPlayableStop(EPlayableEvent eventType, VarList args)
	{
		if (args.GetInt(0) == otherPlayableId.value)
		{
			m_OnStop.Call(default);
		}
	}
}
