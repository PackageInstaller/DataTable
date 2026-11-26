using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

[ExecuteAlways]
[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
[RequireComponent(typeof(LRendererGroupController))]
public sealed class LCanvasGroupRendererBridge : UIBehaviour
{
	[SerializeField]
	private LRendererGroupController m_TargetController;

	private readonly List<CanvasGroup> m_CanvasGroups = new List<CanvasGroup>();

	private readonly List<CanvasGroup> m_TempCanvasGroups = new List<CanvasGroup>();

	private bool m_CacheInitialized;

	private float m_LastInheritedAlpha = float.NaN;

	public LRendererGroupController TargetController
	{
		get
		{
			ResolveTargetController();
			return m_TargetController;
		}
		set
		{
			m_TargetController = value;
			ResolveTargetController();
			m_LastInheritedAlpha = float.NaN;
			ApplyInheritedAlpha(force: true);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		ResolveTargetController();
		RebuildCanvasGroupCache();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ResolveTargetController();
		RebuildCanvasGroupCache();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (m_TargetController != null)
		{
			m_TargetController.bridgedCanvasAlpha = 1f;
		}
		m_CacheInitialized = false;
		m_LastInheritedAlpha = float.NaN;
	}

	protected override void OnTransformParentChanged()
	{
		base.OnTransformParentChanged();
		RebuildCanvasGroupCache();
	}

	protected override void OnCanvasHierarchyChanged()
	{
		base.OnCanvasHierarchyChanged();
		RebuildCanvasGroupCache();
	}

	protected override void OnCanvasGroupChanged()
	{
		base.OnCanvasGroupChanged();
		if (!m_CacheInitialized)
		{
			RebuildCanvasGroupCache();
		}
		else
		{
			ApplyInheritedAlpha(force: false);
		}
	}

	public void RebuildCanvasGroupCache()
	{
		ResolveTargetController();
		m_CanvasGroups.Clear();
		Transform parent = transform.parent;
		while (parent != null)
		{
			m_TempCanvasGroups.Clear();
			parent.GetComponents(m_TempCanvasGroups);
			for (int i = 0; i < m_TempCanvasGroups.Count; i++)
			{
				CanvasGroup canvasGroup = m_TempCanvasGroups.get_Item(i);
				if (canvasGroup != null)
				{
					m_CanvasGroups.Add(canvasGroup);
				}
			}
			parent = parent.parent;
		}
		m_TempCanvasGroups.Clear();
		m_CacheInitialized = true;
		ApplyInheritedAlpha(force: true);
	}

	public void RefreshInheritedAlpha()
	{
		if (!m_CacheInitialized)
		{
			RebuildCanvasGroupCache();
		}
		else
		{
			ApplyInheritedAlpha(force: false);
		}
	}

	private void ResolveTargetController()
	{
		LRendererGroupController component = GetComponent<LRendererGroupController>();
		if (m_TargetController != component)
		{
			m_TargetController = component;
		}
	}

	private void ApplyInheritedAlpha(bool force)
	{
		ResolveTargetController();
		if (m_TargetController == null)
		{
			return;
		}
		float num = 1f;
		for (int i = 0; i < m_CanvasGroups.Count; i++)
		{
			CanvasGroup canvasGroup = m_CanvasGroups.get_Item(i);
			if (!(canvasGroup == null) && canvasGroup.isActiveAndEnabled)
			{
				num *= canvasGroup.alpha;
				if (canvasGroup.ignoreParentGroups)
				{
					break;
				}
			}
		}
		if (force || !Mathf.Approximately(num, m_LastInheritedAlpha))
		{
			m_LastInheritedAlpha = num;
			m_TargetController.bridgedCanvasAlpha = num;
			if (force)
			{
				m_TargetController.ApplyValues();
			}
		}
	}
}
