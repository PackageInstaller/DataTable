using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

public abstract class WorldUpdatableFlowNode : WorldFlowNodeBase, IRunning, IGraphElement
{
	private const string WORLD_FLOW_NODE_NAME = "WorldUpdatableFlowNode";

	public bool isRunning { get; set; }

	public virtual bool autoStopUpdateRunningOnPaused { get; }

	public virtual bool autoStartUpdateRunningOnStart { get; }

	public void Running()
	{
		try
		{
			OnUpdate(graph.deltaTime);
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnUpdate function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldUpdatableFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected abstract void OnUpdate(float deltaTime);

	public sealed override void OnGraphPaused()
	{
		try
		{
			if (autoStopUpdateRunningOnPaused)
			{
				StopUpdateRunning();
			}
			OnPaused();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnPaused function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldUpdatableFlowNode", name, ID, graph?.name, arg);
		}
	}

	public sealed override void OnGraphUnpaused()
	{
		try
		{
			if (autoStopUpdateRunningOnPaused && !isRunning)
			{
				StartUpdateRunning();
			}
			OnUnPaused();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnPaused function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldUpdatableFlowNode", name, ID, graph?.name, arg);
		}
	}

	public sealed override void OnGraphStarted()
	{
		try
		{
			if (autoStartUpdateRunningOnStart)
			{
				StartUpdateRunning();
			}
			OnStart();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnStart function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldUpdatableFlowNode", name, ID, graph?.name, arg);
		}
	}

	public sealed override void OnGraphStoped()
	{
		try
		{
			StopUpdateRunning();
			OnStop();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnStop function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldUpdatableFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected void StartUpdateRunning()
	{
		if (!isRunning)
		{
			if ((bool)flowGraph)
			{
				flowGraph.StartRunning(this);
			}
			else
			{
				MJLog.LogError("不能启动一个无所属FlowGraph的 WorldUpdatableFlowNode 的Update running!");
			}
		}
	}

	protected void StopUpdateRunning()
	{
		if (isRunning)
		{
			if ((bool)flowGraph)
			{
				flowGraph.StopRunning(this);
			}
			else
			{
				MJLog.LogError("不能停止一个无所属FlowGraph的 WorldUpdatableFlowNode 的update running!");
			}
		}
	}
}
