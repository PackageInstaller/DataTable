using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CSnap.Client;

[RequireComponent(typeof(RectTransform))]
public class UILoopScrollRect : UIComponentBase, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
{
	public enum MovementType
	{
		Unrestricted,
		Elastic,
		Clamped
	}

	public enum ScrollbarVisibility
	{
		Permanent,
		AutoHide,
		AutoHideAndExpandViewport
	}

	[Serializable]
	public class ScrollRectEvent : UnityEvent<Vector2>
	{
	}

	[Tooltip("Threshold for preloading")]
	public float threshold = 100f;

	[Tooltip("Reverse direction for dragging")]
	public bool reverseDirection;

	[Tooltip("Rubber scale for outside")]
	public float rubberScale = 1f;

	[Tooltip("OnlyAdd, No Loop")]
	public bool addMode;

	public UIList uilist;

	public int itemTypeStart;

	public int itemTypeEnd;

	[SerializeField]
	private RectTransform m_Content;

	[SerializeField]
	private MovementType m_MovementType = MovementType.Elastic;

	[SerializeField]
	private float m_Elasticity = 0.1f;

	[SerializeField]
	private bool m_Inertia = true;

	[SerializeField]
	private float m_DecelerationRate = 0.135f;

	[SerializeField]
	private float m_ScrollSensitivity = 1f;

	[SerializeField]
	private RectTransform m_Viewport;

	[SerializeField]
	private Scrollbar m_HorizontalScrollbar;

	[SerializeField]
	private Scrollbar m_VerticalScrollbar;

	[SerializeField]
	private ScrollbarVisibility m_HorizontalScrollbarVisibility;

	[SerializeField]
	private ScrollbarVisibility m_VerticalScrollbarVisibility;

	[SerializeField]
	private float m_HorizontalScrollbarSpacing;

	[SerializeField]
	private float m_VerticalScrollbarSpacing;

	[SerializeField]
	private ScrollRectEvent m_OnValueChanged = new ScrollRectEvent();

	private Vector2 m_PointerStartLocalCursor = Vector2.zero;

	private Vector2 m_ContentStartPosition = Vector2.zero;

	private RectTransform m_ViewRect;

	private Bounds m_ContentBounds;

	private Bounds m_ViewBounds;

	private Vector2 m_Velocity;

	private bool m_Dragging;

	private Vector2 m_PrevPosition = Vector2.zero;

	private Bounds m_PrevContentBounds;

	private Bounds m_PrevViewBounds;

	[NonSerialized]
	private bool m_HasRebuiltLayout;

	private bool m_HSliderExpand;

	private bool m_VSliderExpand;

	private float m_HSliderHeight;

	private float m_VSliderWidth;

	[NonSerialized]
	private RectTransform m_Rect;

	private RectTransform m_HorizontalScrollbarRect;

	private RectTransform m_VerticalScrollbarRect;

	private DrivenRectTransformTracker m_Tracker;

	private bool m_rebuild;

	private readonly Vector3[] m_Corners = new Vector3[4];

	public int totalCount
	{
		get
		{
			if (uilist != null)
			{
				return uilist.LoopModeCount;
			}
			return 0;
		}
	}

	protected int directionSign
	{
		get
		{
			if (uilist.arrangement == UIList.Arrangement.Horizontal || uilist.arrangement == UIList.Arrangement.HorizontalAutoCellSize)
			{
				return 1;
			}
			return -1;
		}
	}

	protected int contentConstraintCount => Mathf.Max(uilist.maxPerLine, 1);

	public RectTransform content
	{
		get
		{
			return m_Content;
		}
		set
		{
			m_Content = value;
		}
	}

	public bool horizontal => uilist.horizontalScroll;

	public bool vertical => uilist.verticalScroll;

	public MovementType movementType
	{
		get
		{
			return m_MovementType;
		}
		set
		{
			m_MovementType = value;
		}
	}

	public float elasticity
	{
		get
		{
			return m_Elasticity;
		}
		set
		{
			m_Elasticity = value;
		}
	}

	public bool inertia
	{
		get
		{
			return m_Inertia;
		}
		set
		{
			m_Inertia = value;
		}
	}

	public float decelerationRate
	{
		get
		{
			return m_DecelerationRate;
		}
		set
		{
			m_DecelerationRate = value;
		}
	}

	public float scrollSensitivity
	{
		get
		{
			return m_ScrollSensitivity;
		}
		set
		{
			m_ScrollSensitivity = value;
		}
	}

	public RectTransform viewport
	{
		get
		{
			return m_Viewport;
		}
		set
		{
			m_Viewport = value;
			SetDirtyCaching();
		}
	}

