using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public abstract class TEntity : TObject
{
	private BetterSortedList<ETComponentType, TComponent> _components = new BetterSortedList<ETComponentType, TComponent>(4);

	protected BetterSortedList<ETComponentType, TComponent> componentMap => _components;

	public event Action<TEntity> onDisposeEvent;

	public T AddComponent<T>(ETComponentType componentType) where T : TComponent, new()
	{
		if (!_components.TryGetValue(componentType, out var value))
		{
			value = new T();
			_components.Add(componentType, value);
			value.OnCreate(this);
		}
		return value as T;
	}

	public T AddComponent<T>(ETComponentType componentType, out bool isCreate) where T : TComponent, new()
	{
		if (!_components.TryGetValue(componentType, out var value))
		{
			value = new T();
			_components.Add(componentType, value);
			value.OnCreate(this);
			isCreate = true;
		}
		else
		{
			isCreate = false;
		}
		return value as T;
	}

	public T AddComponentWithPool<T>(ETComponentType componentType) where T : TComponent, IReusableClass, new()
	{
		if (!_components.TryGetValue(componentType, out var value))
		{
			value = ClassPool.Get<T>();
			_components.Add(componentType, value);
			value.OnCreate(this);
		}
		return value as T;
	}

	public T AddComponentWithPool<T>(ETComponentType componentType, out bool isCreate) where T : TComponent, IReusableClass, new()
	{
		if (!_components.TryGetValue(componentType, out var value))
		{
			value = ClassPool.Get<T>();
			_components.Add(componentType, value);
			value.OnCreate(this);
			isCreate = true;
		}
		else
		{
			isCreate = false;
		}
		return value as T;
	}

	public T AddComponent<T>(T component, ETComponentType componentType) where T : TComponent, new()
	{
		component.OnCreate(this);
		if (_components.ContainsKey(componentType))
		{
			_components.Remove(componentType);
		}
		_components.Add(componentType, component);
		return component;
	}

	public T GetComponent<T>(ETComponentType componentType) where T : TComponent
	{
		if (_components.TryGetValue(componentType, out var value))
		{
			return value as T;
		}
		return null;
	}

	public bool Exists<T>(ETComponentType componentType) where T : TComponent
	{
		return _components.ContainsKey(componentType);
	}

	public void DeleteComponent(ETComponentType componentType)
	{
		if (_components.TryGetValue(componentType, out var value))
		{
			_components.Remove(componentType);
			if (value is IReusableClass data)
			{
				ClassPool.PutAutoType(data);
			}
			else
			{
				value.Dispose();
			}
		}
	}

	public virtual void OnUpdate(float deltaTime)
	{
		foreach (KeyValuePair<ETComponentType, TComponent> item in componentMap)
		{
			item.Value.OnUpdate(deltaTime);
		}
	}

	protected void DispatchDisposeEvent()
	{
		onDisposeEvent?.Invoke(this);
		onDisposeEvent = null;
	}

	public override void Dispose()
	{
		DispatchDisposeEvent();
		DisposeComponents();
		base.Dispose();
	}

	protected void DisposeComponents()
	{
		while (_components.Count > 0)
		{
			KeyValuePair<ETComponentType, TComponent> byIndex = _components.GetByIndex(0);
			_components.RemoveByIndex(0);
			TComponent value = byIndex.Value;
			try
			{
				if (value is IReusableClass data)
				{
					ClassPool.PutAutoType(data);
				}
				else
				{
					value.Dispose();
				}
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
			}
		}
	}
}
