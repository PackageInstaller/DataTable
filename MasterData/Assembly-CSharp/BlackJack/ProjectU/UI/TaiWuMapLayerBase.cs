using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class TaiWuMapLayerBase : UIControllerBase
{
	private int m_currentMapId;

	private bool m_hasRegisteredComponents;

	private readonly List<TaiWuMapComponentBase> m_componentList = new List<TaiWuMapComponentBase>();

	private readonly Dictionary<Type, TaiWuMapComponentBase> m_componentDict = new Dictionary<Type, TaiWuMapComponentBase>();

	public int CurrentMapId
	{
		get
		{
			return m_currentMapId;
		}
		protected set
		{
			m_currentMapId = value;
		}
	}

	public abstract ScrollRect MapScrollRect { get; }

	public RectTransform MapScrollContent
	{
		get
		{
			if (!(MapScrollRect != null))
			{
				return null;
			}
			return MapScrollRect.content;
		}
	}

	public RectTransform MapViewport
	{
		get
		{
			if (!(MapScrollRect != null))
			{
				return null;
			}
			return MapScrollRect.viewport;
		}
	}

	public abstract RectTransform MapMountRoot { get; }

	public abstract RectTransform MapObjectRoot { get; }

	public abstract RectTransform RolesRoot { get; }

	public T GetMapComponent<T>() where T : TaiWuMapComponentBase
	{
		if (m_componentDict.TryGetValue(typeof(T), out var value))
		{
			return value as T;
		}
		for (int i = 0; i < m_componentList.Count; i++)
		{
			if (m_componentList.get_Item(i) is T result)
			{
				return result;
			}
		}
		return null;
	}

	public bool TryGetMapComponent<T>(out T _1) where T : TaiWuMapComponentBase
	{
		_1 = GetMapComponent<T>();
		return _1 != null;
	}

	public virtual bool SwitchMap(int _1)
	{
		TaiWuMapLoaderComponent mapComponent = GetMapComponent<TaiWuMapLoaderComponent>();
		if (mapComponent == null || !mapComponent.SwitchMap(_1))
		{
			return false;
		}
		CurrentMapId = _1;
		OnCurrentMapChanged(_1);
		RefreshMapEffects();
		return true;
	}

	public virtual void UpdateMapObject()
	{
		GetMapComponent<TaiWuMapObjectLayerBase>()?.Refresh();
	}

	public virtual void RefreshMapEffects()
	{
		GetMapComponent<TaiWuMapEffectComponent>()?.RefreshEffects();
	}

	public virtual bool FocusGrid(int _1, int _1)
	{
		return GetMapComponent<TaiWuMapViewportComponent>()?.FocusGrid(_1, _1) ?? false;
	}

	public virtual void SyncScrollContentSize()
	{
		GetMapComponent<TaiWuMapViewportComponent>()?.SyncScrollContentSize();
	}

	public virtual void ClearMap()
	{
		foreach (TaiWuMapComponentBase component in m_componentList)
		{
			component?.Clear();
		}
		CurrentMapId = 0;
	}

	protected abstract void RegisterMapComponents();

	protected virtual void OnCurrentMapChanged(int _1)
	{
	}

	protected void RegisterMapComponent<T>(T _1) where T : TaiWuMapComponentBase
	{
		if (_1 != null)
		{
			Type typeFromHandle = typeof(T);
			m_componentDict.set_Item(typeFromHandle, (TaiWuMapComponentBase)_1);
			if (!m_componentList.Contains(_1))
			{
				m_componentList.Add(_1);
			}
			_1.Init(this);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		RegisterMapComponentsOnce();
	}

	public override void Clear()
	{
		ClearMap();
		base.Clear();
	}

	private void RegisterMapComponentsOnce()
	{
		if (!m_hasRegisteredComponents)
		{
			m_hasRegisteredComponents = true;
			RegisterMapComponents();
		}
	}
}
