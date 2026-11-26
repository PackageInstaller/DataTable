using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public abstract class WorldFlowNodeBase : FlowNode
{
	private const string WORLD_NODE_NAME = "WorldFlowNode";

	public sealed override void OnCreate(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph assignedGraph)
	{
		base.OnCreate(assignedGraph);
		if (Application.isEditor && !Application.isPlaying)
		{
			OnNodeCreateInEditor(assignedGraph);
		}
	}

	protected virtual void OnNodeCreateInEditor(Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Graph assignedGraph)
	{
	}

	public sealed override void OnDestroy()
	{
		base.OnDestroy();
		if (Application.isEditor && !Application.isPlaying)
		{
			OnNodeDestroyInEditor();
		}
	}

	protected virtual void OnNodeDestroyInEditor()
	{
	}

	protected sealed override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		return base.OnExecute(agent, blackboard);
	}

	public override void OnGraphStarted()
	{
		try
		{
			OnStart();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnStart function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected virtual void OnStart()
	{
	}

	public sealed override void OnPostGraphStarted()
	{
		try
		{
			OnPostStart();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnPostStart function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected virtual void OnPostStart()
	{
	}

	public override void OnGraphStoped()
	{
		try
		{
			OnStop();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnStop function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected virtual void OnStop()
	{
	}

	public sealed override void OnPostGraphStoped()
	{
		try
		{
			OnPostStop();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnPostStop function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected virtual void OnPostStop()
	{
	}

	public override void OnGraphPaused()
	{
		try
		{
			OnPaused();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnPaused function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected virtual void OnPaused()
	{
	}

	public override void OnGraphUnpaused()
	{
		try
		{
			OnUnPaused();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnUnPaused function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected virtual void OnUnPaused()
	{
	}

	protected sealed override void OnReset()
	{
		base.OnReset();
		try
		{
			OnNodeReset();
		}
		catch (Exception arg)
		{
			MJLog.LogError("Exception caught in OnNodeReset function of {0}:{1},node id:{2},node's graph:{3},exception:{4}", "WorldFlowNode", name, ID, graph?.name, arg);
		}
	}

	protected virtual void OnNodeReset()
	{
	}
}
