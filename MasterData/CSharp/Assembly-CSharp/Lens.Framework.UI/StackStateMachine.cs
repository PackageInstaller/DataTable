using System;
using System.Collections.Generic;

namespace Lens.Framework.UI;

public abstract class StackStateMachine
{
	protected readonly List<IState> stateList = new List<IState>();

	public IState CurrentState
	{
		get
		{
			if (stateList.Count <= 0)
			{
				return null;
			}
			return stateList.get_Item(stateList.Count - 1);
		}
	}

	public int StackCount => stateList.Count;

	public event Action<TransitionReason> OnPreStateChange;

	public event Action<TransitionReason> OnPostStateChange;

	public virtual void Push(IState newState, TransitionReason reason = TransitionReason.Pushed)
	{
		OnPreStateChange?.Invoke(reason);
		if (CurrentState != null)
		{
			CurrentState.OnPause(reason);
		}
		newState.SetStateMachine(this);
		stateList.Add(newState);
		newState.OnEnter(reason);
		OnPostStateChange?.Invoke(reason);
	}

	public virtual void Pop(TransitionReason reason = TransitionReason.Popped)
	{
		OnPreStateChange?.Invoke(reason);
		if (stateList.Count == 0)
		{
			OnPostStateChange?.Invoke(reason);
			return;
		}
		IState state = stateList.get_Item(stateList.Count - 1);
		stateList.RemoveAt(stateList.Count - 1);
		state.OnExit(reason);
		if (CurrentState != null)
		{
			CurrentState.OnResume(reason);
		}
		OnPostStateChange?.Invoke(reason);
	}

	public virtual void Insert(int index, IState newState, TransitionReason reason = TransitionReason.Special)
	{
		if (index >= 0 && index < stateList.Count)
		{
			newState.SetStateMachine(this);
			stateList.Insert(index, newState);
		}
	}

	public virtual void Replace(IState newState, TransitionReason reason = TransitionReason.Replaced)
	{
		if (stateList.Count == 0)
		{
			Push(newState, reason);
			return;
		}
		OnPreStateChange?.Invoke(reason);
		IState state = stateList.get_Item(stateList.Count - 1);
		stateList.RemoveAt(stateList.Count - 1);
		state.OnExit(reason);
		newState.SetStateMachine(this);
		stateList.Add(newState);
		newState.OnEnter(reason);
		OnPostStateChange?.Invoke(reason);
	}

	public virtual void PopUntil(IState target, TransitionReason reason = TransitionReason.PopUntilTarget)
	{
		if (target == null)
		{
			return;
		}
		int num = stateList.IndexOf(target);
		if (num >= 0)
		{
			OnPreStateChange?.Invoke(reason);
			while (stateList.Count > num + 1)
			{
				IState state = stateList.get_Item(stateList.Count - 1);
				stateList.RemoveAt(stateList.Count - 1);
				state.OnExit(reason);
			}
			if (CurrentState != null)
			{
				CurrentState.OnResume(reason);
			}
			OnPostStateChange?.Invoke(reason);
		}
	}

	public virtual void Remove(IState target, TransitionReason reason = TransitionReason.Removed)
	{
		if (target == null)
		{
			return;
		}
		int num = stateList.IndexOf(target);
		if (num >= 0)
		{
			OnPreStateChange?.Invoke(reason);
			while (stateList.Count > num + 1)
			{
				IState state = stateList.get_Item(stateList.Count - 1);
				stateList.RemoveAt(stateList.Count - 1);
				state.OnExit(reason);
			}
			IState state2 = stateList.get_Item(stateList.Count - 1);
			stateList.RemoveAt(stateList.Count - 1);
			state2.OnExit(reason);
			if (CurrentState != null)
			{
				CurrentState.OnResume(reason);
			}
			OnPostStateChange?.Invoke(reason);
		}
	}

	public virtual void Clear(TransitionReason reason = TransitionReason.Cleared)
	{
		while (stateList.Count > 0)
		{
			IState state = stateList.get_Item(stateList.Count - 1);
			stateList.RemoveAt(stateList.Count - 1);
			state.OnExit(reason);
		}
	}

	public virtual bool Contains(IState state)
	{
		return stateList.Contains(state);
	}

	public virtual string GetStackInfo()
	{
		if (stateList.Count == 0)
		{
			return "Empty";
		}
		List<string> list = new List<string>();
		foreach (IState state in stateList)
		{
			list.Add(state.GetName());
		}
		return string.Join(" -> ", list);
	}

	protected void NotifyPreStateChange(TransitionReason reason)
	{
		OnPreStateChange?.Invoke(reason);
	}

	protected void NotifyPostStateChange(TransitionReason reason)
	{
		OnPostStateChange?.Invoke(reason);
	}
}
