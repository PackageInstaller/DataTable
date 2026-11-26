using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
public class HorizontalCenterSelector : LayoutGroup, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public enum SelectorState
	{
		Idle,
		Dragging,
		Snapping
	}

	public enum SnapEasingMode
	{
		AnimationCurve,
		EaseOutQuart
	}

	[Header("Viewport")]
	[SerializeField]
	private RectTransform viewportOverride;

	[Tooltip("自动给当前物体添加透明 Image，用来接收 UGUI 拖拽事件。")]
	[SerializeField]
	private bool autoCreateRaycastGraphic = true;

	[Tooltip("强制当前 Content 的 AnchorX / PivotX 为 0，方便以左侧为布局起点。")]
	[SerializeField]
	private bool forceHorizontalAnchor = true;

	[Header("Layout")]
	[SerializeField]
	private Vector2 itemSize = new Vector2(200f, 200f);

	[SerializeField]
	private float spacing = 30f;

	[SerializeField]
	private int initialIndex;

	[SerializeField]
	private bool includeInactive;

	[Header("Drag")]
	[SerializeField]
	private bool allowDrag = true;

	[SerializeField]
	private float dragSensitivity = 1f;

	[Header("Snap")]
	[SerializeField]
	private float snapDuration = 0.66f;

	[Tooltip("控制吸附动画的速度曲线。AnimationCurve 使用下方自定义曲线；EaseOutQuart 使用内置 easeOutQuart。")]
	[SerializeField]
	private SnapEasingMode snapEasingMode;

	[SerializeField]
	private AnimationCurve snapCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[Header("Animation Progress")]
	[Tooltip("动画进度和 Cell 间距的关系。1 表示从cell中心移动到相邻 Cell 中心位置时，progress 刚好变为 0。")]
	[SerializeField]
	private float animationProgressStrideCount = 1f;

	[Tooltip("true：每帧都触发 OnSelectedIndexUpdate。false：只有 index 变化时触发。")]
	[SerializeField]
	private bool invokeSelectedUpdateRepeatedly = true;

	private readonly List<RectTransform> _items = new List<RectTransform>();

	private RectTransform _content;

	private RectTransform _viewport;

	private float _edgePadding;

	private float _contentWidth;

	private float _lastViewportWidth = -1f;

	private bool _isDragging;

	private float _dragStartContentX;

	private Vector2 _dragStartPointerLocalPos;

	private bool _isSnapping;

	private int _snapTargetIndex = -1;

	private float _snapTimer;

	private float _snapFromX;

	private float _snapToX;

	private int _lastUpdateEventIndex = int.MinValue;

	public int SelectedIndex { get; private set; } = -1;

	public SelectorState State { get; private set; }

	public bool InteractionEnabled { get; private set; } = true;

	public float Spacing
	{
		get
		{
			return spacing;
		}
		set
		{
			spacing = value;
		}
	}

	public int ItemCount => _items.Count;

	public bool IsDragging => _isDragging;

	public bool IsSnapping => _isSnapping;

	private float Stride => itemSize.x + spacing;

	public event Action<int> OnSelectedIndexUpdate;

	public event Action<int> OnSelectedIndexConfirmed;

	public event Action<int, float> OnItemAnimationProgress;

	public event Action<int, RectTransform, float, float> OnItemAnimationProgressDetail;

	protected override void Awake()
	{
		base.Awake();
		_content = rectTransform;
		ResolveViewport();
		ApplySelfRectTransformSettings();
		EnsureRaycastGraphic();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ResolveViewport();
		ApplySelfRectTransformSettings();
		EnsureRaycastGraphic();
		RefreshItems(keepSelected: true, centerImmediately: true);
	}

	protected override void OnDisable()
	{
		StopSnap();
		_isDragging = false;
		State = SelectorState.Idle;
		base.OnDisable();
	}

	protected override void OnTransformChildrenChanged()
	{
		base.OnTransformChildrenChanged();
		if (isActiveAndEnabled)
		{
			RefreshItems(keepSelected: true, centerImmediately: true);
		}
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		if (isActiveAndEnabled)
		{
			HandleViewportSizeChanged();
		}
	}

	private void LateUpdate()
	{
		if (isActiveAndEnabled)
		{
			ResolveViewport();
			if (!Mathf.Approximately(GetViewportWidth(), _lastViewportWidth))
			{
				HandleViewportSizeChanged();
			}
			if (_items.Count <= 0)
			{
				SelectedIndex = -1;
			}
			else if (_isSnapping)
			{
				TickSnap();
			}
			else
			{
				UpdateSelectionAndProgress();
			}
		}
	}

	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		CollectItems();
		CalculateMetrics();
		SetLayoutInputForAxis(_contentWidth, _contentWidth, -1f, 0);
	}

	public override void CalculateLayoutInputVertical()
	{
		float num = (float)padding.vertical + itemSize.y;
		SetLayoutInputForAxis(num, num, -1f, 1);
	}

	public override void SetLayoutHorizontal()
	{
		CollectItems();
		CalculateMetrics();
		_content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _contentWidth);
		for (int i = 0; i < _items.Count; i++)
		{
			RectTransform rect = _items.get_Item(i);
			float itemLeftX = GetItemLeftX(i);
			SetChildAlongAxis(rect, 0, itemLeftX, itemSize.x);
		}
	}

	public override void SetLayoutVertical()
	{
		float startOffset = GetStartOffset(1, itemSize.y);
		for (int i = 0; i < _items.Count; i++)
		{
			RectTransform rect = _items.get_Item(i);
			SetChildAlongAxis(rect, 1, startOffset, itemSize.y);
		}
	}

	public void RefreshItems()
	{
		RefreshItems(keepSelected: true, centerImmediately: true);
	}

	public void RefreshItems(bool keepSelected, bool centerImmediately)
	{
		StopSnap();
		ResolveViewport();
		ApplySelfRectTransformSettings();
		CollectItems();
		CalculateMetrics();
		_lastViewportWidth = GetViewportWidth();
		LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
		if (_items.Count <= 0)
		{
			SelectedIndex = -1;
			_lastUpdateEventIndex = int.MinValue;
			return;
		}
		if (keepSelected && SelectedIndex >= 0)
		{
			SelectedIndex = Mathf.Clamp(SelectedIndex, 0, _items.Count - 1);
		}
		else
		{
			SelectedIndex = Mathf.Clamp(initialIndex, 0, _items.Count - 1);
		}
		if (centerImmediately)
		{
			SetContentX(GetContentXForIndex(SelectedIndex));
			State = SelectorState.Idle;
		}
		else
		{
			ClampContentPosition();
		}
		UpdateSelectionAndProgress();
	}

	public void SetInteractionEnabled(bool enabled, bool stopMotion = true)
	{
		InteractionEnabled = enabled;
		if (!enabled && stopMotion)
		{
			_isDragging = false;
			StopSnap();
			if (_items.Count > 0)
			{
				ClampContentPosition();
				State = SelectorState.Idle;
				UpdateSelectionAndProgress();
			}
			else
			{
				State = SelectorState.Idle;
			}
		}
	}

	public void Select(int index)
	{
		Select(index, animated: true);
	}

	public void Select(int index, bool animated)
	{
		if (_items.Count <= 0)
		{
			SelectedIndex = -1;
			return;
		}
		index = Mathf.Clamp(index, 0, _items.Count - 1);
		if (animated)
		{
			StartSnap(index);
			return;
		}
		StopSnap();
		SelectedIndex = index;
		SetContentX(GetContentXForIndex(index));
		ClampContentPosition();
		State = SelectorState.Idle;
		UpdateSelectionAndProgress();
		OnSelectedIndexConfirmed?.Invoke(SelectedIndex);
	}

	public void Select(Transform child, bool animated = true)
	{
		int indexOf = GetIndexOf(child);
		if (indexOf >= 0)
		{
			Select(indexOf, animated);
		}
	}

	public int GetIndexOf(Transform child)
	{
		if (child == null)
		{
			return -1;
		}
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items.get_Item(i) == child || _items.get_Item(i).transform == child)
			{
				return i;
			}
		}
		return -1;
	}

	public RectTransform GetItem(int index)
	{
		if (index < 0 || index >= _items.Count)
		{
			return null;
		}
		return _items.get_Item(index);
	}

	public void SnapToNearest()
	{
		if (_items.Count > 0)
		{
			StartSnap(GetNearestIndexToCenter());
		}
	}

	public void StopSnap()
	{
		_isSnapping = false;
		_snapTargetIndex = -1;
		_snapTimer = 0f;
		if (State == SelectorState.Snapping)
		{
			State = SelectorState.Idle;
		}
	}

	public float GetAnimationProgress(int index)
	{
		if (index < 0 || index >= _items.Count)
		{
			return 0f;
		}
		float itemSignedDistanceToCenter = GetItemSignedDistanceToCenter(index);
		return CalculateProgressByDistance(itemSignedDistanceToCenter);
	}

	public float GetSignedDistanceToCenter(int index)
	{
		if (index < 0 || index >= _items.Count)
		{
			return 0f;
		}
		return GetItemSignedDistanceToCenter(index);
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (InteractionEnabled && allowDrag && _items.Count > 0)
		{
			StopSnap();
			_isDragging = true;
			State = SelectorState.Dragging;
			_dragStartContentX = _content.anchoredPosition.x;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(GetViewport(), eventData.position, eventData.pressEventCamera, out _dragStartPointerLocalPos);
			UpdateSelectionAndProgress();
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (InteractionEnabled && allowDrag && _isDragging && _items.Count > 0)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(GetViewport(), eventData.position, eventData.pressEventCamera, out var localPoint);
			float num = localPoint.x - _dragStartPointerLocalPos.x;
			float contentX = _dragStartContentX + num * dragSensitivity;
			SetContentX(contentX);
			ClampContentPosition();
			State = SelectorState.Dragging;
			UpdateSelectionAndProgress();
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (InteractionEnabled && allowDrag && _isDragging)
		{
			_isDragging = false;
			if (_items.Count > 0)
			{
				StartSnap(GetNearestIndexToCenter());
			}
		}
	}

	private void StartSnap(int index)
	{
		if (_items.Count > 0)
		{
			index = Mathf.Clamp(index, 0, _items.Count - 1);
			_isDragging = false;
			_isSnapping = true;
			_snapTargetIndex = index;
			_snapTimer = 0f;
			_snapFromX = _content.anchoredPosition.x;
			_snapToX = GetContentXForIndex(index);
			State = SelectorState.Snapping;
			UpdateSelectionAndProgress();
		}
	}

	private void TickSnap()
	{
		if (_snapTargetIndex < 0 || _snapTargetIndex >= _items.Count)
		{
			StopSnap();
			return;
		}
		if (snapDuration <= 0f)
		{
			FinishSnap();
			return;
		}
		_snapTimer += Time.unscaledDeltaTime;
		float num = Mathf.Clamp01(_snapTimer / snapDuration);
		float t = EvaluateSnapEasing(num);
		float contentX = Mathf.LerpUnclamped(_snapFromX, _snapToX, t);
		SetContentX(contentX);
		ClampContentPosition();
		UpdateSelectionAndProgress();
		if (num >= 1f)
		{
			FinishSnap();
		}
	}

	private float EvaluateSnapEasing(float t)
	{
		t = Mathf.Clamp01(t);
		SnapEasingMode snapEasingMode = this.snapEasingMode;
		if (snapEasingMode != SnapEasingMode.AnimationCurve && snapEasingMode == SnapEasingMode.EaseOutQuart)
		{
			return EaseOutQuart(t);
		}
		if (snapCurve == null)
		{
			return t;
		}
		return snapCurve.Evaluate(t);
	}

	private float EaseOutQuart(float t)
	{
		float num = 1f - t;
		return 1f - num * num * num * num;
	}

	private void FinishSnap()
	{
		if (_snapTargetIndex < 0 || _snapTargetIndex >= _items.Count)
		{
			StopSnap();
			return;
		}
		SelectedIndex = _snapTargetIndex;
		SetContentX(GetContentXForIndex(SelectedIndex));
		ClampContentPosition();
		_isSnapping = false;
		_snapTargetIndex = -1;
		_snapTimer = 0f;
		State = SelectorState.Idle;
		UpdateSelectionAndProgress();
		OnSelectedIndexConfirmed?.Invoke(SelectedIndex);
	}

	private void UpdateSelectionAndProgress()
	{
		if (_items.Count <= 0)
		{
			SelectedIndex = -1;
			return;
		}
		int nearestIndexToCenter = GetNearestIndexToCenter();
		SelectedIndex = nearestIndexToCenter;
		if (invokeSelectedUpdateRepeatedly || _lastUpdateEventIndex != SelectedIndex)
		{
			_lastUpdateEventIndex = SelectedIndex;
			OnSelectedIndexUpdate?.Invoke(SelectedIndex);
		}
		for (int i = 0; i < _items.Count; i++)
		{
			float itemSignedDistanceToCenter = GetItemSignedDistanceToCenter(i);
			float num = CalculateProgressByDistance(itemSignedDistanceToCenter);
			OnItemAnimationProgress?.Invoke(i, num);
			OnItemAnimationProgressDetail?.Invoke(i, _items.get_Item(i), num, itemSignedDistanceToCenter);
		}
	}

	private int GetNearestIndexToCenter()
	{
		if (_items.Count <= 0)
		{
			return -1;
		}
		return Mathf.Clamp(Mathf.RoundToInt((GetViewportWidth() * 0.5f - _content.anchoredPosition.x - _edgePadding - itemSize.x * 0.5f) / Stride), 0, _items.Count - 1);
	}

	private float GetItemSignedDistanceToCenter(int index)
	{
		float num = GetViewportWidth() * 0.5f - _content.anchoredPosition.x;
		return GetItemCenterX(index) - num;
	}

	private float CalculateProgressByDistance(float signedDistance)
	{
		float num = Mathf.Abs(signedDistance);
		float animationProgressDistance = GetAnimationProgressDistance();
		return 1f - Mathf.Clamp01(num / animationProgressDistance);
	}

	private float GetAnimationProgressDistance()
	{
		return Mathf.Max(1f, Stride * animationProgressStrideCount);
	}

	private void CollectItems()
	{
		_items.Clear();
		if (_content == null)
		{
			_content = base.rectTransform;
		}
		for (int i = 0; i < _content.childCount; i++)
		{
			Transform child = _content.GetChild(i);
			if ((includeInactive || child.gameObject.activeInHierarchy) && child is RectTransform rectTransform && !ShouldIgnoreLayout(rectTransform))
			{
				_items.Add(rectTransform);
			}
		}
	}

	private void CalculateMetrics()
	{
		int count = _items.Count;
		float viewportWidth = GetViewportWidth();
		_edgePadding = viewportWidth * 0.5f - itemSize.x * 0.5f;
		if (count <= 0)
		{
			_contentWidth = viewportWidth;
			return;
		}
		_contentWidth = _edgePadding * 2f + (float)count * itemSize.x + (float)Mathf.Max(0, count - 1) * spacing;
		_contentWidth = Mathf.Max(viewportWidth, _contentWidth);
	}

	private bool ShouldIgnoreLayout(RectTransform child)
	{
		Component[] components = child.GetComponents<Component>();
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] is ILayoutIgnorer { ignoreLayout: not false })
			{
				return true;
			}
		}
		return false;
	}

	private float GetContentXForIndex(int index)
	{
		float num = GetViewportWidth() * 0.5f;
		float itemCenterX = GetItemCenterX(index);
		return num - itemCenterX;
	}

	private float GetItemLeftX(int index)
	{
		return _edgePadding + (float)index * Stride;
	}

	private float GetItemCenterX(int index)
	{
		return GetItemLeftX(index) + itemSize.x * 0.5f;
	}

	private void SetContentX(float x)
	{
		Vector2 anchoredPosition = _content.anchoredPosition;
		anchoredPosition.x = x;
		_content.anchoredPosition = anchoredPosition;
	}

	private void ClampContentPosition()
	{
		if (_items.Count > 0)
		{
			float contentXForIndex = GetContentXForIndex(0);
			float contentXForIndex2 = GetContentXForIndex(_items.Count - 1);
			float min = Mathf.Min(contentXForIndex, contentXForIndex2);
			float max = Mathf.Max(contentXForIndex, contentXForIndex2);
			Vector2 anchoredPosition = _content.anchoredPosition;
			anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, min, max);
			_content.anchoredPosition = anchoredPosition;
		}
	}

	private void ResolveViewport()
	{
		_content = rectTransform;
		if (viewportOverride != null)
		{
			_viewport = viewportOverride;
		}
		else if (_content.parent is RectTransform viewport)
		{
			_viewport = viewport;
		}
		else
		{
			_viewport = _content;
		}
	}

	private RectTransform GetViewport()
	{
		if (_viewport == null)
		{
			ResolveViewport();
		}
		return _viewport;
	}

	private float GetViewportWidth()
	{
		RectTransform viewport = GetViewport();
		if (viewport != null)
		{
			return viewport.rect.width;
		}
		return rectTransform.rect.width;
	}

	private void ApplySelfRectTransformSettings()
	{
		if (forceHorizontalAnchor)
		{
			RectTransform rectTransform = base.rectTransform;
			Vector2 anchorMin = rectTransform.anchorMin;
			Vector2 anchorMax = rectTransform.anchorMax;
			Vector2 pivot = rectTransform.pivot;
			anchorMin.x = 0f;
			anchorMax.x = 0f;
			pivot.x = 0f;
			rectTransform.anchorMin = anchorMin;
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = pivot;
		}
	}

	private void EnsureRaycastGraphic()
	{
		if (!autoCreateRaycastGraphic)
		{
			return;
		}
		Graphic component = GetComponent<Graphic>();
		if (component == null)
		{
			Image image = gameObject.AddComponent<Image>();
			image.color = new Color(1f, 1f, 1f, 0f);
			image.raycastTarget = true;
			return;
		}
		component.raycastTarget = true;
		if (component is Image { color: var color } image2)
		{
			color.a = 0f;
			image2.color = color;
		}
	}

	private void HandleViewportSizeChanged()
	{
		ResolveViewport();
		float viewportWidth = GetViewportWidth();
		if (Mathf.Approximately(viewportWidth, _lastViewportWidth))
		{
			return;
		}
		_lastViewportWidth = viewportWidth;
		CollectItems();
		CalculateMetrics();
		LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
		if (_items.Count <= 0)
		{
			SelectedIndex = -1;
			return;
		}
		if (_isSnapping && _snapTargetIndex >= 0)
		{
			_snapToX = GetContentXForIndex(_snapTargetIndex);
		}
		else if (_isDragging)
		{
			ClampContentPosition();
		}
		else if (SelectedIndex >= 0)
		{
			SelectedIndex = Mathf.Clamp(SelectedIndex, 0, _items.Count - 1);
			SetContentX(GetContentXForIndex(SelectedIndex));
		}
		UpdateSelectionAndProgress();
	}
}