	public Scrollbar horizontalScrollbar
	{
		get
		{
			return m_HorizontalScrollbar;
		}
		set
		{
			if ((bool)m_HorizontalScrollbar)
			{
				m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
			}
			m_HorizontalScrollbar = value;
			if ((bool)m_HorizontalScrollbar)
			{
				m_HorizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
			}
			SetDirtyCaching();
		}
	}

	public Scrollbar verticalScrollbar
	{
		get
		{
			return m_VerticalScrollbar;
		}
		set
		{
			if ((bool)m_VerticalScrollbar)
			{
				m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
			}
			m_VerticalScrollbar = value;
			if ((bool)m_VerticalScrollbar)
			{
				m_VerticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
			}
			SetDirtyCaching();
		}
	}

	public ScrollbarVisibility horizontalScrollbarVisibility
	{
		get
		{
			return m_HorizontalScrollbarVisibility;
		}
		set
		{
			m_HorizontalScrollbarVisibility = value;
			SetDirtyCaching();
		}
	}

	public ScrollbarVisibility verticalScrollbarVisibility
	{
		get
		{
			return m_VerticalScrollbarVisibility;
		}
		set
		{
			m_VerticalScrollbarVisibility = value;
			SetDirtyCaching();
		}
	}

	public float horizontalScrollbarSpacing
	{
		get
		{
			return m_HorizontalScrollbarSpacing;
		}
		set
		{
			m_HorizontalScrollbarSpacing = value;
			SetDirty();
		}
	}

	public float verticalScrollbarSpacing
	{
		get
		{
			return m_VerticalScrollbarSpacing;
		}
		set
		{
			m_VerticalScrollbarSpacing = value;
			SetDirty();
		}
	}

	public ScrollRectEvent onValueChanged
	{
		get
		{
			return m_OnValueChanged;
		}
		set
		{
			m_OnValueChanged = value;
		}
	}

	protected RectTransform viewRect
	{
		get
		{
			if (m_ViewRect == null)
			{
				m_ViewRect = m_Viewport;
			}
			if (m_ViewRect == null)
			{
				m_ViewRect = (RectTransform)transform;
			}
			return m_ViewRect;
		}
	}

	public Vector2 velocity
	{
		get
		{
			return m_Velocity;
		}
		set
		{
			m_Velocity = value;
		}
	}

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

	public Vector2 normalizedPosition
	{
		get
		{
			return new Vector2(horizontalNormalizedPosition, verticalNormalizedPosition);
		}
		set
		{
			SetNormalizedPosition(value.x, 0);
			SetNormalizedPosition(value.y, 1);
		}
	}

	public float horizontalNormalizedPosition
	{
		get
		{
			if (totalCount > 0 && itemTypeEnd > itemTypeStart)
			{
				float num = m_ContentBounds.size.x / (float)(itemTypeEnd - itemTypeStart);
				float num2 = num * (float)totalCount;
				float num3 = m_ContentBounds.min.x - num * (float)itemTypeStart;
				if (num2 <= m_ViewBounds.size.x)
				{
					return (m_ViewBounds.min.x > num3) ? 1 : 0;
				}
				return (m_ViewBounds.min.x - num3) / (num2 - m_ViewBounds.size.x);
			}
			return 0.5f;
		}
		set
		{
			SetNormalizedPosition(value, 0);
		}
	}

	public float verticalNormalizedPosition
	{
		get
		{
			if (totalCount > 0 && itemTypeEnd > itemTypeStart)
			{
				float num = m_ContentBounds.size.y / (float)(itemTypeEnd - itemTypeStart);
				float num2 = num * (float)totalCount;
				float num3 = m_ContentBounds.max.y + num * (float)itemTypeStart;
				if (num2 <= m_ViewBounds.size.y)
				{
					return (num3 > m_ViewBounds.max.y) ? 1 : 0;
				}
				return (num3 - m_ViewBounds.max.y) / (num2 - m_ViewBounds.size.y);
			}
			return 0.5f;
		}
		set
		{
			SetNormalizedPosition(value, 1);
		}
	}

	private bool hScrollingNeeded
	{
		get
		{
			if (Application.isPlaying)
			{
				return m_ContentBounds.size.x > m_ViewBounds.size.x + 0.01f;
			}
			return true;
		}
	}

	private bool vScrollingNeeded
	{
		get
		{
			if (Application.isPlaying)
			{
				return m_ContentBounds.size.y > m_ViewBounds.size.y + 0.01f;
			}
			return true;
		}
	}

	public virtual float minWidth => -1f;

	public virtual float preferredWidth => -1f;

	public virtual float flexibleWidth { get; private set; }

	public virtual float minHeight => -1f;

	public virtual float preferredHeight => -1f;

	public virtual float flexibleHeight => -1f;

	public virtual int layoutPriority => -1;

