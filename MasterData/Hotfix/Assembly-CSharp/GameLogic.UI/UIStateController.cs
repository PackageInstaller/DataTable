using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.UI;

[AddComponentMenu("UI/UIStateController")]
public class UIStateController : MonoBehaviour
{
	[Serializable]
	public abstract class IState
	{
		public bool enable = true;

		public abstract Component GetComponent();

		public abstract Component CopyDataToCom();

		public abstract Component CopyComToData();

		public abstract Component DefauleHide();
	}

	[Serializable]
	public class State
	{
		public string name = string.Empty;

		public List<StateNode> nodes = new List<StateNode>();

		public List<StateTransform> transforms = new List<StateTransform>();

		public List<StatePanel> panels = new List<StatePanel>();

		public List<StateBoxCollider> colliders = new List<StateBoxCollider>();
	}

	public List<State> states = new List<State>();

	public int index;

	[NonSerialized]
	public List<IState> defaults = new List<IState>();

	private HashSet<Component> m_DefaultHash;

	private State state
	{
		get
		{
			if (states.Count <= index)
			{
				return null;
			}
			return states.get_Item(index);
		}
	}

	public string currentStateName
	{
		get
		{
			if (state != null)
			{
				return state.name;
			}
			return string.Empty;
		}
	}

	public void SetState(string name)
	{
		if (m_DefaultHash == null)
		{
			ResetDefaultValue();
		}
		State state = null;
		for (int i = 0; i < states.Count; i++)
		{
			state = states.get_Item(i);
			if (states.get_Item(i).name == name)
			{
				index = i;
				break;
			}
		}
		if (state != null)
		{
			CopyDataToCom(state);
			return;
		}
		Debug.LogError("不存在的状态", name);
	}

	public bool HasState(string name)
	{
		for (int i = 0; i < states.Count; i++)
		{
			if (states.get_Item(i).name == name)
			{
				return true;
			}
		}
		return false;
	}

	private void CopyDataToCom(State state)
	{
		int num = 0;
		int num2 = 0;
		HashSet<Component> hashSet = new HashSet<Component>();
		if (state != null)
		{
			num2 = state.nodes.Count;
			for (num = 0; num < num2; num++)
			{
				hashSet.Add(state.nodes.get_Item(num).CopyDataToCom());
			}
			num2 = state.transforms.Count;
			for (num = 0; num < num2; num++)
			{
				hashSet.Add(state.transforms.get_Item(num).CopyDataToCom());
			}
			num2 = state.panels.Count;
			for (num = 0; num < num2; num++)
			{
				hashSet.Add(state.panels.get_Item(num).CopyDataToCom());
			}
			num2 = state.colliders.Count;
			for (num = 0; num < num2; num++)
			{
				hashSet.Add(state.colliders.get_Item(num).CopyDataToCom());
			}
		}
		num2 = defaults.Count;
		for (num = 0; num < num2; num++)
		{
			Component component = defaults.get_Item(num).GetComponent();
			if (!hashSet.Contains(component))
			{
				defaults.get_Item(num).DefauleHide();
			}
		}
	}

	private void AddDefaultValue(List<IState> defaults, IState state, Component c)
	{
		if (!m_DefaultHash.Contains(c))
		{
			m_DefaultHash.Add(c);
			defaults.Add(state);
		}
	}

	public void ResetDefaultValue()
	{
		m_DefaultHash = new HashSet<Component>();
		defaults.Clear();
		foreach (State state in states)
		{
			foreach (StateNode node in state.nodes)
			{
				AddDefaultValue(defaults, node, node.node);
			}
			foreach (StateTransform transform in state.transforms)
			{
				AddDefaultValue(defaults, transform, transform.transform);
			}
			foreach (StatePanel panel in state.panels)
			{
				AddDefaultValue(defaults, panel, panel.panel);
			}
			foreach (StateBoxCollider collider in state.colliders)
			{
				AddDefaultValue(defaults, collider, collider.collider);
			}
		}
	}
}
