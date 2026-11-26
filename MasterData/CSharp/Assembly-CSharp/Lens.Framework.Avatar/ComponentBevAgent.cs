using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.Avatar;

public class ComponentBevAgent : IBevAgent, IAvatarAgent, IClass
{
	public List<Component> components;

	private bool m_isFirstMotionRenderElement;

	private MotionRenderElement m_motionRenderElement;

	public IAvatar avatar { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public MotionRenderElement motionRenderElement
	{
		get
		{
			if (!m_isFirstMotionRenderElement)
			{
				m_motionRenderElement = avatar.gameObject.GetComponentInChildren<MotionRenderElement>();
				m_isFirstMotionRenderElement = true;
			}
			return m_motionRenderElement;
		}
	}

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
		if (avatar is ModelControl modelControl)
		{
			components = modelControl.components;
		}
		else if (avatar is ModelControl2 modelControl2)
		{
			components = modelControl2.components.ToList();
		}
	}

	public void OnReset()
	{
		avatar = null;
		components = null;
		m_isFirstMotionRenderElement = false;
		m_motionRenderElement = null;
	}

	public T Get<T>()
	{
		if (components != null)
		{
			for (int i = 0; i < components.Count; i++)
			{
				Component component = components.get_Item(i);
				if (component is T)
				{
					return (T)(object)((component is T) ? component : null);
				}
			}
		}
		return avatar.gameObject.GetComponentInChildren<T>();
	}

	public Component GetByType(Type type)
	{
		if (components != null)
		{
			for (int i = 0; i < components.Count; i++)
			{
				Component component = components.get_Item(i);
				if ((bool)component && component.GetType() == type)
				{
					return components.get_Item(i);
				}
			}
		}
		return avatar.gameObject.GetComponentInChildren(type);
	}

	public T Get<T>(string name)
	{
		if (components == null)
		{
			return default;
		}
		for (int i = 0; i < components.Count; i++)
		{
			Component component = components.get_Item(i);
			if (component is T result && string.Equals(component.name, name))
			{
				return result;
			}
		}
		return default;
	}

	public void Gets<T>(ref List<T> list)
	{
		if (components == null)
		{
			return;
		}
		for (int i = 0; i < components.Count; i++)
		{
			if (components.get_Item(i) is T item)
			{
				list.Add(item);
			}
		}
	}

	public void Gets<T>(ICollection<T> list)
	{
		if (components == null)
		{
			return;
		}
		for (int i = 0; i < components.Count; i++)
		{
			if (components.get_Item(i) is T item)
			{
				list.Add(item);
			}
		}
	}
}
