using System;
using System.Collections.Generic;

namespace Azur.Gameplay;

public class TagStateExecutor : ITagStateWrapper, IDisposable
{
	public Action onExecute;

	public Action<EStateEndType> endExecute;

	private int count;

	public TagState state { get; protected set; }

	public TagStateExecutor(TagState state, Action onExecute = null, Action<EStateEndType> endExecute = null)
	{
		this.state = state;
		this.onExecute = onExecute;
		this.endExecute = endExecute;
		state.onActive += OnActive;
		state.onDeactive += OnDeactive;
	}

	public void TryExecute()
	{
		state.TryActive();
		switch (state.curFsmType)
		{
		case ETagStateFsmType.Active:
			Execute();
			break;
		case ETagStateFsmType.Dependence:
		case ETagStateFsmType.Wait:
			count++;
			break;
		}
	}

	public void Execute()
	{
		onExecute?.Invoke();
	}

	private void OnActive()
	{
		while (count > 0)
		{
			onExecute?.Invoke();
			count--;
		}
	}

	private void OnDeactive(EStateEndType endType)
	{
		if (endType == EStateEndType.Completed)
		{
			count = 0;
		}
		endExecute?.Invoke(endType);
	}

	public void Dispose()
	{
		state.onActive -= OnActive;
		state.onDeactive -= OnDeactive;
	}
}
public class TagStateExecutor<T> : ITagStateWrapper
{
	protected Queue<T> queue = new Queue<T>();

	public Action<T> onExecute;

	public Action<EStateEndType> endExecute;

	public TagState state { get; protected set; }

	public TagStateExecutor(TagState state, Action<T> onExecute = null, Action<EStateEndType> endExecute = null)
	{
		this.state = state;
		this.onExecute = onExecute;
		this.endExecute = endExecute;
		state.onActive += OnActive;
		state.onDeactive += OnDeactive;
	}

	public void TryExecute(T param)
	{
		state.TryActive();
		switch (state.curFsmType)
		{
		case ETagStateFsmType.Active:
			Execute(param);
			break;
		case ETagStateFsmType.Dependence:
		case ETagStateFsmType.Wait:
			queue.Enqueue(param);
			break;
		}
	}

	public void Execute(T param)
	{
		onExecute?.Invoke(param);
	}

	private void OnActive()
	{
		while (queue.Count > 0)
		{
			T obj = queue.Dequeue();
			onExecute?.Invoke(obj);
		}
	}

	private void OnDeactive(EStateEndType endType)
	{
		if (endType == EStateEndType.Completed)
		{
			queue.Clear();
		}
		endExecute?.Invoke(endType);
	}
}
