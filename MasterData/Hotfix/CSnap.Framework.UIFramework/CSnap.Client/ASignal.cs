#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

public abstract class ASignal : ABaseSignal
{
	private List<Action> addList = new List<Action>(32);

	private List<Action> removeList = new List<Action>(32);

	private readonly List<Action> callbacks = new List<Action>(32);

	public void AddListener(Action handler)
	{
		removeList.Remove(handler);
		if (!addList.Contains(handler))
		{
			addList.Add(handler);
			isDirty = true;
		}
	}

	public void RemoveListener(Action handler)
	{
		addList.Remove(handler);
		if (!removeList.Contains(handler))
		{
			removeList.Add(handler);
			isDirty = true;
		}
	}

	protected override void ProcessListeners()
	{
		if (!isDirty)
		{
			return;
		}
		foreach (Action remove in removeList)
		{
			callbacks.Remove(remove);
		}
		removeList.Clear();
		foreach (Action add in addList)
		{
			if (!callbacks.Contains(add))
			{
				callbacks.Add(add);
			}
		}
		addList.Clear();
		isDirty = false;
	}

	public void Dispatch()
	{
		ProcessListeners();
		for (int i = 0; i < callbacks.Count; i++)
		{
			callbacks.get_Item(i)();
		}
	}
}
public abstract class ASignal<T> : ABaseSignal
{
	private List<Action<T>> addList = new List<Action<T>>(32);

	private List<Action<T>> removeList = new List<Action<T>>(32);

	private readonly List<Action<T>> callbacks = new List<Action<T>>(32);

	public void AddListener(Action<T> handler)
	{
		removeList.Remove(handler);
		if (!addList.Contains(handler))
		{
			addList.Add(handler);
			isDirty = true;
		}
	}

	public void RemoveListener(Action<T> handler)
	{
		addList.Remove(handler);
		if (!removeList.Contains(handler))
		{
			removeList.Add(handler);
			isDirty = true;
		}
	}

	protected override void ProcessListeners()
	{
		if (!isDirty)
		{
			return;
		}
		foreach (Action<T> remove in removeList)
		{
			callbacks.Remove(remove);
		}
		removeList.Clear();
		foreach (Action<T> add in addList)
		{
			if (!callbacks.Contains(add))
			{
				callbacks.Add(add);
			}
		}
		addList.Clear();
		isDirty = false;
	}

	public void Dispatch(T arg1)
	{
		ProcessListeners();
		for (int i = 0; i < callbacks.Count; i++)
		{
			try
			{
				callbacks.get_Item(i)(arg1);
			}
			catch (Exception ex)
			{
				CSnapLogInstance.Error("An error occurred !!!: " + ex.ToString() + " ");
			}
		}
	}
}
public abstract class ASignal<T, U> : ABaseSignal
{
	private List<Action<T, U>> addList = new List<Action<T, U>>(32);

	private List<Action<T, U>> removeList = new List<Action<T, U>>(32);

	private readonly List<Action<T, U>> callbacks = new List<Action<T, U>>(32);

	public void AddListener(Action<T, U> handler)
	{
		removeList.Remove(handler);
		if (!addList.Contains(handler))
		{
			addList.Add(handler);
			isDirty = true;
		}
	}

	public void RemoveListener(Action<T, U> handler)
	{
		addList.Remove(handler);
		if (!removeList.Contains(handler))
		{
			removeList.Add(handler);
			isDirty = true;
		}
	}

	protected override void ProcessListeners()
	{
		if (!isDirty)
		{
			return;
		}
		foreach (Action<T, U> remove in removeList)
		{
			callbacks.Remove(remove);
		}
		removeList.Clear();
		foreach (Action<T, U> add in addList)
		{
			if (!callbacks.Contains(add))
			{
				callbacks.Add(add);
			}
		}
		addList.Clear();
		isDirty = false;
	}

	public void Dispatch(T arg1, U arg2)
	{
		ProcessListeners();
		for (int i = 0; i < callbacks.Count; i++)
		{
			callbacks.get_Item(i)(arg1, arg2);
		}
	}
}
public abstract class ASignal<T, U, V> : ABaseSignal
{
	private List<Action<T, U, V>> addList = new List<Action<T, U, V>>(32);

	private List<Action<T, U, V>> removeList = new List<Action<T, U, V>>(32);

	private readonly List<Action<T, U, V>> callbacks = new List<Action<T, U, V>>(32);

	public void AddListener(Action<T, U, V> handler)
	{
		removeList.Remove(handler);
		if (!addList.Contains(handler))
		{
			addList.Add(handler);
			isDirty = true;
		}
	}

	public void RemoveListener(Action<T, U, V> handler)
	{
		addList.Remove(handler);
		if (!removeList.Contains(handler))
		{
			removeList.Add(handler);
			isDirty = true;
		}
	}

	protected override void ProcessListeners()
	{
		if (!isDirty)
		{
			return;
		}
		foreach (Action<T, U, V> remove in removeList)
		{
			callbacks.Remove(remove);
		}
		removeList.Clear();
		foreach (Action<T, U, V> add in addList)
		{
			if (!callbacks.Contains(add))
			{
				callbacks.Add(add);
			}
		}
		addList.Clear();
		isDirty = false;
	}

	public void Dispatch(T arg1, U arg2, V arg3)
	{
		ProcessListeners();
		for (int i = 0; i < callbacks.Count; i++)
		{
			callbacks.get_Item(i)(arg1, arg2, arg3);
		}
	}
}
public abstract class ASignal<T, U, V, C> : ABaseSignal
{
	private List<Action<T, U, V, C>> addList = new List<Action<T, U, V, C>>(32);

	private List<Action<T, U, V, C>> removeList = new List<Action<T, U, V, C>>(32);

	private readonly List<Action<T, U, V, C>> callbacks = new List<Action<T, U, V, C>>(32);

	public void AddListener(Action<T, U, V, C> handler)
	{
		removeList.Remove(handler);
		if (!addList.Contains(handler))
		{
			addList.Add(handler);
			isDirty = true;
		}
	}

	public void RemoveListener(Action<T, U, V, C> handler)
	{
		addList.Remove(handler);
		if (!removeList.Contains(handler))
		{
			removeList.Add(handler);
			isDirty = true;
		}
	}

	protected override void ProcessListeners()
	{
		if (!isDirty)
		{
			return;
		}
		foreach (Action<T, U, V, C> remove in removeList)
		{
			callbacks.Remove(remove);
		}
		removeList.Clear();
		foreach (Action<T, U, V, C> add in addList)
		{
			if (!callbacks.Contains(add))
			{
				callbacks.Add(add);
			}
		}
		addList.Clear();
		isDirty = false;
	}

	public void Dispatch(T arg1, U arg2, V arg3, C arg4)
	{
		ProcessListeners();
		for (int i = 0; i < callbacks.Count; i++)
		{
			callbacks.get_Item(i)(arg1, arg2, arg3, arg4);
		}
	}
}
