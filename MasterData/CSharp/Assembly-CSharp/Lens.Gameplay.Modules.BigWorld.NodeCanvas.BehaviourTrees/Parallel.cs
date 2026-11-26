using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Parallel", 8)]
[Category("Composites")]
[Description("同时执行(其实还是有先后顺序的)所有子节点。根据Policy返回成功或失败")]
[Icon("Parallel", false, "")]
[Color("ff64cb")]
public class Parallel : BTComposite
{
	public enum ParallelPolicy
	{
		FirstFailure,
		FirstSuccess,
		FirstSuccessOrFailure
	}

	[Tooltip("policy 决定Parallel 节点何时结束并且返回其状态")]
	public ParallelPolicy policy;

	[Name("Dynamic", 0)]
	[Tooltip("如果为True，已经运行结束的每个子节点会重复运行直至满足Policy，或者所有的子节点运行了至少一次")]
	public bool dynamic;

	private bool[] finishedConnections;

	private int finishedConnectionsCount;

	public override void OnGraphStarted()
	{
		finishedConnections = new bool[outConnections.Count];
		finishedConnectionsCount = 0;
		_ = (entity?.entity)?.data;
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		Status status = Status.Resting;
		for (int i = 0; i < outConnections.Count; i++)
		{
			Connection connection = outConnections.get_Item(i);
			if (finishedConnections.Length <= i)
			{
				if (!(graph == null))
				{
					_ = graph.hasInitialized;
					_ = graph.isPaused;
					Entity entity = this.entity.entity;
					if (entity != null && entity.data == null)
					{
					}
				}
				continue;
			}
			bool flag = finishedConnections[i];
			if (!dynamic & flag)
			{
				continue;
			}
			if ((connection.status != Status.Running) & flag)
			{
				connection.Reset();
			}
			base.status = connection.Execute(agent, blackboard);
			if (status == Status.Resting)
			{
				if (base.status == Status.Failure && (policy == ParallelPolicy.FirstFailure || policy == ParallelPolicy.FirstSuccessOrFailure))
				{
					status = Status.Failure;
				}
				if (base.status == Status.Success && (policy == ParallelPolicy.FirstSuccess || policy == ParallelPolicy.FirstSuccessOrFailure))
				{
					status = Status.Success;
				}
			}
			if (base.status != Status.Running && !flag)
			{
				finishedConnections[i] = true;
				finishedConnectionsCount++;
			}
		}
		if (status != Status.Resting)
		{
			ResetRunning();
			base.status = status;
			return status;
		}
		if (finishedConnectionsCount == outConnections.Count)
		{
			ResetRunning();
			switch (policy)
			{
			case ParallelPolicy.FirstFailure:
				return Status.Success;
			case ParallelPolicy.FirstSuccess:
				return Status.Failure;
			}
		}
		return Status.Running;
	}

	protected override void OnReset()
	{
		for (int i = 0; i < finishedConnections.Length; i++)
		{
			finishedConnections[i] = false;
		}
		finishedConnectionsCount = 0;
	}

	private void ResetRunning()
	{
		for (int i = 0; i < outConnections.Count; i++)
		{
			if (outConnections.get_Item(i).status == Status.Running)
			{
				outConnections.get_Item(i).Reset();
			}
		}
	}
}
