using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public abstract class ObservableBase<T> : IObservableObj<T>
{
	protected T _value;

	private List<ListenerNode<T>> _listeners;

	protected List<ListenerNode<T>> Listeners
	{
		get
		{
			if (_listeners == null)
			{
				_listeners = AzurCollectionPool<List<ListenerNode<T>>, ListenerNode<T>>.Get();
			}
			return _listeners;
		}
	}

	public virtual T Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!EqualityComparer<T>.Default.Equals(_value, value))
			{
				T value2 = _value;
				_value = value;
				Notify(_value, value2);
			}
		}
	}

	protected ObservableBase(T initialValue = default(T))
	{
		_value = initialValue;
	}

	public void Bind(Action<T, T> callback, UIEntity owner = null, int priority = 0)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		Listeners.Add(new ListenerNode<T>(callback, owner, priority));
		Listeners.Sort((ListenerNode<T> a, ListenerNode<T> b) =>
		{
			int priority2 = b.Priority;
			return priority2.CompareTo(a.Priority);
		});
		callback(_value, _value);
	}

	public void Unbind(Action<T, T> callback, UIEntity owner = null)
	{
		if (_listeners == null)
		{
			return;
		}
		for (int num = _listeners.Count - 1; num >= 0; num--)
		{
			if (!(_listeners.get_Item(num).Callback != callback))
			{
				_listeners.RemoveAt(num);
			}
		}
	}

	public void MarkDirty()
	{
		Notify(_value, _value);
	}

	public void Release()
	{
		ReleaseValue();
		ReleaseListeners();
	}

	public virtual void ResetValue()
	{
	}

	public virtual void ReleaseValue()
	{
	}

	public void ReleaseListeners()
	{
		if (_listeners != null)
		{
			AzurCollectionPool<List<ListenerNode<T>>, ListenerNode<T>>.Release(_listeners);
			_listeners = null;
		}
	}

	protected void Notify(T newValue, T oldValue)
	{
		if (_listeners == null || _listeners.Count == 0)
		{
			return;
		}
		for (int num = _listeners.Count - 1; num >= 0; num--)
		{
			ListenerNode<T> listenerNode = _listeners.get_Item(num);
			if (!listenerNode.IsAlive)
			{
				_listeners.RemoveAt(num);
			}
			else
			{
				listenerNode.Callback(newValue, oldValue);
			}
		}
	}
}