	protected virtual float GetSize(RectTransform item)
	{
		float result = 0f;
		if (uilist.arrangement == UIList.Arrangement.Horizontal)
		{
			result = (float)uilist.SpaceHeight + uilist.cellHeight;
		}
		else if (uilist.arrangement == UIList.Arrangement.HorizontalAutoCellSize)
		{
			if (item == null)
			{
				return (float)uilist.SpaceHeight + uilist.cellHeight;
			}
			result = ((!uilist.RepositionWithLayoutElement || item.GetComponent<ILayoutElement>() == null) ? item.sizeDelta.y : LayoutUtility.GetPreferredHeight(item));
		}
		else if (uilist.arrangement == UIList.Arrangement.Vertical)
		{
			result = (float)uilist.SpaceWidth + uilist.cellWidth;
		}
		else if (uilist.arrangement == UIList.Arrangement.VerticalAutoCellSize)
		{
			if (item == null)
			{
				return (float)uilist.SpaceWidth + uilist.cellWidth;
			}
			result = ((!uilist.RepositionWithLayoutElement || item.GetComponent<ILayoutElement>() == null) ? item.sizeDelta.x : LayoutUtility.GetPreferredWidth(item));
		}
		return result;
	}

	protected virtual Vector2 GetVector(float value)
	{
		if (uilist.arrangement == UIList.Arrangement.Vertical || uilist.arrangement == UIList.Arrangement.VerticalAutoCellSize)
		{
			return new Vector2(0f - value, 0f);
		}
		if (uilist.arrangement == UIList.Arrangement.Horizontal || uilist.arrangement == UIList.Arrangement.HorizontalAutoCellSize)
		{
			return new Vector2(0f, value);
		}
		return new Vector2(0f, 0f);
	}

	protected virtual bool UpdateItems(Bounds viewBounds, Bounds contentBounds)
	{
		bool result = false;
		if (uilist.arrangement == UIList.Arrangement.Horizontal || uilist.arrangement == UIList.Arrangement.HorizontalAutoCellSize)
		{
			if (viewBounds.min.y < contentBounds.min.y + 1f)
			{
				float num = NewItemAtEnd();
				if (num > 0f)
				{
					if (threshold < num)
					{
						threshold = num * 1.1f;
					}
					result = true;
				}
			}
			else if (viewBounds.min.y > contentBounds.min.y + threshold && !addMode && DeleteItemAtEnd() > 0f)
			{
				result = true;
			}
			if (viewBounds.max.y > contentBounds.max.y - 1f)
			{
				float num2 = NewItemAtStart();
				if (num2 > 0f)
				{
					if (threshold < num2)
					{
						threshold = num2 * 1.1f;
					}
					result = true;
				}
			}
			else if (viewBounds.max.y < contentBounds.max.y - threshold && !addMode && DeleteItemAtStart() > 0f)
			{
				result = true;
			}
		}
		else if (uilist.arrangement == UIList.Arrangement.Vertical || uilist.arrangement == UIList.Arrangement.VerticalAutoCellSize)
		{
			if (viewBounds.max.x > contentBounds.max.x)
			{
				float num3 = NewItemAtEnd();
				if (num3 > 0f)
				{
					if (threshold < num3)
					{
						threshold = num3 * 1.1f;
					}
					result = true;
				}
			}
			else if (viewBounds.max.x < contentBounds.max.x - threshold && DeleteItemAtEnd() > 0f)
			{
				result = true;
			}
			if (viewBounds.min.x < contentBounds.min.x)
			{
				float num4 = NewItemAtStart();
				if (num4 > 0f)
				{
					if (threshold < num4)
					{
						threshold = num4 * 1.1f;
					}
					result = true;
				}
			}
			else if (viewBounds.min.x > contentBounds.min.x + threshold && DeleteItemAtStart() > 0f)
			{
				result = true;
			}
		}
		return result;
	}

	protected UILoopScrollRect()
	{
		flexibleWidth = -1f;
	}

