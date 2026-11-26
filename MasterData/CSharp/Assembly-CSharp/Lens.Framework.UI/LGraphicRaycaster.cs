using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LGraphicRaycaster : GraphicRaycaster
{
	[SerializeField]
	private List<GraphicRaycaster> m_children;

	public List<GraphicRaycaster> Children => m_children;

	protected override void OnEnable()
	{
		base.OnEnable();
		SetChildrenEnabled(v: true);
	}

	protected override void OnDisable()
	{
		SetChildrenEnabled(v: false);
		base.OnDisable();
	}

	private void SetChildrenEnabled(bool v)
	{
		if (m_children == null)
		{
			return;
		}
		foreach (GraphicRaycaster child in m_children)
		{
			if ((bool)child && child.enabled != v)
			{
				child.enabled = v;
			}
		}
	}

	[ContextMenu("Auto Collect Children")]
	public void AutoCollectChildren()
	{
		if (m_children == null)
		{
			m_children = new List<GraphicRaycaster>();
		}
		else
		{
			m_children.Clear();
		}
		GetComponentsInChildren(includeInactive: true, m_children);
		m_children.Remove(this);
	}
}
