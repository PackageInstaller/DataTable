namespace YIUIFramework
{
	public class CMultiScroll : MonoBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		private struct ScrollAxisState
		{
			public LoopScrollRect ScrollRect;

			public bool Horizontal;

			public bool Vertical;
		}

		private List<MultiScrollItem> _items;

		[SerializeField]
		private int _currentIndex;

		private ScrollOrientation _selfDirection;

		private ScrollRect _selfScrollRect;

		private RectTransform _content;

		private RectTransform _tabLine;

		private float _tabLineStep = 172f;

		private Action<int> _onTabChanged;

		private bool _hasTab;

		private MultiScrollItem _dispatchTarget;

		private bool _directionConfirmed;

		private bool _selfDragging;

		private PointerEventData _dragEventData;

		private CMultiScrollDragRelay _dragReceiver;

		private readonly List<CMultiScrollDragRelay> _dragRelays = new List<CMultiScrollDragRelay>();

		private readonly List<ScrollAxisState> _dragAxisStates = new List<ScrollAxisState>();

		private bool _selfHorizontalBeforeDrag;

		private bool _selfVerticalBeforeDrag;

		private bool _dragAxesLocked;

		private const float DragThreshold = 10f;

		private const float NormalScrollTime = 0.3f;

		private const float FastScrollTime = 0.1f;

		private TweenerCore<Vector2, Vector2, VectorOptions> _tabViewTween;

		private TweenerCore<Vector2, Vector2, VectorOptions> _tabLineTween;

		private int _scrollRequestVersion;

		private float _childStep;

		private bool _tabLineFollowContent;

		private Vector2 _dragStartPosition;

		private Vector2 _contentDragStartPosition;

		private Vector2 _tabLineDragStartPosition;

		private Vector2 _contentPagePosition;

		private Vector2 _tabLinePagePosition;

		private bool _initialized;

		private Action _beforeScroll;

		public int CurrentIndex
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1523))
				{
					return WrappersManagerImpl.GetPatch(1523).__Gen_Wrap_88(this);
				}
				return _currentIndex;
			}
		}

		public void Init(ScrollOrientation selfDirection, ScrollRect selfScrollRect, List<MultiScrollItem> items, RectTransform tabLine = null, Action<int> onTabChanged = null, Action beforeScroll = null, float tabLineStep = 172f)
		{
			if (WrappersManagerImpl.IsPatched(1498))
			{
				WrappersManagerImpl.GetPatch(1498).__Gen_Wrap_280(this, selfDirection, selfScrollRect, items, tabLine, onTabChanged, beforeScroll, tabLineStep);
			}
			else
			{
				if (selfScrollRect == null || items == null || items.Count == 0)
				{
					return;
				}
				EndDispatchedDrag();
				_tabLineFollowContent = false;
				_tabViewTween?.Kill(complete: true);
				_tabLineTween?.Kill(complete: true);
				ClearDragRelays();
				if (_selfScrollRect != null)
				{
					_selfScrollRect.onValueChanged.RemoveListener(OnScroll);
				}
				_selfDirection = selfDirection;
				_selfScrollRect = selfScrollRect;
				_content = _selfScrollRect.content;
				_items = items;
				_tabLine = tabLine;
				_onTabChanged = onTabChanged;
				_beforeScroll = beforeScroll;
				_tabLineStep = tabLineStep;
				_hasTab = _tabLine != null;
				_contentPagePosition = ((_content != null) ? _content.anchoredPosition : Vector2.zero);
				_tabLinePagePosition = (_hasTab ? _tabLine.anchoredPosition : Vector2.zero);
				_selfScrollRect.inertia = false;
				if (_dragReceiver == null)
				{
					GameObject gameObject = new GameObject("MultiScrollDragReceiver");
					gameObject.transform.SetParent(transform, worldPositionStays: false);
					_dragReceiver = gameObject.AddComponent<CMultiScrollDragRelay>();
					_dragReceiver.Init(this);
				}
				AddDragRelay(_selfScrollRect.gameObject);
				foreach (MultiScrollItem item in _items)
				{
					if (item != null && item.HasScroll)
					{
						AddDragRelay(item.LoopScrollRect.gameObject);
					}
				}
				if (_content != null && _content.childCount > 0)
				{
					RectTransform rectTransform = _content.GetChild(0) as RectTransform;
					if (rectTransform != null)
					{
						_childStep = ((_selfDirection == ScrollOrientation.Horizontal) ? rectTransform.rect.width : rectTransform.rect.height);
					}
				}
				if (_selfScrollRect != null)
				{
					_tabLineFollowContent = false;
					_selfScrollRect.onValueChanged.RemoveListener(OnScroll);
					_selfScrollRect.onValueChanged.AddListener(OnScroll);
				}
				_initialized = true;
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1505))
			{
				WrappersManagerImpl.GetPatch(1505).__Gen_Wrap_11(this);
			}
			else
			{
				EndDispatchedDrag();
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1506))
			{
				WrappersManagerImpl.GetPatch(1506).__Gen_Wrap_11(this);
				return;
			}
			EndDispatchedDrag();
			ClearDragRelays();
			if (_dragReceiver != null)
			{
				_dragReceiver.Init(null);
				UnityEngine.Object.Destroy(_dragReceiver.gameObject);
			}
			if (_selfScrollRect != null)
			{
				_selfScrollRect.onValueChanged.RemoveListener(OnScroll);
			}
			_tabViewTween?.Kill();
			_tabLineTween?.Kill();
		}

		private void AddDragRelay(GameObject target)
		{
			if (WrappersManagerImpl.IsPatched(1504))
			{
				WrappersManagerImpl.GetPatch(1504).__Gen_Wrap_12(this, target);
			}
			else
			{
				if (target == gameObject)
				{
					return;
				}
				foreach (CMultiScrollDragRelay dragRelay in _dragRelays)
				{
					if (dragRelay != null && dragRelay.gameObject == target)
					{
						return;
					}
				}
				CMultiScrollDragRelay cMultiScrollDragRelay = target.AddComponent<CMultiScrollDragRelay>();
				cMultiScrollDragRelay.Init(this);
				_dragRelays.Add(cMultiScrollDragRelay);
			}
		}

		private void ClearDragRelays()
		{
			if (WrappersManagerImpl.IsPatched(1501))
			{
				WrappersManagerImpl.GetPatch(1501).__Gen_Wrap_11(this);
				return;
			}
			foreach (CMultiScrollDragRelay dragRelay in _dragRelays)
			{
				if (dragRelay != null)
				{
					dragRelay.Init(null);
					UnityEngine.Object.Destroy(dragRelay);
				}
			}
			_dragRelays.Clear();
		}

		public void OnInitializePotentialDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1507))
			{
				WrappersManagerImpl.GetPatch(1507).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (!_initialized || !isActiveAndEnabled || _dragReceiver == null || eventData.button != PointerEventData.InputButton.Left)
				{
					return;
				}
				eventData.pointerDrag = _dragReceiver.gameObject;
				if (_dragEventData == null)
				{
					if (_selfScrollRect != null)
					{
						_selfScrollRect.OnInitializePotentialDrag(eventData);
					}
					MultiScrollItem currentItem = GetCurrentItem();
					if (currentItem != null && currentItem.HasScroll)
					{
						currentItem.LoopScrollRect.OnInitializePotentialDrag(eventData);
					}
				}
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1509))
			{
				WrappersManagerImpl.GetPatch(1509).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (!_initialized || !isActiveAndEnabled || _dragEventData != null || eventData.button != PointerEventData.InputButton.Left)
				{
					return;
				}
				int scrollRequestVersion = _scrollRequestVersion;
				_tabLineFollowContent = false;
				_tabLineTween?.Kill(complete: true);
				_tabViewTween?.Kill(complete: true);
				if (scrollRequestVersion == _scrollRequestVersion && isActiveAndEnabled)
				{
					_dragEventData = new PointerEventData(UnityEngine.EventSystems.EventSystem.current);
					UpdateDragEventData(eventData);
					_dragStartPosition = eventData.pressPosition;
					_directionConfirmed = false;
					_dispatchTarget = null;
					_selfDragging = false;
					if (_content != null)
					{
						_contentDragStartPosition = _content.anchoredPosition;
					}
					if (_hasTab)
					{
						_tabLineDragStartPosition = _tabLine.anchoredPosition;
					}
					_beforeScroll?.Invoke();
				}
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1511))
			{
				WrappersManagerImpl.GetPatch(1511).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (!_initialized || !isActiveAndEnabled || _dragEventData == null || eventData.button != PointerEventData.InputButton.Left || eventData.pointerId != _dragEventData.pointerId)
				{
					return;
				}
				UpdateDragEventData(eventData);
				if (!_directionConfirmed)
				{
					Vector2 vector = eventData.position - _dragStartPosition;
					if (vector.sqrMagnitude < 100f)
					{
						return;
					}
					_directionConfirmed = true;
					ScrollOrientation scrollOrientation = ((!(Mathf.Abs(vector.x) > Mathf.Abs(vector.y))) ? ScrollOrientation.Vertical : ScrollOrientation.Horizontal);
					MultiScrollItem currentItem = GetCurrentItem();
					if (currentItem != null && currentItem.HasScroll && currentItem.Direction == scrollOrientation && scrollOrientation != _selfDirection && currentItem.LoopScrollRect.IsActive() && currentItem.LoopScrollRect.canDrag && ((scrollOrientation == ScrollOrientation.Horizontal) ? currentItem.LoopScrollRect.horizontal : currentItem.LoopScrollRect.vertical))
					{
						_dispatchTarget = currentItem;
						LockDragAxes();
						_dispatchTarget.LoopScrollRect.OnBeginDrag(eventData);
					}
					else if (scrollOrientation == _selfDirection && _selfScrollRect != null && _selfScrollRect.IsActive() && ((_selfDirection == ScrollOrientation.Horizontal) ? _selfScrollRect.horizontal : _selfScrollRect.vertical))
					{
						_selfDragging = true;
						_tabLineFollowContent = true;
						LockDragAxes();
						_selfScrollRect.OnBeginDrag(eventData);
					}
				}
				if (_dispatchTarget != null && _dispatchTarget.LoopScrollRect != null)
				{
					_dispatchTarget.LoopScrollRect.OnDrag(eventData);
				}
				else if (_selfDragging && _selfScrollRect != null)
				{
					_selfScrollRect.OnDrag(eventData);
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1513))
			{
				WrappersManagerImpl.GetPatch(1513).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (!_initialized || _dragEventData == null || eventData.button != PointerEventData.InputButton.Left || eventData.pointerId != _dragEventData.pointerId)
				{
					return;
				}
				bool selfDragging = _selfDragging;
				EndDispatchedDrag(eventData);
				if (selfDragging)
				{
					Vector2 vector = eventData.position - _dragStartPosition;
					float num = ((_selfDirection == ScrollOrientation.Horizontal) ? vector.x : vector.y);
					int index = _currentIndex;
					if (Mathf.Abs(num) >= 10f)
					{
						int num2 = ((_selfDirection != ScrollOrientation.Horizontal) ? ((num > 0f) ? 1 : (-1)) : ((num < 0f) ? 1 : (-1)));
						index = Mathf.Clamp(_currentIndex + num2, 0, _items.Count - 1);
					}
					ScrollTabView(index, 0.1f, snapCurrent: true);
				}
			}
		}

		private void LockDragAxes()
		{
			if (WrappersManagerImpl.IsPatched(1512))
			{
				WrappersManagerImpl.GetPatch(1512).__Gen_Wrap_11(this);
			}
			else
			{
				if (_dragAxesLocked)
				{
					return;
				}
				_dragAxesLocked = true;
				if (_selfScrollRect != null)
				{
					_selfHorizontalBeforeDrag = _selfScrollRect.horizontal;
					_selfVerticalBeforeDrag = _selfScrollRect.vertical;
					_selfScrollRect.StopMovement();
					_selfScrollRect.horizontal = _selfDragging && _selfDirection == ScrollOrientation.Horizontal && _selfHorizontalBeforeDrag;
					_selfScrollRect.vertical = _selfDragging && _selfDirection == ScrollOrientation.Vertical && _selfVerticalBeforeDrag;
				}
				foreach (MultiScrollItem item in _items)
				{
					if (item != null && item.HasScroll)
					{
						_dragAxisStates.Add(new ScrollAxisState
						{
							ScrollRect = item.LoopScrollRect,
							Horizontal = item.LoopScrollRect.horizontal,
							Vertical = item.LoopScrollRect.vertical
						});
					}
				}
				foreach (ScrollAxisState dragAxisState in _dragAxisStates)
				{
					bool flag = _dispatchTarget != null && dragAxisState.ScrollRect == _dispatchTarget.LoopScrollRect;
					dragAxisState.ScrollRect.StopMovement();
					dragAxisState.ScrollRect.horizontal = flag && _dispatchTarget.Direction == ScrollOrientation.Horizontal && dragAxisState.Horizontal;
					dragAxisState.ScrollRect.vertical = flag && _dispatchTarget.Direction == ScrollOrientation.Vertical && dragAxisState.Vertical;
				}
			}
		}

		private void RestoreDragAxes()
		{
			if (WrappersManagerImpl.IsPatched(1500))
			{
				WrappersManagerImpl.GetPatch(1500).__Gen_Wrap_11(this);
			}
			else
			{
				if (!_dragAxesLocked)
				{
					return;
				}
				_dragAxesLocked = false;
				if (_selfScrollRect != null)
				{
					_selfScrollRect.horizontal = _selfHorizontalBeforeDrag;
					_selfScrollRect.vertical = _selfVerticalBeforeDrag;
				}
				foreach (ScrollAxisState dragAxisState in _dragAxisStates)
				{
					if (dragAxisState.ScrollRect != null)
					{
						dragAxisState.ScrollRect.horizontal = dragAxisState.Horizontal;
						dragAxisState.ScrollRect.vertical = dragAxisState.Vertical;
					}
				}
				_dragAxisStates.Clear();
			}
		}

		private void UpdateDragEventData(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1510))
			{
				WrappersManagerImpl.GetPatch(1510).__Gen_Wrap_12(this, eventData);
				return;
			}
			_dragEventData.pointerId = eventData.pointerId;
			_dragEventData.button = eventData.button;
			_dragEventData.position = eventData.position;
			_dragEventData.delta = eventData.delta;
			_dragEventData.pressPosition = eventData.pressPosition;
			_dragEventData.pointerPressRaycast = eventData.pointerPressRaycast;
			_dragEventData.pointerCurrentRaycast = eventData.pointerCurrentRaycast;
			_dragEventData.pointerDrag = eventData.pointerDrag;
			_dragEventData.dragging = eventData.dragging;
		}

		private void EndDispatchedDrag(PointerEventData endEventData = null)
		{
			if (WrappersManagerImpl.IsPatched(1499))
			{
				WrappersManagerImpl.GetPatch(1499).__Gen_Wrap_12(this, endEventData);
				return;
			}
			PointerEventData pointerEventData = endEventData ?? _dragEventData;
			MultiScrollItem dispatchTarget = _dispatchTarget;
			bool selfDragging = _selfDragging;
			_dragEventData = null;
			_dispatchTarget = null;
			_directionConfirmed = false;
			_selfDragging = false;
			_tabLineFollowContent = false;
			RestoreDragAxes();
			if (pointerEventData != null)
			{
				if (dispatchTarget != null && dispatchTarget.HasScroll)
				{
					dispatchTarget.LoopScrollRect.OnEndDrag(pointerEventData);
				}
				else if (selfDragging && _selfScrollRect != null)
				{
					_selfScrollRect.OnEndDrag(pointerEventData);
				}
			}
		}

		private void OnScroll(Vector2 normalizedPosition)
		{
			if (WrappersManagerImpl.IsPatched(1503))
			{
				WrappersManagerImpl.GetPatch(1503).__Gen_Wrap_23(this, normalizedPosition);
			}
			else if (_tabLineFollowContent && _hasTab && !(_content == null) && !(_childStep <= 0f))
			{
				Vector2 vector = _content.anchoredPosition - _contentDragStartPosition;
				Vector2 anchoredPosition = _tabLine.anchoredPosition;
				if (_selfDirection == ScrollOrientation.Horizontal)
				{
					anchoredPosition.x = _tabLineDragStartPosition.x - vector.x / _childStep * _tabLineStep;
				}
				else
				{
					anchoredPosition.y = _tabLineDragStartPosition.y - vector.y / _childStep * _tabLineStep;
				}
				_tabLine.anchoredPosition = anchoredPosition;
			}
		}

		public void ScrollToIndex(int index)
		{
			if (WrappersManagerImpl.IsPatched(1521))
			{
				WrappersManagerImpl.GetPatch(1521).__Gen_Wrap_18(this, index);
			}
			else
			{
				ScrollTabView(index, 0.3f);
			}
		}

		private void ScrollTabView(int index, float time, bool snapCurrent = false)
		{
			if (WrappersManagerImpl.IsPatched(1514))
			{
				WrappersManagerImpl.GetPatch(1514).__Gen_Wrap_284(this, index, time, snapCurrent);
				return;
			}
			int index2 = index;
			if (!_initialized || _items == null || index2 < 0 || index2 >= _items.Count || (index2 == _currentIndex && !snapCurrent))
			{
				return;
			}
			int num = ++_scrollRequestVersion;
			_tabLineFollowContent = false;
			_tabLineTween?.Kill(complete: true);
			_tabViewTween?.Kill(complete: true);
			bool tabChanged;
			Vector2 contentTarget;
			Vector2 tabLineTarget;
			if (num == _scrollRequestVersion)
			{
				if (_selfScrollRect != null)
				{
					_selfScrollRect.StopMovement();
				}
				tabChanged = index2 != _currentIndex;
				int num2 = index2 - _currentIndex;
				if (_selfDirection == ScrollOrientation.Horizontal)
				{
					_contentPagePosition.x -= (float)num2 * _childStep;
					_tabLinePagePosition.x += (float)num2 * _tabLineStep;
				}
				else
				{
					_contentPagePosition.y += (float)num2 * _childStep;
					_tabLinePagePosition.y -= (float)num2 * _tabLineStep;
				}
				_currentIndex = index2;
				contentTarget = _contentPagePosition;
				tabLineTarget = _tabLinePagePosition;
				if (_hasTab)
				{
					_tabLineTween = TweenAnchoredPosition(_tabLine, tabLineTarget, time);
				}
				if (_content != null)
				{
					_tabViewTween = TweenAnchoredPosition(_content, contentTarget, time);
					_tabViewTween.onComplete = OnScrollComplete;
				}
				else
				{
					OnScrollComplete();
				}
			}
			void OnScrollComplete()
			{
				_tabLineTween?.Kill(complete: true);
				_tabLineTween = null;
				_tabViewTween = null;
				if (_content != null)
				{
					_content.anchoredPosition = contentTarget;
				}
				if (_hasTab)
				{
					_tabLine.anchoredPosition = tabLineTarget;
				}
				if (_selfScrollRect != null)
				{
					_selfScrollRect.StopMovement();
				}
				if (tabChanged)
				{
					_onTabChanged?.Invoke(index2);
				}
			}
		}

		private static TweenerCore<Vector2, Vector2, VectorOptions> TweenAnchoredPosition(RectTransform rt, Vector2 target, float duration)
		{
			if (WrappersManagerImpl.IsPatched(1517))
			{
				return WrappersManagerImpl.GetPatch(1517).__Gen_Wrap_283(rt, target, duration);
			}
			RectTransform rt2 = rt;
			return DOTween.To(GetPosition, SetPosition, target, duration);
			Vector2 GetPosition()
			{
				return rt2.anchoredPosition;
			}
			void SetPosition(Vector2 position)
			{
				rt2.anchoredPosition = position;
			}
		}

		public void SetCurrentIndex(int index)
		{
			if (WrappersManagerImpl.IsPatched(1522))
			{
				WrappersManagerImpl.GetPatch(1522).__Gen_Wrap_18(this, index);
			}
			else
			{
				if (_currentIndex == index)
				{
					return;
				}
				_currentIndex = index;
				if (_initialized)
				{
					_scrollRequestVersion++;
					_tabLineFollowContent = false;
					_tabViewTween?.Kill();
					_tabLineTween?.Kill();
					_tabViewTween = null;
					_tabLineTween = null;
					if (_content != null)
					{
						_contentPagePosition = _content.anchoredPosition;
					}
					if (_hasTab)
					{
						_tabLinePagePosition = _tabLine.anchoredPosition;
					}
				}
			}
		}

		private MultiScrollItem GetCurrentItem()
		{
			if (WrappersManagerImpl.IsPatched(1508))
			{
				return WrappersManagerImpl.GetPatch(1508).__Gen_Wrap_281(this);
			}
			if (_items == null || _items.Count == 0)
			{
				return null;
			}
			if (_currentIndex < 0 || _currentIndex >= _items.Count)
			{
				return null;
			}
			return _items[_currentIndex];
		}
	}
}