	protected float NewItemAtStart()
	{
		if (m_rebuild || (totalCount >= 0 && itemTypeStart - contentConstraintCount < 0))
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			itemTypeStart--;
			if (itemTypeStart >= totalCount)
			{
				continue;
			}
			RectTransform rectTransform = uilist.AddListItemFront().transform as RectTransform;
			if (uilist.onLoopSetData != null)
			{
				try
				{
					uilist.onLoopSetData(rectTransform.gameObject, itemTypeStart);
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
				}
			}
			uilist.Reposition();
			num = Mathf.Max(GetSize(rectTransform), num);
		}
		if (!reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition += vector;
			m_PrevPosition += vector;
			m_ContentStartPosition += vector;
		}
		return num;
	}

	protected float DeleteItemAtStart()
	{
		if (m_rebuild || (totalCount >= 0 && itemTypeEnd >= totalCount - 1) || uilist.GetItemCount() == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			RectTransform item = uilist.GetItemByIndex(0).transform as RectTransform;
			num = Mathf.Max(GetSize(item), num);
			uilist.IdleItemByIndex(0);
			uilist.Reposition();
			itemTypeStart++;
			if (uilist.GetItemCount() == 0)
			{
				break;
			}
		}
		if (!reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition -= vector;
			m_PrevPosition -= vector;
			m_ContentStartPosition -= vector;
		}
		return num;
	}

	protected float NewItemAtEnd()
	{
		if (m_rebuild || (totalCount >= 0 && itemTypeEnd >= totalCount))
		{
			return 0f;
		}
		float num = 0f;
		int num2 = contentConstraintCount - uilist.GetItemCount() % contentConstraintCount;
		for (int i = 0; i < num2; i++)
		{
			RectTransform rectTransform = uilist.AddListItem().transform as RectTransform;
			if (uilist.onLoopSetData != null)
			{
				try
				{
					uilist.onLoopSetData(rectTransform.gameObject, itemTypeEnd);
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
				}
			}
			uilist.Reposition();
			num = Mathf.Max(GetSize(rectTransform), num);
			itemTypeEnd++;
			if (totalCount >= 0 && itemTypeEnd >= totalCount)
			{
				break;
			}
		}
		if (reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition -= vector;
			m_PrevPosition -= vector;
			m_ContentStartPosition -= vector;
		}
		return num;
	}

	protected float DeleteItemAtEnd()
	{
		if (m_rebuild || (totalCount >= 0 && itemTypeStart < contentConstraintCount) || uilist.GetItemCount() == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			RectTransform item = uilist.GetItemByIndex(uilist.GetItemCount() - 1).transform as RectTransform;
			num = Mathf.Max(GetSize(item), num);
			uilist.IdleItemByIndex(uilist.GetItemCount() - 1);
			uilist.Reposition();
			itemTypeEnd--;
			if (itemTypeEnd % contentConstraintCount == 0 || uilist.GetItemCount() == 0)
			{
				break;
			}
		}
		if (reverseDirection)
		{
			Vector2 vector = GetVector(num);
			content.anchoredPosition += vector;
			m_PrevPosition += vector;
			m_ContentStartPosition += vector;
		}
		return num;
	}

	public virtual void Rebuild(CanvasUpdate executing)
	{
		m_rebuild = true;
		if (executing == CanvasUpdate.Prelayout)
		{
			UpdateCachedData();
		}
		if (executing == CanvasUpdate.PostLayout)
		{
			UpdateBounds(updateItems: false);
			UpdateScrollbars(Vector2.zero);
			UpdatePrevData();
			m_HasRebuiltLayout = true;
		}
		m_rebuild = false;
	}

	public virtual void LayoutComplete()
	{
	}

	public virtual void GraphicUpdateComplete()
	{
	}

	private void UpdateCachedData()
	{
		Transform transform = base.transform;
		m_HorizontalScrollbarRect = ((m_HorizontalScrollbar == null) ? null : (m_HorizontalScrollbar.transform as RectTransform));
		m_VerticalScrollbarRect = ((m_VerticalScrollbar == null) ? null : (m_VerticalScrollbar.transform as RectTransform));
		bool flag = viewRect.parent == transform;
		bool flag2 = !m_HorizontalScrollbarRect || m_HorizontalScrollbarRect.parent == transform;
		bool flag3 = !m_VerticalScrollbarRect || m_VerticalScrollbarRect.parent == transform;
		bool flag4 = flag & flag2 & flag3;
		m_HSliderExpand = flag4 && (bool)m_HorizontalScrollbarRect && horizontalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
		m_VSliderExpand = flag4 && (bool)m_VerticalScrollbarRect && verticalScrollbarVisibility == ScrollbarVisibility.AutoHideAndExpandViewport;
		m_HSliderHeight = ((m_HorizontalScrollbarRect == null) ? 0f : m_HorizontalScrollbarRect.rect.height);
		m_VSliderWidth = ((m_VerticalScrollbarRect == null) ? 0f : m_VerticalScrollbarRect.rect.width);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if ((bool)m_HorizontalScrollbar)
		{
			m_HorizontalScrollbar.onValueChanged.AddListener(SetHorizontalNormalizedPosition);
		}
		if ((bool)m_VerticalScrollbar)
		{
			m_VerticalScrollbar.onValueChanged.AddListener(SetVerticalNormalizedPosition);
		}
		CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
	}

	protected override void OnDisable()
	{
		CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
		if ((bool)m_HorizontalScrollbar)
		{
			m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
		}
		if ((bool)m_VerticalScrollbar)
		{
			m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
		}
		m_HasRebuiltLayout = false;
		m_Tracker.Clear();
		m_Velocity = Vector2.zero;
		LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		base.OnDisable();
	}

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return m_Content != null;
		}
		return false;
	}

	private void EnsureLayoutHasRebuilt()
	{
		if (!m_HasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
		{
			Canvas.ForceUpdateCanvases();
		}
	}

	public virtual void StopMovement()
	{
		m_Velocity = Vector2.zero;
	}

	public virtual void OnScroll(PointerEventData data)
	{
		if (!IsActive())
		{
			return;
		}
		EnsureLayoutHasRebuilt();
		UpdateBounds();
		Vector2 scrollDelta = data.scrollDelta;
		scrollDelta.y *= -1f;
		if (vertical && !horizontal)
		{
			if (Mathf.Abs(scrollDelta.x) > Mathf.Abs(scrollDelta.y))
			{
				scrollDelta.y = scrollDelta.x;
			}
			scrollDelta.x = 0f;
		}
		if (horizontal && !vertical)
		{
			if (Mathf.Abs(scrollDelta.y) > Mathf.Abs(scrollDelta.x))
			{
				scrollDelta.x = scrollDelta.y;
			}
			scrollDelta.y = 0f;
		}
		Vector2 anchoredPosition = m_Content.anchoredPosition;
		anchoredPosition += scrollDelta * m_ScrollSensitivity;
		if (m_MovementType == MovementType.Clamped)
		{
			anchoredPosition += CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
		}
		SetContentAnchoredPosition(anchoredPosition);
		UpdateBounds();
	}

	public virtual void OnInitializePotentialDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			m_Velocity = Vector2.zero;
		}
	}

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && IsActive())
		{
			UpdateBounds();
			m_PointerStartLocalCursor = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out m_PointerStartLocalCursor);
			m_ContentStartPosition = m_Content.anchoredPosition;
			m_Dragging = true;
		}
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			m_Dragging = false;
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left || !IsActive() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out var localPoint))
		{
			return;
		}
		UpdateBounds();
		Vector2 vector = localPoint - m_PointerStartLocalCursor;
		Vector2 vector2 = m_ContentStartPosition + vector;
		Vector2 vector3 = CalculateOffset(vector2 - m_Content.anchoredPosition);
		vector2 += vector3;
		if (m_MovementType == MovementType.Elastic)
		{
			if (vector3.x != 0f)
			{
				vector2.x -= RubberDelta(vector3.x, m_ViewBounds.size.x) * rubberScale;
			}
			if (vector3.y != 0f)
			{
				vector2.y -= RubberDelta(vector3.y, m_ViewBounds.size.y) * rubberScale;
			}
		}
		SetContentAnchoredPosition(vector2);
	}

	protected virtual void SetContentAnchoredPosition(Vector2 position)
	{
		if (!horizontal)
		{
			position.x = m_Content.anchoredPosition.x;
		}
		if (!vertical)
		{
			position.y = m_Content.anchoredPosition.y;
		}
		if (position != m_Content.anchoredPosition)
		{
			m_Content.anchoredPosition = position;
			UpdateBounds();
		}
	}

	protected virtual void LateUpdate()
	{
		if (!m_Content)
		{
			return;
		}
		EnsureLayoutHasRebuilt();
		UpdateScrollbarVisibility();
		UpdateBounds();
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		Vector2 vector = CalculateOffset(Vector2.zero);
		if (!m_Dragging && (vector != Vector2.zero || m_Velocity != Vector2.zero))
		{
			Vector2 anchoredPosition = m_Content.anchoredPosition;
			for (int i = 0; i < 2; i++)
			{
				if (m_MovementType == MovementType.Elastic && vector.get_Item(i) != 0f)
				{
					float currentVelocity = m_Velocity.get_Item(i);
					anchoredPosition.set_Item(i, Mathf.SmoothDamp(m_Content.anchoredPosition.get_Item(i), m_Content.anchoredPosition.get_Item(i) + vector.get_Item(i), ref currentVelocity, m_Elasticity, float.PositiveInfinity, unscaledDeltaTime));
					m_Velocity.set_Item(i, currentVelocity);
				}
				else if (m_Inertia)
				{
					m_Velocity.get_Item(i) *= Mathf.Pow(m_DecelerationRate, unscaledDeltaTime);
					if (Mathf.Abs(m_Velocity.get_Item(i)) < 1f)
					{
						m_Velocity.set_Item(i, 0f);
					}
					anchoredPosition.get_Item(i) += m_Velocity.get_Item(i) * unscaledDeltaTime;
				}
				else
				{
					m_Velocity.set_Item(i, 0f);
				}
			}
			if (m_Velocity != Vector2.zero)
			{
				if (m_MovementType == MovementType.Clamped)
				{
					vector = CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
					anchoredPosition += vector;
				}
				SetContentAnchoredPosition(anchoredPosition);
			}
		}
		if (m_Dragging && m_Inertia)
		{
			Vector3 b = (m_Content.anchoredPosition - m_PrevPosition) / unscaledDeltaTime;
			m_Velocity = Vector3.Lerp(m_Velocity, b, unscaledDeltaTime * 10f);
		}
		if (m_ViewBounds != m_PrevViewBounds || m_ContentBounds != m_PrevContentBounds || m_Content.anchoredPosition != m_PrevPosition)
		{
			UpdateScrollbars(vector);
			m_OnValueChanged.Invoke(normalizedPosition);
			UpdatePrevData();
		}
	}

	private void UpdatePrevData()
	{
		if (m_Content == null)
		{
			m_PrevPosition = Vector2.zero;
		}
		else
		{
			m_PrevPosition = m_Content.anchoredPosition;
		}
		m_PrevViewBounds = m_ViewBounds;
		m_PrevContentBounds = m_ContentBounds;
	}

	private void UpdateScrollbars(Vector2 offset)
	{
		if ((bool)m_HorizontalScrollbar)
		{
			if (m_ContentBounds.size.x > 0f && totalCount > 0)
			{
				m_HorizontalScrollbar.size = Mathf.Clamp01((m_ViewBounds.size.x - Mathf.Abs(offset.x)) / m_ContentBounds.size.x * (float)(itemTypeEnd - itemTypeStart) / (float)totalCount);
			}
			else
			{
				m_HorizontalScrollbar.size = 1f;
			}
			m_HorizontalScrollbar.value = horizontalNormalizedPosition;
		}
		if ((bool)m_VerticalScrollbar)
		{
			if (m_ContentBounds.size.y > 0f && totalCount > 0)
			{
				m_VerticalScrollbar.size = Mathf.Clamp01((m_ViewBounds.size.y - Mathf.Abs(offset.y)) / m_ContentBounds.size.y * (float)(itemTypeEnd - itemTypeStart) / (float)totalCount);
			}
			else
			{
				m_VerticalScrollbar.size = 1f;
			}
			m_VerticalScrollbar.value = verticalNormalizedPosition;
		}
	}

	private void SetHorizontalNormalizedPosition(float value)
	{
		SetNormalizedPosition(value, 0);
	}

	private void SetVerticalNormalizedPosition(float value)
	{
		SetNormalizedPosition(value, 1);
	}

	private void SetNormalizedPosition(float value, int axis)
	{
		if (totalCount > 0 && itemTypeEnd > itemTypeStart)
		{
			EnsureLayoutHasRebuilt();
			UpdateBounds();
			Vector3 localPosition = m_Content.localPosition;
			float num = localPosition.get_Item(axis);
			switch (axis)
			{
			case 0:
			{
				float num5 = m_ContentBounds.size.x / (float)(itemTypeEnd - itemTypeStart);
				float num6 = num5 * (float)totalCount;
				float num7 = m_ContentBounds.min.x - num5 * (float)itemTypeStart;
				num += m_ViewBounds.min.x - value * (num6 - m_ViewBounds.size.get_Item(axis)) - num7;
				break;
			}
			case 1:
			{
				float num2 = m_ContentBounds.size.y / (float)(itemTypeEnd - itemTypeStart);
				float num3 = num2 * (float)totalCount;
				float num4 = m_ContentBounds.max.y + num2 * (float)itemTypeStart;
				num -= num4 - value * (num3 - m_ViewBounds.size.y) - m_ViewBounds.max.y;
				break;
			}
			}
			if (Mathf.Abs(localPosition.get_Item(axis) - num) > 0.01f)
			{
				localPosition.set_Item(axis, num);
				m_Content.localPosition = localPosition;
				m_Velocity.set_Item(axis, 0f);
				UpdateBounds();
			}
		}
	}

	private static float RubberDelta(float overStretching, float viewSize)
	{
		return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
	}

	protected override void OnRectTransformDimensionsChange()
	{
		SetDirty();
	}

	public virtual void CalculateLayoutInputHorizontal()
	{
	}

	public virtual void CalculateLayoutInputVertical()
	{
	}

	public virtual void SetLayoutHorizontal()
	{
		m_Tracker.Clear();
		if (m_HSliderExpand || m_VSliderExpand)
		{
			m_Tracker.Add(this, viewRect, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta);
			viewRect.anchorMin = Vector2.zero;
			viewRect.anchorMax = Vector2.one;
			viewRect.sizeDelta = Vector2.zero;
			viewRect.anchoredPosition = Vector2.zero;
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
			m_ContentBounds = GetBounds();
		}
		if (m_VSliderExpand && vScrollingNeeded)
		{
			viewRect.sizeDelta = new Vector2(0f - (m_VSliderWidth + m_VerticalScrollbarSpacing), viewRect.sizeDelta.y);
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
			m_ContentBounds = GetBounds();
		}
		if (m_HSliderExpand && hScrollingNeeded)
		{
			viewRect.sizeDelta = new Vector2(viewRect.sizeDelta.x, 0f - (m_HSliderHeight + m_HorizontalScrollbarSpacing));
			m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
			m_ContentBounds = GetBounds();
		}
		if (m_VSliderExpand && vScrollingNeeded && viewRect.sizeDelta.x == 0f && viewRect.sizeDelta.y < 0f)
		{
			viewRect.sizeDelta = new Vector2(0f - (m_VSliderWidth + m_VerticalScrollbarSpacing), viewRect.sizeDelta.y);
		}
	}

	public virtual void SetLayoutVertical()
	{
		UpdateScrollbarLayout();
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		m_ContentBounds = GetBounds();
	}

	private void UpdateScrollbarVisibility()
	{
		if ((bool)m_VerticalScrollbar && m_VerticalScrollbarVisibility != ScrollbarVisibility.Permanent && m_VerticalScrollbar.gameObject.activeSelf != vScrollingNeeded)
		{
			m_VerticalScrollbar.gameObject.SetActive(vScrollingNeeded);
		}
		if ((bool)m_HorizontalScrollbar && m_HorizontalScrollbarVisibility != ScrollbarVisibility.Permanent && m_HorizontalScrollbar.gameObject.activeSelf != hScrollingNeeded)
		{
			m_HorizontalScrollbar.gameObject.SetActive(hScrollingNeeded);
		}
	}

	private void UpdateScrollbarLayout()
	{
		if (m_VSliderExpand && (bool)m_HorizontalScrollbar)
		{
			m_Tracker.Add(this, m_HorizontalScrollbarRect, DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.AnchorMinX | DrivenTransformProperties.AnchorMaxX | DrivenTransformProperties.SizeDeltaX);
			m_HorizontalScrollbarRect.anchorMin = new Vector2(0f, m_HorizontalScrollbarRect.anchorMin.y);
			m_HorizontalScrollbarRect.anchorMax = new Vector2(1f, m_HorizontalScrollbarRect.anchorMax.y);
			m_HorizontalScrollbarRect.anchoredPosition = new Vector2(0f, m_HorizontalScrollbarRect.anchoredPosition.y);
			if (vScrollingNeeded)
			{
				m_HorizontalScrollbarRect.sizeDelta = new Vector2(0f - (m_VSliderWidth + m_VerticalScrollbarSpacing), m_HorizontalScrollbarRect.sizeDelta.y);
			}
			else
			{
				m_HorizontalScrollbarRect.sizeDelta = new Vector2(0f, m_HorizontalScrollbarRect.sizeDelta.y);
			}
		}
		if (m_HSliderExpand && (bool)m_VerticalScrollbar)
		{
			m_Tracker.Add(this, m_VerticalScrollbarRect, DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.AnchorMinY | DrivenTransformProperties.AnchorMaxY | DrivenTransformProperties.SizeDeltaY);
			m_VerticalScrollbarRect.anchorMin = new Vector2(m_VerticalScrollbarRect.anchorMin.x, 0f);
			m_VerticalScrollbarRect.anchorMax = new Vector2(m_VerticalScrollbarRect.anchorMax.x, 1f);
			m_VerticalScrollbarRect.anchoredPosition = new Vector2(m_VerticalScrollbarRect.anchoredPosition.x, 0f);
			if (hScrollingNeeded)
			{
				m_VerticalScrollbarRect.sizeDelta = new Vector2(m_VerticalScrollbarRect.sizeDelta.x, 0f - (m_HSliderHeight + m_HorizontalScrollbarSpacing));
			}
			else
			{
				m_VerticalScrollbarRect.sizeDelta = new Vector2(m_VerticalScrollbarRect.sizeDelta.x, 0f);
			}
		}
	}

	private void UpdateBounds(bool updateItems = true)
	{
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		m_ContentBounds = GetBounds();
		if (!(m_Content == null))
		{
			if ((Application.isPlaying & updateItems) && UpdateItems(m_ViewBounds, m_ContentBounds))
			{
				Canvas.ForceUpdateCanvases();
				m_ContentBounds = GetBounds();
			}
			Vector3 size = m_ContentBounds.size;
			Vector3 center = m_ContentBounds.center;
			Vector3 vector = m_ViewBounds.size - size;
			if (vector.x > 0f)
			{
				center.x -= vector.x * (m_Content.pivot.x - 0.5f);
				size.x = m_ViewBounds.size.x;
			}
			if (vector.y > 0f)
			{
				center.y -= vector.y * (m_Content.pivot.y - 0.5f);
				size.y = m_ViewBounds.size.y;
			}
			m_ContentBounds.size = size;
			m_ContentBounds.center = center;
		}
	}

	private Bounds GetBounds()
	{
		if (m_Content == null)
		{
			return default;
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = viewRect.worldToLocalMatrix;
		m_Content.GetWorldCorners(m_Corners);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(m_Corners[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds result = new Bounds(vector, Vector3.zero);
		result.Encapsulate(vector2);
		return result;
	}

	private Vector2 CalculateOffset(Vector2 delta)
	{
		Vector2 zero = Vector2.zero;
		if (m_MovementType == MovementType.Unrestricted)
		{
			return zero;
		}
		Vector2 vector = m_ContentBounds.min;
		Vector2 vector2 = m_ContentBounds.max;
		if (horizontal)
		{
			vector.x += delta.x;
			vector2.x += delta.x;
			if (vector.x > m_ViewBounds.min.x)
			{
				zero.x = m_ViewBounds.min.x - vector.x;
			}
			else if (vector2.x < m_ViewBounds.max.x)
			{
				zero.x = m_ViewBounds.max.x - vector2.x;
			}
		}
		if (vertical)
		{
			vector.y += delta.y;
			vector2.y += delta.y;
			if (vector2.y < m_ViewBounds.max.y)
			{
				zero.y = m_ViewBounds.max.y - vector2.y;
			}
			else if (vector.y > m_ViewBounds.min.y)
			{
				zero.y = m_ViewBounds.min.y - vector.y;
			}
		}
		return zero;
	}

	protected void SetDirty()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}

	protected void SetDirtyCaching()
	{
		if (IsActive())
		{
			CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}

	public void ClearCells()
	{
		if (Application.isPlaying)
		{
			itemTypeStart = 0;
			itemTypeEnd = 0;
		}
	}

	public void RefreshCells()
	{
		if (!Application.isPlaying || !isActiveAndEnabled)
		{
			return;
		}
		itemTypeEnd = itemTypeStart;
		for (int i = 0; i < uilist.GetItemCount(); i++)
		{
			if (itemTypeEnd < totalCount)
			{
				if (uilist.onLoopSetData != null)
				{
					uilist.onLoopSetData(uilist.GetItemByIndex(i), itemTypeEnd);
				}
				itemTypeEnd++;
			}
			else
			{
				uilist.IdleItemByIndex(i);
				i--;
			}
		}
		if (contentConstraintCount <= 0)
		{
			return;
		}
		int num = Mathf.CeilToInt((float)(itemTypeEnd - itemTypeStart) / (float)contentConstraintCount) * contentConstraintCount;
		int j = itemTypeEnd;
		for (int num2 = Mathf.Min(itemTypeStart + num, totalCount); j < num2; j++)
		{
			if (uilist.onLoopSetData != null)
			{
				uilist.onLoopSetData(uilist.AddListItem(), itemTypeEnd);
			}
			itemTypeEnd++;
		}
	}

	public int RefillCells(int startIdx = 0)
	{
		int result = 0;
		if (Application.isPlaying)
		{
			StopMovement();
			startIdx = Mathf.Min(startIdx, totalCount - 1);
			itemTypeStart = (reverseDirection ? (totalCount - startIdx) : startIdx);
			int b = (int)((float)itemTypeStart / (float)contentConstraintCount);
			int num = (int)Mathf.Ceil((float)totalCount / (float)contentConstraintCount);
			int num2 = 0;
			if (vertical)
			{
				num2 = (int)Mathf.Ceil(viewport.rect.height / GetSize(null));
			}
			else if (horizontal)
			{
				num2 = (int)Mathf.Ceil(viewport.rect.width / GetSize(null));
			}
			b = Mathf.Max(Mathf.Min(num - num2, b), 0);
			itemTypeStart = b * contentConstraintCount;
			itemTypeEnd = itemTypeStart;
			result = Mathf.Max(0, startIdx - itemTypeStart);
			for (int i = 0; i < uilist.GetItemCount(); i++)
			{
				if (totalCount >= 0 && itemTypeEnd >= totalCount)
				{
					uilist.IdleItemByIndex(i);
					i--;
					continue;
				}
				if (uilist.onLoopSetData != null)
				{
					uilist.onLoopSetData(uilist.GetItemByIndex(i), itemTypeEnd);
				}
				itemTypeEnd++;
			}
			int num3 = Mathf.Min(itemTypeStart + num2 * contentConstraintCount, totalCount);
			while (itemTypeEnd < num3)
			{
				GameObject gobj = uilist.AddListItem();
				if (uilist.onLoopSetData != null)
				{
					uilist.onLoopSetData(gobj, itemTypeEnd);
				}
				itemTypeEnd++;
			}
			uilist.Reposition();
			Vector2 anchoredPosition = content.anchoredPosition;
			if (directionSign == -1)
			{
				anchoredPosition.y = 0f;
			}
			else if (directionSign == 1)
			{
				anchoredPosition.x = 0f;
			}
			content.anchoredPosition = anchoredPosition;
		}
		return result;
	}
}
