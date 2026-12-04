using System.Collections;
using System.Collections.Generic;
using NodeCanvas.Framework;
using UnityEngine;

namespace FlowCanvas.Nodes;

public abstract class LatentActionNodeBase : SimplexNode
{
	public enum InvocationMode
	{
		QueueCalls,
		FilterCalls
	}

	private struct RoutineData(IEnumerator enumerator, Flow flow)
	{
		public IEnumerator enumerator = enumerator;

		public Flow flow = flow;
	}

	public InvocationMode invocationMode;

	private FlowOutput onStart;

	private FlowOutput onUpdate;

	private FlowOutput onFinish;

	private FlowOutput onChangedTips;

	private Queue<RoutineData> routineQueue;

	private Coroutine currentCoroutine;

	private bool graphStoped;

	public override string name
	{
		get
		{
			if (routineQueue == null || routineQueue.Count <= 0)
			{
				return base.name;
			}
			return $"{base.name} [{routineQueue.Count.ToString()}]";
		}
	}

	public virtual bool allowRoutineQueueing => true;

	public sealed override void OnGraphStarted()
	{
		graphStoped = false;
	}

	public sealed override void OnGraphStoped()
	{
		graphStoped = true;
		BreakAll(callFinish: false);
	}

	protected void Begin(IEnumerator enumerator, Flow f)
	{
		RoutineData routineData = new RoutineData(enumerator, f);
		if (currentCoroutine == null)
		{
			currentCoroutine = parentNode.StartCoroutine(InternalCoroutine(routineData));
			return;
		}
		if (routineQueue == null)
		{
			routineQueue = new Queue<RoutineData>();
		}
		if (allowRoutineQueueing && invocationMode == InvocationMode.QueueCalls)
		{
			routineQueue.Enqueue(routineData);
		}
	}

	protected void BreakAll(bool callFinish)
	{
		if (currentCoroutine != null)
		{
			parentNode.StopCoroutine(currentCoroutine);
			currentCoroutine = null;
			routineQueue = null;
			parentNode.SetStatus(Status.Resting);
			OnBreak();
			if (!graphStoped & callFinish)
			{
				onFinish.Call(default);
			}
		}
	}

	private IEnumerator InternalCoroutine(RoutineData data)
	{
		Flow f = data.flow;
		parentNode.SetStatus(Status.Running);
		if (onStart != null)
		{
			onStart.Call(f);
		}
		f.BeginBreakBlock(() =>
		{
			BreakAll(callFinish: true);
		});
		while (data.enumerator.MoveNext())
		{
			while (!parentNode.graph.didUpdateLastFrame)
			{
				yield return null;
			}
			if (onUpdate != null)
			{
				onUpdate.Call(f);
			}
			yield return data.enumerator.Current;
		}
		f.EndBreakBlock();
		parentNode.SetStatus(Status.Resting);
		onFinish.Call(f);
		OnFinishCall();
		currentCoroutine = null;
		if (routineQueue != null && routineQueue.Count > 0)
		{
			RoutineData data2 = routineQueue.Dequeue();
			currentCoroutine = parentNode.StartCoroutine(InternalCoroutine(data2));
		}
	}

	protected virtual void OnFinishCall()
	{
		onChangedTips.Call(default);
	}

	protected override void OnRegisterPorts(FlowNode node)
	{
		if (allowRoutineQueueing)
		{
			onStart = node.AddFlowOutput("Start", "Out");
			onUpdate = node.AddFlowOutput("Update", "Doing");
		}
		onFinish = node.AddFlowOutput("Finish", "Done");
		onChangedTips = node.AddFlowOutput("Finish触发提示", "Tips");
		OnRegisterDerivedPorts(node);
		if (allowRoutineQueueing)
		{
			node.AddFlowInput("Break", (Flow f) =>
			{
				BreakAll(callFinish: true);
			});
			node.AddFlowInput("Cancel", (Flow f) =>
			{
				BreakAll(callFinish: false);
			});
		}
	}

	protected abstract void OnRegisterDerivedPorts(FlowNode node);

	public virtual void OnBreak()
	{
	}
}
