using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Flows;

public class BaseFlowArgs
{
	public Action onFlowStart;

	public Action<float> onProcessing;

	public Action onFlowEnd;

	public List<FlowTaskArgs> taskArgsList = new List<FlowTaskArgs>();

	public virtual void Dispose()
	{
		onFlowStart = null;
		onProcessing = null;
		onFlowEnd = null;
		taskArgsList.Clear();
		OnDispose();
	}

	protected virtual void OnDispose()
	{
	}

	public void AddTaskArgs(FlowTaskArgs args)
	{
		taskArgsList.Add(args);
	}
}
