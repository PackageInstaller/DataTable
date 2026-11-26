using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeCommonRendererVisible : IClass
{
	private Transform m_ParentNode;

	private List<Renderer> m_ChildRendererList;

	private HashSet<EEntityHideSource> m_HideSourceSet = new HashSet<EEntityHideSource>();

	private bool m_IsVisible = true;

	private bool m_Init;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(Transform parentNode)
	{
		m_Init = false;
		m_IsVisible = true;
		m_ParentNode = parentNode;
		m_ChildRendererList?.Clear();
		m_HideSourceSet.Clear();
	}

	public void SetVisible(bool visible, EEntityHideSource hideSource)
	{
		if (visible)
		{
			m_HideSourceSet.Remove(hideSource);
		}
		else
		{
			m_HideSourceSet.Add(hideSource);
		}
		RefreshChildRenderersVisible();
	}

	private void InitChildRenderers()
	{
		m_ChildRendererList?.Clear();
		if (!(m_ParentNode == null))
		{
			Renderer[] componentsInChildren = m_ParentNode.GetComponentsInChildren<Renderer>(includeInactive: true);
			if (m_ChildRendererList == null)
			{
				m_ChildRendererList = new List<Renderer>(componentsInChildren.Length);
			}
			Renderer[] array = componentsInChildren;
			foreach (Renderer item in array)
			{
				m_ChildRendererList.Add(item);
			}
		}
	}

	private void RefreshChildRenderersVisible()
	{
		bool flag = m_HideSourceSet.Count == 0;
		if (m_IsVisible == flag && m_Init)
		{
			return;
		}
		if (!m_Init)
		{
			InitChildRenderers();
		}
		m_IsVisible = flag;
		foreach (Renderer childRenderer in m_ChildRendererList)
		{
			if (!(childRenderer == null))
			{
				childRenderer.enabled = flag;
			}
		}
		m_Init = true;
	}

	public void OnReset()
	{
		m_Init = false;
		m_ParentNode = null;
		m_ChildRendererList?.Clear();
		m_HideSourceSet.Clear();
	}
}
