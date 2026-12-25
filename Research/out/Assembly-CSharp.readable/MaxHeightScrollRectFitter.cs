using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[AddComponentMenu("UI/Max Height Scroll Rect Fitter")]
[DisallowMultipleComponent]
[RequireComponent(typeof(ScrollRect))]
public class MaxHeightScrollRectFitter : UIBehaviour, ILayoutElement
{
	private const float ScrollableHeightTolerance = 0.01f;

	[SerializeField]
	private RectTransform m_content;

	[SerializeField]
	private float m_minHeight;

	[SerializeField]
	private float m_maxHeight = 600f;

	[SerializeField]
	private bool m_resetToTopWhenContentFits = true;

	private ScrollRect m_scrollRect;

	private float m_preferredHeight;

	private bool m_canScroll;

	private bool m_hasCalculated;

	private bool m_resetToTopPending;

	public float minWidth => -1f;

	public float preferredWidth => -1f;

	public float flexibleWidth => -1f;

	public float minHeight => Mathf.Max(0f, m_minHeight);

	public float preferredHeight => m_preferredHeight;

	public float flexibleHeight => -1f;

	public int layoutPriority => 2;

	protected override void Awake()
	{
		base.Awake();
		CacheComponents();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		CacheComponents();
		SetDirty();
	}

	protected override void OnDisable()
	{
		SetDirty();
		base.OnDisable();
	}

	public void CalculateLayoutInputHorizontal()
	{
	}

	public void CalculateLayoutInputVertical()
	{
		CacheComponents();
		RectTransform content = GetContent();
		if (content != null && content.gameObject.activeInHierarchy)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		}
		float num = ((content != null) ? LayoutUtility.GetPreferredHeight(content) : 0f);
		if (content != null && num < 0f)
		{
			num = content.rect.height;
		}
		float num2 = num + GetViewportHeightOffset();
		float num3 = Mathf.Max(minHeight, m_maxHeight);
		bool flag = num2 > num3 + 0.01f;
		m_preferredHeight = Mathf.Clamp(num2, minHeight, num3);
		if (m_scrollRect != null)
		{
			if (!flag)
			{
				m_scrollRect.StopMovement();
				if (m_resetToTopWhenContentFits && (!m_hasCalculated || m_canScroll))
				{
					m_resetToTopPending = true;
				}
			}
			m_scrollRect.vertical = flag;
		}
		m_canScroll = flag;
		m_hasCalculated = true;
	}

	public void RefreshLayout()
	{
		SetDirty();
	}

	private void LateUpdate()
	{
		if (m_resetToTopPending && !(m_scrollRect == null))
		{
			m_resetToTopPending = false;
			m_scrollRect.StopMovement();
			m_scrollRect.verticalNormalizedPosition = 1f;
		}
	}

	private void CacheComponents()
	{
		if (m_scrollRect == null)
		{
			m_scrollRect = GetComponent<ScrollRect>();
		}
	}

	private float GetViewportHeightOffset()
	{
		RectTransform rectTransform = transform as RectTransform;
		RectTransform rectTransform2 = ((m_scrollRect != null) ? m_scrollRect.viewport : null);
		if (rectTransform == null || rectTransform2 == null)
		{
			return 0f;
		}
		return Mathf.Max(0f, rectTransform.rect.height - rectTransform2.rect.height);
	}

	private RectTransform GetContent()
	{
		if (m_content != null)
		{
			return m_content;
		}
		if (!(m_scrollRect != null))
		{
			return null;
		}
		return m_scrollRect.content;
	}

	private void SetDirty()
	{
		if (IsActive())
		{
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform != null)
			{
				LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			}
		}
	}
}
