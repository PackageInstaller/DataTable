using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class UIContentResize : UIComponentBase, ILayoutSelfController, ILayoutController
{
	[NonSerialized]
	private RectTransform m_Rect;

	private DrivenRectTransformTracker m_Tracker;

	[SerializeField]
	protected float m_maxTextWidth;

	[SerializeField]
	protected float m_maxTextHeight;

	[SerializeField]
	protected float m_minTextWidth;

	[SerializeField]
	protected float m_minTextHeight;

	[SerializeField]
	public Vector2 extraOffset;

	private RectTransform rectTransform
	{
		get
		{
			if (m_Rect == null)
			{
				m_Rect = GetComponent<RectTransform>();
			}
			return m_Rect;
		}
	}

	public float maxTextWidth
	{
		get
		{
			return m_maxTextWidth;
		}
		set
		{
			if (m_maxTextWidth != value)
			{
				m_maxTextWidth = value;
				SetDirty();
			}
		}
	}

	public float maxTextHeight
	{
		get
		{
			return m_maxTextHeight;
		}
		set
		{
			if (m_maxTextHeight != value)
			{
				m_maxTextHeight = value;
				SetDirty();
			}
		}
	}

	public float minTextWidth
	{
		get
		{
			return m_minTextWidth;
		}
		set
		{
			if (m_minTextWidth != value)
			{
				m_minTextWidth = value;
				SetDirty();
			}
		}
	}

	public float minTextHeight
	{
		get
		{
			return m_minTextHeight;
		}
		set
		{
			if (m_minTextHeight != value)
			{
				m_minTextHeight = value;
				SetDirty();
			}
		}
	}

	protected UIContentResize()
	{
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

	private void resize()
	{
		m_Tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDeltaX);
		m_Tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDeltaY);
		float preferredSize = LayoutUtility.GetPreferredSize(m_Rect, 0);
		preferredSize = Mathf.Max(preferredSize, minTextWidth);
		if (maxTextWidth > 0f)
		{
			preferredSize = Mathf.Min(preferredSize, maxTextWidth);
		}
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredSize + extraOffset.x);
		float preferredSize2 = LayoutUtility.GetPreferredSize(m_Rect, 1);
		preferredSize2 = Mathf.Max(preferredSize2, minTextHeight);
		if (maxTextHeight > 0f)
		{
			preferredSize2 = Mathf.Min(preferredSize2, maxTextHeight);
		}
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredSize2 + extraOffset.y);
	}

	public virtual void SetLayoutHorizontal()
	{
		resize();
	}

	public virtual void SetLayoutVertical()
	{
		resize();
	}

	protected void SetDirty()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}
}
