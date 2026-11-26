using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Flows;

public class FlowPool
{
	private Dictionary<Type, BaseFlowArgs> _flowArgsPool = new Dictionary<Type, BaseFlowArgs>();

	private Dictionary<EFlowTaskType, FlowTask> _taskPool = new Dictionary<EFlowTaskType, FlowTask>();

	private Dictionary<Type, FlowTaskArgs> _argsPool = new Dictionary<Type, FlowTaskArgs>();

	internal void Dispose()
	{
		foreach (BaseFlowArgs value in _flowArgsPool.Values)
		{
			value.Dispose();
		}
	}

	public FlowTask FetchTask(EFlowTaskType taskType)
	{
		if (!_taskPool.TryGetValue(taskType, out var value))
		{
			if (!FlowDefine.taskTypeDict.TryGetValue(taskType, out var value2))
			{
				value2 = typeof(FlowTask);
			}
			value = Activator.CreateInstance(value2) as FlowTask;
			_taskPool.Add(taskType, value);
		}
		value.Reset();
		return value;
	}

	public T FetchTaskArgs<T>() where T : FlowTaskArgs
	{
		if (!_argsPool.TryGetValue(typeof(T), out var value))
		{
			value = Activator.CreateInstance(typeof(T)) as FlowTaskArgs;
		}
		return value as T;
	}

	public void ReleaseTaskArgs<T>(T args) where T : FlowTaskArgs
	{
		args.Reset();
		_argsPool.set_Item(typeof(T), (FlowTaskArgs)args);
	}

	public T FetchFlowArgs<T>() where T : BaseFlowArgs
	{
		Type typeFromHandle = typeof(T);
		if (!_flowArgsPool.Remove(typeFromHandle, out var value))
		{
			value = Activator.CreateInstance<T>();
		}
		return value as T;
	}

	public void ReleaseFlowArgs(BaseFlowArgs flowArgs)
	{
		if (flowArgs != null)
		{
			flowArgs.Dispose();
			Type type = flowArgs.GetType();
			_flowArgsPool.set_Item(type, flowArgs);
		}
	}
}
