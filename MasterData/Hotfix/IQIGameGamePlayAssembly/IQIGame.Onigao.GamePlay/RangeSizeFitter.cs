using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

[AddComponentMenu("Layout/Range Size Fitter", 142)]
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class RangeSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
	public enum FitMode
	{
		Unconstrained,
		MinSize,
		PreferredSize
	}

	[SerializeField]
	private FitMode m_HorizontalFit;

	[SerializeField]
	[Min(0f)]
	private float m_MinWidth;

	[SerializeField]
	[Min(-1f)]
	[Tooltip("小于 0 表示不限制最大宽度。")]
	private float m_MaxWidth = -1f;

	[SerializeField]
	private FitMode m_VerticalFit = FitMode.PreferredSize;

	[SerializeField]
	[Min(0f)]
	private float m_MinHeight;

	[SerializeField]
	[Min(-1f)]
	[Tooltip("小于 0 表示不限制最大高度。")]
	private float m_MaxHeight = 500f;

	[NonSerialized]
	private RectTransform m_RectTransform;

	private DrivenRectTransformTracker m_Tracker;

	private bool m_RebuildPending;

	private static bool s_IsRebuilding;

	public FitMode horizontalFit
	{
		get
		{
			return m_HorizontalFit;
		}
		set
		{
			if (m_HorizontalFit != value)
			{
				m_HorizontalFit = value;
				SetDirty();
			}
		}
	}

	public FitMode verticalFit
	{
		get
		{
			return m_VerticalFit;
		}
		set
		{
			if (m_VerticalFit != value)
			{
				m_VerticalFit = value;
				SetDirty();
			}
		}
	}

	public float minWidth
	{
		get
		{
			return m_MinWidth;
		}
		set
		{
			m_MinWidth = Mathf.Max(0f, value);
			m_MaxWidth = NormalizeMaxSize(m_MaxWidth, m_MinWidth);
			SetDirty();
		}
	}

	public float maxWidth
	{
		get
		{
			return m_MaxWidth;
		}
		set
		{
			m_MaxWidth = NormalizeMaxSize(value, m_MinWidth);
			SetDirty();
		}
	}

	public float minHeight
	{
		get
		{
			return m_MinHeight;
		}
		set
		{
			m_MinHeight = Mathf.Max(0f, value);
			m_MaxHeight = NormalizeMaxSize(m_MaxHeight, m_MinHeight);
			SetDirty();
		}
	}

	public float maxHeight
	{
		get
		{
			return m_MaxHeight;
		}
		set
		{
			m_MaxHeight = NormalizeMaxSize(value, m_MinHeight);
			SetDirty();
		}
	}

	private RectTransform rectTransform
	{
		get
		{
			if (m_RectTransform == null)
			{
				m_RectTransform = transform as RectTransform;
			}
			return m_RectTransform;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		SetDirty();
	}

	protected override void OnDisable()
	{
		m_Tracker.Clear();
		LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		base.OnDisable();
	}

	protected override void OnRectTransformDimensionsChange()
	{
		SetDirty();
	}

	private void LateUpdate()
	{
		if (m_RebuildPending && !s_IsRebuilding && IsActive())
		{
			m_RebuildPending = false;
			RebuildLayout(rectTransform);
		}
	}

	public virtual void SetLayoutHorizontal()
	{
		m_Tracker.Clear();
		HandleSelfFittingAlongAxis(0);
	}

	public virtual void SetLayoutVertical()
	{
		HandleSelfFittingAlongAxis(1);
	}

	public void RefreshLayout()
	{
		RangeSizeFitter outermostRangeSizeFitter = GetOutermostRangeSizeFitter();
		outermostRangeSizeFitter.m_RebuildPending = false;
		RebuildLayout(outermostRangeSizeFitter.rectTransform);
	}

	private void HandleSelfFittingAlongAxis(int axis)
	{
		FitMode fitMode = ((axis == 0) ? m_HorizontalFit : m_VerticalFit);
		if (fitMode == FitMode.Unconstrained)
		{
			m_Tracker.Add(this, rectTransform, DrivenTransformProperties.None);
			return;
		}
		DrivenTransformProperties drivenProperties = ((axis == 0) ? DrivenTransformProperties.SizeDeltaX : DrivenTransformProperties.SizeDeltaY);
		m_Tracker.Add(this, rectTransform, drivenProperties);
		float size = ((fitMode == FitMode.MinSize) ? LayoutUtility.GetMinSize(rectTransform, axis) : LayoutUtility.GetPreferredSize(rectTransform, axis));
		float minSize = ((axis == 0) ? m_MinWidth : m_MinHeight);
		float maxSize = ((axis == 0) ? m_MaxWidth : m_MaxHeight);
		float num = ClampSize(size, minSize, maxSize);
		if (!Mathf.Approximately(rectTransform.rect.size.get_Item(axis), num))
		{
			rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis)axis, num);
		}
	}

	private void SetDirty()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			if (!s_IsRebuilding)
			{
				GetOutermostRangeSizeFitter().m_RebuildPending = true;
			}
		}
	}

	private RangeSizeFitter GetOutermostRangeSizeFitter()
	{
		RangeSizeFitter result = this;
		Transform parent = transform.parent;
		while (parent != null)
		{
			if (parent.TryGetComponent<RangeSizeFitter>(out var component) && component.IsActive())
			{
				result = component;
			}
			parent = parent.parent;
		}
		return result;
	}

	private static void RebuildLayout(RectTransform root)
	{
		if (root == null || s_IsRebuilding)
		{
			return;
		}
		s_IsRebuilding = true;
		try
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(root);
			LayoutRebuilder.ForceRebuildLayoutImmediate(root);
		}
		finally
		{
			s_IsRebuilding = false;
		}
	}

	private static float ClampSize(float size, float minSize, float maxSize)
	{
		float num = Mathf.Max(0f, minSize);
		if (maxSize < 0f)
		{
			return Mathf.Max(size, num);
		}
		return Mathf.Clamp(size, num, Mathf.Max(num, maxSize));
	}

	private static float NormalizeMaxSize(float maxSize, float minSize)
	{
		if (!(maxSize < 0f))
		{
			return Mathf.Max(Mathf.Max(0f, minSize), maxSize);
		}
		return -1f;
	}
}
