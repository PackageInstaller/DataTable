using System;
using System.Collections.Generic;
using MarchingBytes;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI;

[AddComponentMenu("UI/Loop Scroll Rect", 16)]
[SelectionBase]
[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public abstract class LoopScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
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

	[HideInInspector]
	public EasyObjectPool prefabPool;

	[HideInInspector]
	public string prefabPoolName;

	[HideInInspector]
	public int totalCount;

	[HideInInspector]
	public bool initInStart;

	[HideInInspector]
	public float threshold = 100f;

	[HideInInspector]
	public bool reverseDirection;

	public bool calcuteSizeDynamic;

	public IPool IPrefabpool;

	protected int itemTypeStart;

	protected int itemTypeEnd;

	protected int directionSign;

	protected float m_ContentSpacing = -1f;

	protected int m_ContentConstraintCount;

	[SerializeField]
	protected RectTransform m_Content;

	[SerializeField]
	protected bool m_Horizontal = true;

	[SerializeField]
	protected bool m_Vertical = true;

	[SerializeField]
	protected MovementType m_MovementType = MovementType.Elastic;

	[SerializeField]
	protected float m_Elasticity = 0.1f;

	[SerializeField]
	protected bool m_Inertia = true;

	[SerializeField]
	protected float m_DecelerationRate = 0.135f;

	[SerializeField]
	protected float m_ScrollSensitivity = 1f;

	[SerializeField]
	protected RectTransform m_Viewport;

	[SerializeField]
	protected Scrollbar m_HorizontalScrollbar;

	[SerializeField]
	protected Scrollbar m_VerticalScrollbar;

	[SerializeField]
	protected ScrollbarVisibility m_HorizontalScrollbarVisibility;

	[SerializeField]
	protected ScrollbarVisibility m_VerticalScrollbarVisibility;

	[SerializeField]
	protected float m_HorizontalScrollbarSpacing;

	[SerializeField]
	protected float m_VerticalScrollbarSpacing;

	[SerializeField]
	protected ScrollRectEvent m_OnValueChanged = new ScrollRectEvent();

	protected Vector2 m_PointerStartLocalCursor = Vector2.zero;

	protected Vector2 m_ContentStartPosition = Vector2.zero;

	protected RectTransform m_ViewRect;

	protected Bounds m_ContentBounds;

	protected Bounds m_ViewBounds;

	protected Vector2 m_Velocity;

	protected bool m_Dragging;

	protected Vector2 m_PrevPosition = Vector2.zero;

	protected Bounds m_PrevContentBounds;

	protected Bounds m_PrevViewBounds;

	[NonSerialized]
	protected bool m_HasRebuiltLayout;

	protected bool m_HSliderExpand;

	protected bool m_VSliderExpand;

	protected float m_HSliderHeight;

	protected float m_VSliderWidth;

	[NonSerialized]
	protected RectTransform m_Rect;

	protected RectTransform m_HorizontalScrollbarRect;

	protected RectTransform m_VerticalScrollbarRect;

	protected DrivenRectTransformTracker m_Tracker;

	protected readonly Vector3[] m_ViewCorners = new Vector3[4];

	protected readonly Vector3[] m_Corners = new Vector3[4];

	protected float contentSpacing
	{
		get
		{
			if (m_ContentSpacing >= 0f)
			{
				return m_ContentSpacing;
			}
			m_ContentSpacing = 0f;
			if (content != null)
			{
				HorizontalOrVerticalLayoutGroup component = content.GetComponent<HorizontalOrVerticalLayoutGroup>();
				if (component != null)
				{
					m_ContentSpacing = component.spacing;
				}
				else
				{
					GridLayoutGroup component2 = content.GetComponent<GridLayoutGroup>();
					if (component2 != null)
					{
						m_ContentSpacing = GetDimension(component2.spacing);
					}
				}
			}
			return m_ContentSpacing;
		}
	}

	protected int contentConstraintCount
	{
		get
		{
			if (m_ContentConstraintCount > 0)
			{
				return m_ContentConstraintCount;
			}
			m_ContentConstraintCount = 1;
			if (content != null)
			{
				GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
				if (component != null)
				{
					if (component.constraint == GridLayoutGroup.Constraint.Flexible)
					{
						Debug.LogWarning("[LoopScrollRect] Flexible not supported yet");
					}
					m_ContentConstraintCount = component.constraintCount;
				}
			}
			return m_ContentConstraintCount;
		}
	}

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

	public bool horizontal
	{
		get
		{
			return m_Horizontal;
		}
		set
		{
			m_Horizontal = value;
		}
	}

	public bool vertical
	{
		get
		{
			return m_Vertical;
		}
		set
		{
			m_Vertical = value;
		}
	}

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

	protected RectTransform rectTransform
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

	public int ChildCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < content.childCount; i++)
			{
				if (content.GetChild(i).GetComponent<PoolObject>() != null)
				{
					num++;
				}
			}
			return num;
		}
	}

	public Transform First
	{
		get
		{
			for (int i = 0; i < content.childCount; i++)
			{
				if (content.GetChild(i).GetComponent<PoolObject>() != null)
				{
					return content.GetChild(i);
				}
			}
			return null;
		}
	}

	public int FirstIdx
	{
		get
		{
			for (int i = 0; i < content.childCount; i++)
			{
				if (content.GetChild(i).GetComponent<PoolObject>() != null)
				{
					return i;
				}
			}
			return content.childCount;
		}
	}

	public Transform Last
	{
		get
		{
			for (int num = content.childCount - 1; num >= 0; num--)
			{
				if (content.GetChild(num).GetComponent<PoolObject>() != null)
				{
					return content.GetChild(num);
				}
			}
			return null;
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

	public int StartItemIndex => itemTypeStart;

	public int EndItemIndex => itemTypeEnd;

	public float horizontalNormalizedPosition
	{
		get
		{
			UpdateBounds();
			if (m_ContentBounds.size.x <= m_ViewBounds.size.x)
			{
				return (m_ViewBounds.min.x > m_ContentBounds.min.x) ? 1 : 0;
			}
			return (m_ViewBounds.min.x - m_ContentBounds.min.x) / (m_ContentBounds.size.x - m_ViewBounds.size.x);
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
			UpdateBounds();
			if (m_ContentBounds.size.y <= m_ViewBounds.size.y)
			{
				return (m_ViewBounds.min.y > m_ContentBounds.min.y) ? 1 : 0;
			}
			return (m_ViewBounds.min.y - m_ContentBounds.min.y) / (m_ContentBounds.size.y - m_ViewBounds.size.y);
		}
		set
		{
			SetNormalizedPosition(value, 1);
		}
	}

	protected bool hScrollingNeeded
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

	protected bool vScrollingNeeded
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

	protected abstract float GetSize(RectTransform _1);

	protected abstract float GetDimension(Vector2 _1);

	protected abstract Vector2 GetVector(float _1);

	protected virtual bool UpdateItems(Bounds _1, Bounds _1)
	{
		return false;
	}

	protected LoopScrollRect()
	{
		flexibleWidth = -1f;
	}

	protected override void Start()
	{
		base.Start();
	}

	public void RecycleItem(GameObject _1)
	{
		if (IPrefabpool != null)
		{
			IPrefabpool.ReturnObjectToPool(_1);
		}
		else
		{
			prefabPool.ReturnObjectToPool(_1);
		}
	}

	public GameObject CreateItem()
	{
		if (IPrefabpool != null)
		{
			return IPrefabpool.GetObjectFromPool(prefabPoolName);
		}
		return prefabPool.GetObjectFromPool(prefabPoolName);
	}

	public void ClearCells()
	{
		if (Application.isPlaying)
		{
			itemTypeStart = 0;
			itemTypeEnd = 0;
			totalCount = 0;
			for (int num = content.childCount - 1; num >= 0; num--)
			{
				RecycleItem(content.GetChild(num).gameObject);
			}
		}
	}

	public virtual void RefillCells(int _1 = 0, bool _1 = true)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		StopMovement();
		int num = (reverseDirection ? (totalCount - _1) : _1);
		itemTypeStart = num / contentConstraintCount * contentConstraintCount;
		itemTypeEnd = itemTypeStart;
		Canvas.ForceUpdateCanvases();
		for (int i = 0; i < content.childCount; i++)
		{
			Transform child = content.GetChild(i);
			PoolObject component = child.GetComponent<PoolObject>();
			if (!(component == null))
			{
				if (totalCount >= 0 && itemTypeEnd >= totalCount)
				{
					RecycleItem(child.gameObject);
					i--;
				}
				else
				{
					component.ScrollCellIndex(itemTypeEnd);
					itemTypeEnd++;
				}
			}
		}
		if (ChildCount > 0)
		{
			Canvas.ForceUpdateCanvases();
			Vector2 anchoredPosition = content.anchoredPosition;
			if (directionSign == -1)
			{
				anchoredPosition.y = 0f;
			}
			else if (directionSign == 1)
			{
				anchoredPosition.x = 0f;
			}
			content.anchoredPosition = (_1 ? anchoredPosition : content.anchoredPosition);
			UpdateBounds();
		}
		if (totalCount > itemTypeEnd)
		{
			int num2 = 0;
			if (contentConstraintCount > 0)
			{
				num2 = (itemTypeEnd - itemTypeStart) % contentConstraintCount;
			}
			if (totalCount <= itemTypeEnd + contentConstraintCount || num2 != 0)
			{
				NewItemAtEnd();
			}
		}
	}

	public List<GameObject> GetActiveGameObjectListInContext(List<GameObject> _1 = null)
	{
		if (_1 == null)
		{
			_1 = new List<GameObject>();
		}
		else
		{
			_1.Clear();
		}
		if (m_Content != null)
		{
			for (int i = 0; i < m_Content.childCount; i++)
			{
				GameObject gameObject = m_Content.GetChild(i).gameObject;
				if (gameObject.activeSelf)
				{
					_1.Add(gameObject);
				}
			}
		}
		return _1;
	}

	public List<GameObject> GetAllGameObjectListInContext(List<GameObject> _1 = null)
	{
		if (_1 == null)
		{
			_1 = new List<GameObject>();
		}
		else
		{
			_1.Clear();
		}
		if (m_Content != null)
		{
			for (int i = 0; i < m_Content.childCount; i++)
			{
				_1.Add(m_Content.GetChild(i).gameObject);
			}
		}
		return _1;
	}

	public GameObject GetFirstGameObjectInViewRect()
	{
		List<GameObject> activeGameObjectListInContext = GetActiveGameObjectListInContext();
		viewRect.GetWorldCorners(m_ViewCorners);
		Rect rect = new Rect(size: new Vector2(m_ViewCorners[3].x - m_ViewCorners[0].x, m_ViewCorners[1].y - m_ViewCorners[0].y), position: m_ViewCorners[0]);
		foreach (GameObject item in activeGameObjectListInContext)
		{
			Vector3[] array = new Vector3[4];
			item.GetComponent<RectTransform>().GetWorldCorners(array);
			Vector2 point = new Vector2(item.transform.position.x, array[0].y);
			if (rect.Contains(point))
			{
				return item;
			}
		}
		return null;
	}

	public GameObject GetLastGameObjectInViewRect()
	{
		List<GameObject> activeGameObjectListInContext = GetActiveGameObjectListInContext();
		viewRect.GetWorldCorners(m_ViewCorners);
		Rect rect = new Rect(size: new Vector2(m_ViewCorners[3].x - m_ViewCorners[0].x, m_ViewCorners[1].y - m_ViewCorners[0].y), position: m_ViewCorners[0]);
		GameObject result = null;
		GameObject gameObject = null;
		bool flag = false;
		bool flag2 = false;
		foreach (GameObject item in activeGameObjectListInContext)
		{
			Vector3[] array = new Vector3[4];
			item.GetComponent<RectTransform>().GetWorldCorners(array);
			Vector2 point = new Vector2(item.transform.position.x, array[1].y);
			if (!flag)
			{
				if (rect.Contains(point))
				{
					gameObject = item;
					flag = true;
				}
				continue;
			}
			result = gameObject;
			gameObject = item;
			if (rect.Contains(point))
			{
				continue;
			}
			flag2 = true;
			break;
		}
		if (!flag)
		{
			return null;
		}
		if (flag2)
		{
			return result;
		}
		return gameObject;
	}

	protected float NewItemAtStart()
	{
		if (totalCount >= 0 && itemTypeStart - contentConstraintCount < 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			itemTypeStart--;
			RectTransform rectTransform = InstantiateNextItem(itemTypeStart);
			rectTransform.SetSiblingIndex(FirstIdx);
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
		if ((totalCount >= 0 && itemTypeEnd >= totalCount - 1) || ChildCount == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			RectTransform rectTransform = First as RectTransform;
			num = Mathf.Max(GetSize(rectTransform), num);
			RecycleItem(rectTransform.gameObject);
			itemTypeStart++;
			if (ChildCount == 0)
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
		if (totalCount >= 0 && itemTypeEnd >= totalCount)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = contentConstraintCount - itemTypeEnd % contentConstraintCount;
		if (num2 == (float)contentConstraintCount)
		{
			num2 = 0f;
		}
		float num3 = (float)contentConstraintCount + num2;
		for (int i = 0; (float)i < num3; i++)
		{
			RectTransform rectTransform = InstantiateNextItem(itemTypeEnd);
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
		if ((totalCount >= 0 && itemTypeStart < contentConstraintCount) || ChildCount == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < contentConstraintCount; i++)
		{
			RectTransform rectTransform = Last as RectTransform;
			num = Mathf.Max(GetSize(rectTransform), num);
			rectTransform.SendMessage("ScrollCellReturn", SendMessageOptions.DontRequireReceiver);
			RecycleItem(rectTransform.gameObject);
			itemTypeEnd--;
			if (itemTypeEnd % contentConstraintCount == 0 || ChildCount == 0)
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

	protected RectTransform InstantiateNextItem(int _1)
	{
		RectTransform obj = CreateItem().transform as RectTransform;
		obj.transform.SetParent(content, worldPositionStays: false);
		obj.gameObject.SetActive(value: true);
		obj.GetComponent<PoolObject>().ScrollCellIndex(_1);
		return obj;
	}

	public virtual void Rebuild(CanvasUpdate _1)
	{
		if (_1 == CanvasUpdate.Prelayout)
		{
			UpdateCachedData();
		}
		if (_1 == CanvasUpdate.PostLayout)
		{
			UpdateBounds();
			UpdateScrollbars(Vector2.zero);
			UpdatePrevData();
			m_HasRebuiltLayout = true;
		}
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

	protected void EnsureLayoutHasRebuilt()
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

	public virtual void OnScroll(PointerEventData _1)
	{
		if (!IsActive())
		{
			return;
		}
		EnsureLayoutHasRebuilt();
		UpdateBounds();
		Vector2 scrollDelta = _1.scrollDelta;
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

	public virtual void OnInitializePotentialDrag(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left)
		{
			m_Velocity = Vector2.zero;
		}
	}

	public virtual void OnBeginDrag(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left && IsActive())
		{
			UpdateBounds();
			m_PointerStartLocalCursor = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, _1.position, _1.pressEventCamera, out m_PointerStartLocalCursor);
			m_ContentStartPosition = m_Content.anchoredPosition;
			m_Dragging = true;
		}
	}

	public virtual void OnEndDrag(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left)
		{
			m_Dragging = false;
		}
	}

	public virtual void OnDrag(PointerEventData _1)
	{
		if (_1.button != PointerEventData.InputButton.Left || !IsActive() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, _1.position, _1.pressEventCamera, out var localPoint))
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
				vector2.x -= RubberDelta(vector3.x, m_ViewBounds.size.x);
			}
			if (vector3.y != 0f)
			{
				vector2.y -= RubberDelta(vector3.y, m_ViewBounds.size.y);
			}
		}
		SetContentAnchoredPosition(vector2);
	}

	public virtual void SetContentAnchoredPosition(Vector2 _1)
	{
		if (!m_Horizontal)
		{
			_1.x = m_Content.anchoredPosition.x;
		}
		if (!m_Vertical)
		{
			_1.y = m_Content.anchoredPosition.y;
		}
		if (_1 != m_Content.anchoredPosition)
		{
			m_Content.anchoredPosition = _1;
			UpdateBounds();
		}
	}

	protected bool IsFloatEqual(float _1, float _1)
	{
		float num = _1 - _1;
		if (num <= 0.01f)
		{
			return num >= -0.01f;
		}
		return false;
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
				if (m_MovementType == MovementType.Elastic && !IsFloatEqual(vector.get_Item(i), 0f))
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

	protected void UpdatePrevData()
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

	protected void UpdateScrollbars(Vector2 _1)
	{
		if ((bool)m_HorizontalScrollbar)
		{
			if (m_ContentBounds.size.x > 0f)
			{
				m_HorizontalScrollbar.size = Mathf.Clamp01((m_ViewBounds.size.x - Mathf.Abs(_1.x)) / m_ContentBounds.size.x);
			}
			else
			{
				m_HorizontalScrollbar.size = 1f;
			}
			m_HorizontalScrollbar.value = horizontalNormalizedPosition;
		}
		if ((bool)m_VerticalScrollbar)
		{
			if (m_ContentBounds.size.y > 0f)
			{
				m_VerticalScrollbar.size = Mathf.Clamp01((m_ViewBounds.size.y - Mathf.Abs(_1.y)) / m_ContentBounds.size.y);
			}
			else
			{
				m_VerticalScrollbar.size = 1f;
			}
			m_VerticalScrollbar.value = verticalNormalizedPosition;
		}
	}

	protected void SetHorizontalNormalizedPosition(float _1)
	{
		SetNormalizedPosition(_1, 0);
	}

	protected void SetVerticalNormalizedPosition(float _1)
	{
		SetNormalizedPosition(_1, 1);
	}

	protected void SetNormalizedPosition(float _1, int _1)
	{
		EnsureLayoutHasRebuilt();
		UpdateBounds();
		float num = m_ContentBounds.size.get_Item(_1) - m_ViewBounds.size.get_Item(_1);
		float num2 = m_ViewBounds.min.get_Item(_1) - _1 * num;
		float num3 = m_Content.localPosition.get_Item(_1) + num2 - m_ContentBounds.min.get_Item(_1);
		Vector3 localPosition = m_Content.localPosition;
		if (Mathf.Abs(localPosition.get_Item(_1) - num3) > 0.01f)
		{
			localPosition.set_Item(_1, num3);
			m_Content.localPosition = localPosition;
			m_Velocity.set_Item(_1, 0f);
			UpdateBounds();
		}
	}

	protected static float RubberDelta(float _1, float _1)
	{
		return (1f - 1f / (Mathf.Abs(_1) * 0.55f / _1 + 1f)) * _1 * Mathf.Sign(_1);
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

	public Vector2 GetContentAnchoredPosition()
	{
		return content.anchoredPosition;
	}

	public Vector2 GetCurrScrollVelocity()
	{
		return m_Velocity;
	}

	protected void UpdateScrollbarVisibility()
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

	protected void UpdateScrollbarLayout()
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

	protected virtual void UpdateBounds()
	{
		m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
		m_ContentBounds = GetBounds();
		if (!(m_Content == null))
		{
			if (Application.isPlaying && !CanvasUpdateRegistry.IsRebuildingLayout() && UpdateItems(m_ViewBounds, m_ContentBounds))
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

	protected Bounds GetBounds()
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

	protected virtual Vector2 CalculateOffset(Vector2 _1)
	{
		Vector2 zero = Vector2.zero;
		if (m_MovementType == MovementType.Unrestricted)
		{
			return zero;
		}
		Vector2 vector = m_ContentBounds.min;
		Vector2 vector2 = m_ContentBounds.max;
		if (m_Horizontal)
		{
			vector.x += _1.x;
			vector2.x += _1.x;
			if (vector.x > m_ViewBounds.min.x)
			{
				zero.x = m_ViewBounds.min.x - vector.x;
			}
			else if (vector2.x < m_ViewBounds.max.x)
			{
				zero.x = m_ViewBounds.max.x - vector2.x;
			}
		}
		if (m_Vertical)
		{
			vector.y += _1.y;
			vector2.y += _1.y;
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
}
