namespace UnityEngine.UI.YIUILoopScrollRect
{
	[AddComponentMenu("")]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	public abstract class LoopScrollRectBase : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
	{
		protected enum LoopScrollRectDirection
		{
			Vertical,
			Horizontal
		}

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

		public enum ScrollMode
		{
			ToStart,
			ToCenter,
			JustAppear
		}

		public enum ScrollCurve
		{
			Linear,
			EaseOutQuad
		}

		[CompilerGenerated]
		private sealed class <ScrollToCellCoroutine>d__143 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public LoopScrollRectBase <>4__this;

			public float speed;

			public int index;

			public ScrollMode mode;

			public float offset;

			public ScrollCurve curve;

			public Action action;

			private bool <needMoving>5__2;

			private float <totalDistance>5__3;

			private double <stepDis>5__4;

			private int <totalStep>5__5;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ScrollToCellCoroutine>d__143(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				LoopScrollRectBase loopScrollRectBase = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -1;
					if (!loopScrollRectBase.pauseScroll && !loopScrollRectBase.m_Dragging)
					{
						float num2 = 0f;
						if (index < loopScrollRectBase.itemTypeStart)
						{
							num2 = (0f - Time.deltaTime) * speed;
						}
						else if (index >= loopScrollRectBase.itemTypeEnd)
						{
							num2 = Time.deltaTime * speed;
						}
						else
						{
							loopScrollRectBase.m_ViewBounds = new Bounds(loopScrollRectBase.viewRect.rect.center, loopScrollRectBase.viewRect.rect.size);
							Bounds bounds4Item = loopScrollRectBase.GetBounds4Item(index);
							float num3 = 0f;
							if (mode == ScrollMode.ToStart)
							{
								if (loopScrollRectBase.direction != LoopScrollRectDirection.Vertical)
								{
									num3 = (loopScrollRectBase.reverseDirection ? (bounds4Item.max.x - loopScrollRectBase.m_ViewBounds.max.x) : (bounds4Item.min.x - loopScrollRectBase.m_ViewBounds.min.x));
								}
								else
								{
									num3 = (loopScrollRectBase.reverseDirection ? (loopScrollRectBase.m_ViewBounds.min.y - bounds4Item.min.y) : (loopScrollRectBase.m_ViewBounds.max.y - bounds4Item.max.y));
								}
							}
							else if (mode == ScrollMode.ToCenter)
							{
								num3 = loopScrollRectBase.GetDimension(loopScrollRectBase.m_ViewBounds.center - bounds4Item.center);
							}
							else
							{
								float dimension = loopScrollRectBase.GetDimension(loopScrollRectBase.m_ViewBounds.min - bounds4Item.min);
								float dimension2 = loopScrollRectBase.GetDimension(loopScrollRectBase.m_ViewBounds.max - bounds4Item.max);
								if (loopScrollRectBase.direction == LoopScrollRectDirection.Vertical)
								{
									if (dimension > 0f)
									{
										num3 = dimension;
									}
									else if (dimension2 < 0f)
									{
										num3 = dimension2;
									}
								}
								else if (dimension < 0f)
								{
									num3 = dimension;
								}
								else if (dimension2 > 0f)
								{
									num3 = dimension2;
								}
							}
							num3 += offset;
							if (<totalDistance>5__3 == 0f)
							{
								<totalDistance>5__3 = num3;
								<totalStep>5__5 = (int)((double)Math.Abs(<totalDistance>5__3) / <stepDis>5__4) + 1;
							}
							if (loopScrollRectBase.totalCount >= 0)
							{
								if (num3 > 0f && loopScrollRectBase.itemTypeEnd == loopScrollRectBase.totalCount)
								{
									bounds4Item = loopScrollRectBase.GetBounds4Item(loopScrollRectBase.totalCount - 1);
									if ((loopScrollRectBase.direction == LoopScrollRectDirection.Vertical && bounds4Item.min.y > loopScrollRectBase.m_ViewBounds.min.y) || (loopScrollRectBase.direction == LoopScrollRectDirection.Horizontal && bounds4Item.max.x < loopScrollRectBase.m_ViewBounds.max.x))
									{
										<needMoving>5__2 = false;
										goto IL_0595;
									}
								}
								else if (num3 < 0f && loopScrollRectBase.itemTypeStart == 0)
								{
									bounds4Item = loopScrollRectBase.GetBounds4Item(0);
									if ((loopScrollRectBase.direction == LoopScrollRectDirection.Vertical && bounds4Item.max.y < loopScrollRectBase.m_ViewBounds.max.y) || (loopScrollRectBase.direction == LoopScrollRectDirection.Horizontal && bounds4Item.min.x > loopScrollRectBase.m_ViewBounds.min.x))
									{
										<needMoving>5__2 = false;
										goto IL_0595;
									}
								}
							}
							float num4 = Time.deltaTime * speed;
							if (curve == ScrollCurve.EaseOutQuad)
							{
								int num5 = (int)((double)Math.Abs(<totalDistance>5__3 - num3) / <stepDis>5__4);
								float num6 = (float)num5 / (float)<totalStep>5__5;
								float num7 = num6 * (2f - num6);
								float num8 = (float)(num5 + 1) / (float)<totalStep>5__5;
								num4 = Math.Abs((num8 * (2f - num8) - num7) * <totalDistance>5__3);
							}
							if (Mathf.Abs(num3) < num4)
							{
								<needMoving>5__2 = false;
								num2 = num3;
							}
							else
							{
								num2 = Mathf.Sign(num3) * num4;
							}
						}
						if (num2 != 0f)
						{
							Vector2 vector = loopScrollRectBase.GetVector(num2);
							loopScrollRectBase.m_Content.anchoredPosition += vector;
							loopScrollRectBase.m_PrevPosition += vector;
							loopScrollRectBase.m_ContentStartPosition += vector;
							loopScrollRectBase.OnScrollToAction?.Invoke(vector);
							if (!<needMoving>5__2 && loopScrollRectBase.itemTypeEnd == loopScrollRectBase.totalCount && index == loopScrollRectBase.itemTypeEnd - 1 && loopScrollRectBase.m_Content.anchorMin.Equals(new Vector2(0f, 0f)) && loopScrollRectBase.m_Content.anchorMax.Equals(new Vector2(1f, 0f)))
							{
								Vector2 vector2 = -loopScrollRectBase.m_Content.anchoredPosition;
								loopScrollRectBase.m_Content.anchoredPosition += vector2;
								loopScrollRectBase.m_PrevPosition += vector2;
								loopScrollRectBase.m_ContentStartPosition += vector2;
							}
							loopScrollRectBase.UpdateBounds(updateItems: true);
						}
					}
				}
				else
				{
					<>1__state = -1;
					if (loopScrollRectBase.IsDragging())
					{
						return false;
					}
					<needMoving>5__2 = true;
					<totalDistance>5__3 = 0f;
					<stepDis>5__4 = 0.033 * (double)speed;
					<totalStep>5__5 = 0;
				}
				if (<needMoving>5__2)
				{
					<>2__current = null;
					<>1__state = 1;
					return true;
				}
				goto IL_0595;
				IL_0595:
				loopScrollRectBase.StopMovement();
				loopScrollRectBase.UpdatePrevData();
				action?.Invoke();
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[NonSerialized]
		[HideInInspector]
		public LoopScrollPrefabSource prefabSource;

		[Tooltip("Total count, negative means INFINITE mode")]
		public int totalCount;

		[NonSerialized]
		[HideInInspector]
		public LoopScrollSizeHelper sizeHelper;

		protected float threshold;

		[Tooltip("Reverse direction for dragging")]
		public bool reverseDirection;

		protected int itemTypeStart;

		protected int itemTypeEnd;

		public Action<PointerEventData> OnEndDragAction;

		public Action<PointerEventData> OnDragAction;

		public Action<PointerEventData> OnBeginDragAction;

		public Action<Vector2> OnScrollToAction;

		[NonSerialized]
		public bool canDrag = true;

		[NonSerialized]
		public bool pauseScroll;

		protected LoopScrollRectDirection direction = LoopScrollRectDirection.Horizontal;

		private bool m_ContentSpaceInit;

		private float m_ContentSpacing;

		protected float m_ContentLeftPadding;

		protected float m_ContentRightPadding;

		protected float m_ContentTopPadding;

		protected float m_ContentBottomPadding;

		protected GridLayoutGroup m_GridLayout;

		private bool m_ContentConstraintCountInit;

		private int m_ContentConstraintCount;

		private GridLayoutGroup m_FlexibleGrid;

		[SerializeField]
		protected RectTransform m_Content;

		[SerializeField]
		private bool m_Horizontal = true;

		[SerializeField]
		private bool m_Vertical = true;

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

		protected Vector2 m_ContentStartPosition = Vector2.zero;

		private RectTransform m_ViewRect;

		protected Bounds m_ContentBounds;

		private Bounds m_ViewBounds;

		private Vector2 m_Velocity;

		private bool m_Dragging;

		private bool m_Scrolling;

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

		protected int deletedItemTypeStart;

		protected int deletedItemTypeEnd;

		private readonly Vector3[] m_Corners = new Vector3[4];

		protected float contentSpacing
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(617))
				{
					return WrappersManagerImpl.GetPatch(617).__Gen_Wrap_15(this);
				}
				if (m_ContentSpaceInit)
				{
					return m_ContentSpacing;
				}
				m_ContentSpaceInit = true;
				m_ContentSpacing = 0f;
				if (m_Content != null)
				{
					HorizontalOrVerticalLayoutGroup component = m_Content.GetComponent<HorizontalOrVerticalLayoutGroup>();
					if (component != null)
					{
						m_ContentSpacing = component.spacing;
						m_ContentLeftPadding = component.padding.left;
						m_ContentRightPadding = component.padding.right;
						m_ContentTopPadding = component.padding.top;
						m_ContentBottomPadding = component.padding.bottom;
					}
					m_GridLayout = m_Content.GetComponent<GridLayoutGroup>();
					if (m_GridLayout != null)
					{
						m_ContentSpacing = GetAbsDimension(m_GridLayout.spacing);
						m_ContentLeftPadding = m_GridLayout.padding.left;
						m_ContentRightPadding = m_GridLayout.padding.right;
						m_ContentTopPadding = m_GridLayout.padding.top;
						m_ContentBottomPadding = m_GridLayout.padding.bottom;
					}
				}
				return m_ContentSpacing;
			}
		}

		protected int contentConstraintCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(608))
				{
					return WrappersManagerImpl.GetPatch(608).__Gen_Wrap_88(this);
				}
				if (m_ContentConstraintCountInit)
				{
					if (!(m_FlexibleGrid != null))
					{
						return m_ContentConstraintCount;
					}
					return GetFlexibleConstraintCount(m_FlexibleGrid);
				}
				m_ContentConstraintCountInit = true;
				m_ContentConstraintCount = 1;
				if (m_Content != null)
				{
					GridLayoutGroup component = m_Content.GetComponent<GridLayoutGroup>();
					if (component != null)
					{
						m_ContentConstraintCount = component.constraintCount;
						if (component.constraint == GridLayoutGroup.Constraint.Flexible)
						{
							m_FlexibleGrid = component;
							return GetFlexibleConstraintCount(component);
						}
					}
				}
				return m_ContentConstraintCount;
			}
		}

		protected int StartLine
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(607))
				{
					return WrappersManagerImpl.GetPatch(607).__Gen_Wrap_88(this);
				}
				return Mathf.CeilToInt((float)itemTypeStart / (float)contentConstraintCount);
			}
		}

		protected int CurrentLines
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(611))
				{
					return WrappersManagerImpl.GetPatch(611).__Gen_Wrap_88(this);
				}
				return Mathf.CeilToInt((float)(itemTypeEnd - itemTypeStart) / (float)contentConstraintCount);
			}
		}

		protected int TotalLines
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(613))
				{
					return WrappersManagerImpl.GetPatch(613).__Gen_Wrap_88(this);
				}
				return Mathf.CeilToInt((float)totalCount / (float)contentConstraintCount);
			}
		}

		public RectTransform content
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(650))
				{
					return WrappersManagerImpl.GetPatch(650).__Gen_Wrap_14(this);
				}
				return m_Content;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(651))
				{
					WrappersManagerImpl.GetPatch(651).__Gen_Wrap_12(this, value);
				}
				else
				{
					m_Content = value;
				}
			}
		}

		public bool horizontal
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(652))
				{
					return WrappersManagerImpl.GetPatch(652).__Gen_Wrap_21(this);
				}
				return m_Horizontal;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(653))
				{
					WrappersManagerImpl.GetPatch(653).__Gen_Wrap_22(this, value);
				}
				else
				{
					m_Horizontal = value;
				}
			}
		}

		public bool vertical
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(654))
				{
					return WrappersManagerImpl.GetPatch(654).__Gen_Wrap_21(this);
				}
				return m_Vertical;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(655))
				{
					WrappersManagerImpl.GetPatch(655).__Gen_Wrap_22(this, value);
				}
				else
				{
					m_Vertical = value;
				}
			}
		}

		public MovementType movementType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(656))
				{
					return WrappersManagerImpl.GetPatch(656).__Gen_Wrap_194(this);
				}
				return m_MovementType;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(657))
				{
					WrappersManagerImpl.GetPatch(657).__Gen_Wrap_195(this, value);
				}
				else
				{
					m_MovementType = value;
				}
			}
		}

		public float elasticity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(658))
				{
					return WrappersManagerImpl.GetPatch(658).__Gen_Wrap_15(this);
				}
				return m_Elasticity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(659))
				{
					WrappersManagerImpl.GetPatch(659).__Gen_Wrap_16(this, value);
				}
				else
				{
					m_Elasticity = value;
				}
			}
		}

		public bool inertia
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(660))
				{
					return WrappersManagerImpl.GetPatch(660).__Gen_Wrap_21(this);
				}
				return m_Inertia;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(661))
				{
					WrappersManagerImpl.GetPatch(661).__Gen_Wrap_22(this, value);
				}
				else
				{
					m_Inertia = value;
				}
			}
		}

		public float decelerationRate
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(662))
				{
					return WrappersManagerImpl.GetPatch(662).__Gen_Wrap_15(this);
				}
				return m_DecelerationRate;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(663))
				{
					WrappersManagerImpl.GetPatch(663).__Gen_Wrap_16(this, value);
				}
				else
				{
					m_DecelerationRate = value;
				}
			}
		}

		public float scrollSensitivity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(664))
				{
					return WrappersManagerImpl.GetPatch(664).__Gen_Wrap_15(this);
				}
				return m_ScrollSensitivity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(665))
				{
					WrappersManagerImpl.GetPatch(665).__Gen_Wrap_16(this, value);
				}
				else
				{
					m_ScrollSensitivity = value;
				}
			}
		}

		public RectTransform viewport
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(666))
				{
					return WrappersManagerImpl.GetPatch(666).__Gen_Wrap_14(this);
				}
				return m_Viewport;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(667))
				{
					WrappersManagerImpl.GetPatch(667).__Gen_Wrap_12(this, value);
					return;
				}
				m_Viewport = value;
				SetDirtyCaching();
			}
		}

		public Scrollbar horizontalScrollbar
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(670))
				{
					return WrappersManagerImpl.GetPatch(670).__Gen_Wrap_196(this);
				}
				return m_HorizontalScrollbar;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(671))
				{
					WrappersManagerImpl.GetPatch(671).__Gen_Wrap_12(this, value);
					return;
				}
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
				if (WrappersManagerImpl.IsPatched(682))
				{
					return WrappersManagerImpl.GetPatch(682).__Gen_Wrap_196(this);
				}
				return m_VerticalScrollbar;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(683))
				{
					WrappersManagerImpl.GetPatch(683).__Gen_Wrap_12(this, value);
					return;
				}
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
				if (WrappersManagerImpl.IsPatched(685))
				{
					return WrappersManagerImpl.GetPatch(685).__Gen_Wrap_202(this);
				}
				return m_HorizontalScrollbarVisibility;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(686))
				{
					WrappersManagerImpl.GetPatch(686).__Gen_Wrap_203(this, value);
					return;
				}
				m_HorizontalScrollbarVisibility = value;
				SetDirtyCaching();
			}
		}

		public ScrollbarVisibility verticalScrollbarVisibility
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(687))
				{
					return WrappersManagerImpl.GetPatch(687).__Gen_Wrap_202(this);
				}
				return m_VerticalScrollbarVisibility;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(688))
				{
					WrappersManagerImpl.GetPatch(688).__Gen_Wrap_203(this, value);
					return;
				}
				m_VerticalScrollbarVisibility = value;
				SetDirtyCaching();
			}
		}

		public float horizontalScrollbarSpacing
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(689))
				{
					return WrappersManagerImpl.GetPatch(689).__Gen_Wrap_15(this);
				}
				return m_HorizontalScrollbarSpacing;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(690))
				{
					WrappersManagerImpl.GetPatch(690).__Gen_Wrap_16(this, value);
					return;
				}
				m_HorizontalScrollbarSpacing = value;
				SetDirty();
			}
		}

		public float verticalScrollbarSpacing
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(692))
				{
					return WrappersManagerImpl.GetPatch(692).__Gen_Wrap_15(this);
				}
				return m_VerticalScrollbarSpacing;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(693))
				{
					WrappersManagerImpl.GetPatch(693).__Gen_Wrap_16(this, value);
					return;
				}
				m_VerticalScrollbarSpacing = value;
				SetDirty();
			}
		}

		public ScrollRectEvent onValueChanged
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(694))
				{
					return WrappersManagerImpl.GetPatch(694).__Gen_Wrap_204(this);
				}
				return m_OnValueChanged;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(695))
				{
					WrappersManagerImpl.GetPatch(695).__Gen_Wrap_12(this, value);
				}
				else
				{
					m_OnValueChanged = value;
				}
			}
		}

		protected RectTransform viewRect
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(676))
				{
					return WrappersManagerImpl.GetPatch(676).__Gen_Wrap_14(this);
				}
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
				if (WrappersManagerImpl.IsPatched(696))
				{
					return WrappersManagerImpl.GetPatch(696).__Gen_Wrap_17(this);
				}
				return m_Velocity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(697))
				{
					WrappersManagerImpl.GetPatch(697).__Gen_Wrap_23(this, value);
				}
				else
				{
					m_Velocity = value;
				}
			}
		}

		private RectTransform rectTransform
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(669))
				{
					return WrappersManagerImpl.GetPatch(669).__Gen_Wrap_14(this);
				}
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
				if (WrappersManagerImpl.IsPatched(744))
				{
					return WrappersManagerImpl.GetPatch(744).__Gen_Wrap_17(this);
				}
				return new Vector2(horizontalNormalizedPosition, verticalNormalizedPosition);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(749))
				{
					WrappersManagerImpl.GetPatch(749).__Gen_Wrap_23(this, value);
					return;
				}
				SetNormalizedPosition(value.x, 0);
				SetNormalizedPosition(value.y, 1);
			}
		}

		public float horizontalNormalizedPosition
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(718))
				{
					return WrappersManagerImpl.GetPatch(718).__Gen_Wrap_15(this);
				}
				UpdateBounds();
				if (totalCount > 0 && itemTypeEnd > itemTypeStart)
				{
					GetHorizonalOffsetAndSize(out var totalSize, out var offset);
					if (totalSize <= m_ViewBounds.size.x)
					{
						return (m_ViewBounds.min.x > offset) ? 1 : 0;
					}
					return (m_ViewBounds.min.x - offset) / (totalSize - m_ViewBounds.size.x);
				}
				return 0.5f;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(750))
				{
					WrappersManagerImpl.GetPatch(750).__Gen_Wrap_16(this, value);
				}
				else
				{
					SetNormalizedPosition(value, 0);
				}
			}
		}

		public float verticalNormalizedPosition
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(719))
				{
					return WrappersManagerImpl.GetPatch(719).__Gen_Wrap_15(this);
				}
				UpdateBounds();
				if (totalCount > 0 && itemTypeEnd > itemTypeStart)
				{
					GetVerticalOffsetAndSize(out var totalSize, out var offset);
					if (totalSize <= m_ViewBounds.size.y)
					{
						return (offset > m_ViewBounds.max.y) ? 1 : 0;
					}
					return (offset - m_ViewBounds.max.y) / (totalSize - m_ViewBounds.size.y);
				}
				return 0.5f;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(751))
				{
					WrappersManagerImpl.GetPatch(751).__Gen_Wrap_16(this, value);
				}
				else
				{
					SetNormalizedPosition(value, 1);
				}
			}
		}

		private bool hScrollingNeeded
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(748))
				{
					return WrappersManagerImpl.GetPatch(748).__Gen_Wrap_21(this);
				}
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
				if (WrappersManagerImpl.IsPatched(746))
				{
					return WrappersManagerImpl.GetPatch(746).__Gen_Wrap_21(this);
				}
				if (Application.isPlaying)
				{
					return m_ContentBounds.size.y > m_ViewBounds.size.y + 0.01f;
				}
				return true;
			}
		}

		public virtual float minWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(755))
				{
					return WrappersManagerImpl.GetPatch(755).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		public virtual float preferredWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(756))
				{
					return WrappersManagerImpl.GetPatch(756).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		public virtual float flexibleWidth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(757))
				{
					return WrappersManagerImpl.GetPatch(757).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		public virtual float minHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(758))
				{
					return WrappersManagerImpl.GetPatch(758).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		public virtual float preferredHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(759))
				{
					return WrappersManagerImpl.GetPatch(759).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		public virtual float flexibleHeight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(760))
				{
					return WrappersManagerImpl.GetPatch(760).__Gen_Wrap_15(this);
				}
				return -1f;
			}
		}

		public virtual int layoutPriority
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(761))
				{
					return WrappersManagerImpl.GetPatch(761).__Gen_Wrap_88(this);
				}
				return -1;
			}
		}

		protected abstract float GetSize(RectTransform item, bool includeSpacing = true);

		protected abstract float GetDimension(Vector2 vector);

		protected abstract float GetAbsDimension(Vector2 vector);

		protected abstract Vector2 GetVector(float value);

		private int GetFlexibleConstraintCount(GridLayoutGroup grid)
		{
			if (WrappersManagerImpl.IsPatched(609))
			{
				return WrappersManagerImpl.GetPatch(609).__Gen_Wrap_53(this, grid);
			}
			Vector2 size = m_Content.rect.size;
			bool flag = direction == LoopScrollRectDirection.Vertical;
			float num = (flag ? (size.x - (float)grid.padding.horizontal) : (size.y - (float)grid.padding.vertical));
			float num2 = (flag ? grid.cellSize.x : grid.cellSize.y);
			float num3 = (flag ? grid.spacing.x : grid.spacing.y);
			if (num <= 0f || num2 + num3 <= 0f)
			{
				return Mathf.Max(1, m_ContentConstraintCount);
			}
			return Mathf.Max(1, Mathf.FloorToInt((num + num3 + 0.001f) / (num2 + num3)));
		}

		protected virtual bool UpdateItems(ref Bounds viewBounds, ref Bounds contentBounds)
		{
			if (WrappersManagerImpl.IsPatched(649))
			{
				return WrappersManagerImpl.GetPatch(649).__Gen_Wrap_193(this, ref viewBounds, ref contentBounds);
			}
			return false;
		}

		public void ClearCells()
		{
			if (WrappersManagerImpl.IsPatched(698))
			{
				WrappersManagerImpl.GetPatch(698).__Gen_Wrap_11(this);
			}
			else if (Application.isPlaying)
			{
				itemTypeStart = 0;
				itemTypeEnd = 0;
				totalCount = 0;
				deletedItemTypeStart = 0;
				deletedItemTypeEnd = 0;
				for (int num = m_Content.childCount - 1; num >= 0; num--)
				{
					prefabSource.ReturnObject(m_Content.GetChild(num));
				}
			}
		}

		public int GetFirstItem(out float offset)
		{
			if (WrappersManagerImpl.IsPatched(699))
			{
				return WrappersManagerImpl.GetPatch(699).__Gen_Wrap_205(this, out offset);
			}
			if (direction == LoopScrollRectDirection.Vertical)
			{
				offset = m_ViewBounds.max.y - m_ContentBounds.max.y;
			}
			else
			{
				offset = m_ContentBounds.min.x - m_ViewBounds.min.x;
			}
			int num = 0;
			if (itemTypeEnd > itemTypeStart)
			{
				float size = GetSize(m_Content.GetChild(0) as RectTransform, includeSpacing: false);
				while (size + offset <= 0f && itemTypeStart + num + contentConstraintCount < itemTypeEnd)
				{
					offset += size;
					num += contentConstraintCount;
					size = GetSize(m_Content.GetChild(num) as RectTransform);
				}
			}
			return num + itemTypeStart;
		}

		public int GetLastItem(out float offset)
		{
			if (WrappersManagerImpl.IsPatched(700))
			{
				return WrappersManagerImpl.GetPatch(700).__Gen_Wrap_205(this, out offset);
			}
			if (direction == LoopScrollRectDirection.Vertical)
			{
				offset = m_ContentBounds.min.y - m_ViewBounds.min.y;
			}
			else
			{
				offset = m_ViewBounds.max.x - m_ContentBounds.max.x;
			}
			int num = 0;
			if (itemTypeEnd > itemTypeStart)
			{
				int childCount = m_Content.childCount;
				float size = GetSize(m_Content.GetChild(childCount - num - 1) as RectTransform, includeSpacing: false);
				while (size + offset <= 0f && itemTypeStart < itemTypeEnd - num - contentConstraintCount)
				{
					offset += size;
					num += contentConstraintCount;
					size = GetSize(m_Content.GetChild(childCount - num - 1) as RectTransform);
				}
			}
			offset = 0f - offset;
			return itemTypeEnd - num - 1;
		}

		public void ScrollToCell(int index, float speed, float offset = 0f, ScrollMode mode = ScrollMode.ToStart, ScrollCurve curve = ScrollCurve.Linear)
		{
			if (WrappersManagerImpl.IsPatched(701))
			{
				WrappersManagerImpl.GetPatch(701).__Gen_Wrap_208(this, index, speed, offset, mode, curve);
			}
			else
			{
				if (IsDragging())
				{
					return;
				}
				if (index < 0)
				{
					if (totalCount + index < 0)
					{
						Debug.LogErrorFormat("invalid index {0}", index);
						return;
					}
					index = totalCount + index;
				}
				else if (index >= totalCount)
				{
					index = totalCount - 1;
				}
				if (speed <= 0f)
				{
					Debug.LogErrorFormat("invalid speed {0}", speed);
					return;
				}
				StopAllCoroutines();
				if (isActiveAndEnabled)
				{
					StartCoroutine(ScrollToCellCoroutine(index, speed, offset, mode, null, curve));
				}
			}
		}

		public void ScrollToCellWithinTime(int index, float time, float offset = 0f, ScrollMode mode = ScrollMode.ToStart, Action action = null, ScrollCurve curve = ScrollCurve.Linear)
		{
			if (WrappersManagerImpl.IsPatched(713))
			{
				WrappersManagerImpl.GetPatch(713).__Gen_Wrap_209(this, index, time, offset, mode, action, curve);
				return;
			}
			if (totalCount >= 0 && (index < 0 || index >= totalCount))
			{
				Debug.LogErrorFormat("invalid index {0}", index);
				return;
			}
			if (time <= 0f)
			{
				Debug.LogErrorFormat("invalid time {0}", time);
				return;
			}
			if (mode == ScrollMode.JustAppear)
			{
				Debug.LogErrorFormat("scroll mode {0} not supported yet.", mode);
				return;
			}
			StopAllCoroutines();
			float num = 0f;
			float offset2 = 0f;
			int num2 = (reverseDirection ? GetLastItem(out offset2) : GetFirstItem(out offset2));
			int num3 = index / contentConstraintCount;
			int num4 = num2 / contentConstraintCount;
			if (num3 == num4)
			{
				num = 0f - offset2;
			}
			else if (sizeHelper != null)
			{
				num = GetDimension(sizeHelper.GetItemsSize(num2) - sizeHelper.GetItemsSize(index)) + contentSpacing * (float)(num4 - num3 - 1);
				num -= offset2;
			}
			else
			{
				num = (GetAbsDimension(m_ContentBounds.size) - contentSpacing * (float)(CurrentLines - 1)) / (float)CurrentLines * (float)(num4 - num3) + contentSpacing * (float)(num4 - num3 - 1);
				num -= offset2;
			}
			num += offset;
			if (mode == ScrollMode.ToCenter)
			{
				float absDimension = GetAbsDimension(viewRect.rect.size);
				if (sizeHelper != null)
				{
					absDimension -= GetDimension(sizeHelper.GetItemsSize(index));
				}
				else
				{
					float num5 = (GetAbsDimension(m_ContentBounds.size) - contentSpacing * (float)(CurrentLines - 1)) / (float)CurrentLines;
					absDimension -= num5;
				}
				num += absDimension * 0.5f;
			}
			StartCoroutine(ScrollToCellCoroutine(index, Mathf.Abs(num) / time, offset, mode, action, curve));
		}

		[IteratorStateMachine(typeof(<ScrollToCellCoroutine>d__143))]
		private IEnumerator ScrollToCellCoroutine(int index, float speed, float offset, ScrollMode mode, Action action = null, ScrollCurve curve = ScrollCurve.Linear)
		{
			if (WrappersManagerImpl.IsPatched(703))
			{
				return WrappersManagerImpl.GetPatch(703).__Gen_Wrap_207(this, index, speed, offset, mode, action, curve);
			}
			return new <ScrollToCellCoroutine>d__143(0)
			{
				<>4__this = this,
				index = index,
				speed = speed,
				offset = offset,
				mode = mode,
				action = action,
				curve = curve
			};
		}

		public void SetOnScrollToCB(Action<Vector2> action)
		{
			if (WrappersManagerImpl.IsPatched(714))
			{
				WrappersManagerImpl.GetPatch(714).__Gen_Wrap_12(this, action);
			}
			else
			{
				OnScrollToAction = action;
			}
		}

		public void ScrollToCellImmediately(int index)
		{
			if (WrappersManagerImpl.IsPatched(715))
			{
				WrappersManagerImpl.GetPatch(715).__Gen_Wrap_18(this, index);
			}
			else if (totalCount >= 0 && (index < 0 || index >= totalCount))
			{
				Debug.LogErrorFormat("invalid index {0}", index);
			}
			else
			{
				StopAllCoroutines();
				RefillCells(index);
			}
		}

		protected abstract void ProvideData(Transform transform, int index);

		protected virtual void ReleaseData(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(623))
			{
				WrappersManagerImpl.GetPatch(623).__Gen_Wrap_12(this, transform);
			}
		}

		public void RefreshCells()
		{
			if (WrappersManagerImpl.IsPatched(720))
			{
				WrappersManagerImpl.GetPatch(720).__Gen_Wrap_11(this);
			}
			else
			{
				if (!Application.isPlaying || !isActiveAndEnabled)
				{
					return;
				}
				itemTypeEnd = itemTypeStart;
				for (int i = 0; i < m_Content.childCount; i++)
				{
					if (itemTypeEnd < totalCount || totalCount < 0)
					{
						ReleaseData(m_Content.GetChild(i));
						ProvideData(m_Content.GetChild(i), itemTypeEnd);
						itemTypeEnd++;
					}
					else
					{
						prefabSource.ReturnObject(m_Content.GetChild(i));
						i--;
					}
				}
				UpdateBounds(updateItems: true);
				UpdateScrollbars(Vector2.zero);
			}
		}

		public void RefillCellsFromEnd(int endItem = 0, float contentOffset = 0f)
		{
			if (WrappersManagerImpl.IsPatched(721))
			{
				WrappersManagerImpl.GetPatch(721).__Gen_Wrap_210(this, endItem, contentOffset);
			}
			else
			{
				if (!Application.isPlaying)
				{
					return;
				}
				itemTypeEnd = (reverseDirection ? endItem : (totalCount - endItem));
				itemTypeStart = itemTypeEnd;
				if (totalCount >= 0 && itemTypeStart % contentConstraintCount != 0)
				{
					itemTypeStart = itemTypeStart / contentConstraintCount * contentConstraintCount;
				}
				ReturnToTempPool(!reverseDirection, m_Content.childCount);
				float num = GetAbsDimension(viewRect.rect.size) + contentOffset;
				float num2 = 0f;
				bool flag = true;
				if (itemTypeStart < itemTypeEnd)
				{
					itemTypeEnd = itemTypeStart;
					float num3 = (reverseDirection ? NewItemAtStart(!flag) : NewItemAtEnd(!flag));
					if (num3 >= 0f)
					{
						flag = false;
						num2 += num3;
					}
				}
				float num4;
				for (; num > num2; num2 += num4)
				{
					num4 = (reverseDirection ? NewItemAtEnd(!flag) : NewItemAtStart(!flag));
					if (num4 < 0f)
					{
						break;
					}
					flag = false;
				}
				float num5;
				for (; num > num2; num2 += num5)
				{
					num5 = (reverseDirection ? NewItemAtStart(!flag) : NewItemAtEnd(!flag));
					if (num5 < 0f)
					{
						break;
					}
					flag = false;
				}
				Vector2 anchoredPosition = m_Content.anchoredPosition;
				float absDimension = GetAbsDimension(new Vector2(m_ContentLeftPadding + m_ContentRightPadding, m_ContentTopPadding + m_ContentBottomPadding));
				float num6 = Mathf.Max(0f, num2 + absDimension - num);
				if (direction == LoopScrollRectDirection.Vertical)
				{
					anchoredPosition.y = (reverseDirection ? (0f - num6) : num6);
				}
				else
				{
					anchoredPosition.x = (reverseDirection ? num6 : (0f - num6));
				}
				m_Content.anchoredPosition = anchoredPosition;
				m_ContentStartPosition = anchoredPosition;
				ClearTempPool();
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
				Canvas.ForceUpdateCanvases();
				UpdateBounds();
				UpdateScrollbars(Vector2.zero);
				StopMovement();
				UpdatePrevData();
			}
		}

		public void RefillCells(int startItem = 0, float contentOffset = 0f)
		{
			if (WrappersManagerImpl.IsPatched(716))
			{
				WrappersManagerImpl.GetPatch(716).__Gen_Wrap_210(this, startItem, contentOffset);
			}
			else
			{
				if (!Application.isPlaying)
				{
					return;
				}
				itemTypeStart = (reverseDirection ? (totalCount - startItem) : startItem);
				if (totalCount >= 0 && itemTypeStart % contentConstraintCount != 0)
				{
					itemTypeStart = itemTypeStart / contentConstraintCount * contentConstraintCount;
				}
				itemTypeEnd = itemTypeStart;
				ReturnToTempPool(reverseDirection, m_Content.childCount);
				float num = GetAbsDimension(viewRect.rect.size) + contentOffset;
				float num2 = 0f;
				bool flag = true;
				float num3;
				for (; num > num2; num2 += num3)
				{
					num3 = (reverseDirection ? NewItemAtStart(!flag) : NewItemAtEnd(!flag));
					if (num3 < 0f)
					{
						break;
					}
					flag = false;
				}
				float num4;
				for (; num > num2; num2 += num4)
				{
					num4 = (reverseDirection ? NewItemAtEnd(!flag) : NewItemAtStart(!flag));
					if (num4 < 0f)
					{
						break;
					}
					flag = false;
				}
				Vector2 anchoredPosition = m_Content.anchoredPosition;
				if (direction == LoopScrollRectDirection.Vertical)
				{
					anchoredPosition.y = (reverseDirection ? (0f - contentOffset) : contentOffset);
				}
				else
				{
					anchoredPosition.x = (reverseDirection ? contentOffset : (0f - contentOffset));
				}
				m_Content.anchoredPosition = anchoredPosition;
				m_ContentStartPosition = anchoredPosition;
				ClearTempPool();
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
				Canvas.ForceUpdateCanvases();
				UpdateBounds();
				UpdateScrollbars(Vector2.zero);
				StopMovement();
				UpdatePrevData();
			}
		}

		protected float NewItemAtStart(bool includeSpacing = true)
		{
			if (WrappersManagerImpl.IsPatched(640))
			{
				return WrappersManagerImpl.GetPatch(640).__Gen_Wrap_192(this, includeSpacing);
			}
			if (totalCount >= 0 && itemTypeStart - contentConstraintCount < 0)
			{
				return -1f;
			}
			float num = 0f;
			for (int i = 0; i < contentConstraintCount; i++)
			{
				itemTypeStart--;
				RectTransform fromTempPool = GetFromTempPool(itemTypeStart);
				fromTempPool.SetSiblingIndex(deletedItemTypeStart);
				num = Mathf.Max(GetSize(fromTempPool, includeSpacing), num);
			}
			threshold = Mathf.Max(threshold, num * 1.5f);
			if (num > 0f)
			{
				m_HasRebuiltLayout = false;
				if (!reverseDirection)
				{
					Vector2 vector = GetVector(num);
					m_Content.anchoredPosition += vector;
					m_PrevPosition += vector;
					m_ContentStartPosition += vector;
				}
			}
			return num;
		}

		protected float DeleteItemAtStart()
		{
			if (WrappersManagerImpl.IsPatched(642))
			{
				return WrappersManagerImpl.GetPatch(642).__Gen_Wrap_15(this);
			}
			if ((m_Dragging || m_Velocity != Vector2.zero) && totalCount >= 0 && itemTypeEnd >= totalCount - contentConstraintCount)
			{
				return 0f;
			}
			int num = m_Content.childCount - deletedItemTypeStart - deletedItemTypeEnd;
			if (num == 0)
			{
				return 0f;
			}
			float num2 = 0f;
			for (int i = 0; i < contentConstraintCount; i++)
			{
				RectTransform item = m_Content.GetChild(deletedItemTypeStart) as RectTransform;
				num2 = Mathf.Max(GetSize(item), num2);
				ReturnToTempPool(fromStart: true);
				num--;
				itemTypeStart++;
				if (num == 0)
				{
					break;
				}
			}
			if (num2 > 0f)
			{
				m_HasRebuiltLayout = false;
				if (!reverseDirection)
				{
					Vector2 vector = GetVector(num2);
					m_Content.anchoredPosition -= vector;
					m_PrevPosition -= vector;
					m_ContentStartPosition -= vector;
				}
			}
			return num2;
		}

		public float NewItemAtEnd(bool includeSpacing = true, bool keepViewPos = true)
		{
			if (WrappersManagerImpl.IsPatched(639))
			{
				return WrappersManagerImpl.GetPatch(639).__Gen_Wrap_191(this, includeSpacing, keepViewPos);
			}
			if (totalCount >= 0 && itemTypeEnd >= totalCount)
			{
				return -1f;
			}
			float num = 0f;
			int num2 = m_Content.childCount - deletedItemTypeStart - deletedItemTypeEnd;
			int num3 = contentConstraintCount - num2 % contentConstraintCount;
			for (int i = 0; i < num3; i++)
			{
				RectTransform fromTempPool = GetFromTempPool(itemTypeEnd);
				fromTempPool.SetSiblingIndex(m_Content.childCount - deletedItemTypeEnd - 1);
				num = Mathf.Max(GetSize(fromTempPool, includeSpacing), num);
				itemTypeEnd++;
				if (totalCount >= 0 && itemTypeEnd >= totalCount)
				{
					break;
				}
			}
			threshold = Mathf.Max(threshold, num * 1.5f);
			if (num > 0f)
			{
				m_HasRebuiltLayout = false;
				if (keepViewPos && reverseDirection)
				{
					Vector2 vector = GetVector(num);
					m_Content.anchoredPosition -= vector;
					m_PrevPosition -= vector;
					m_ContentStartPosition -= vector;
				}
			}
			return num;
		}

		protected float DeleteItemAtEnd()
		{
			if (WrappersManagerImpl.IsPatched(641))
			{
				return WrappersManagerImpl.GetPatch(641).__Gen_Wrap_15(this);
			}
			if ((m_Dragging || m_Velocity != Vector2.zero) && totalCount >= 0 && itemTypeStart < contentConstraintCount)
			{
				return 0f;
			}
			int num = m_Content.childCount - deletedItemTypeStart - deletedItemTypeEnd;
			if (num == 0)
			{
				return 0f;
			}
			float num2 = 0f;
			for (int i = 0; i < contentConstraintCount; i++)
			{
				RectTransform item = m_Content.GetChild(m_Content.childCount - deletedItemTypeEnd - 1) as RectTransform;
				num2 = Mathf.Max(GetSize(item), num2);
				ReturnToTempPool(fromStart: false);
				num--;
				itemTypeEnd--;
				if (itemTypeEnd % contentConstraintCount == 0 || num == 0)
				{
					break;
				}
			}
			if (num2 > 0f)
			{
				m_HasRebuiltLayout = false;
				if (reverseDirection)
				{
					Vector2 vector = GetVector(num2);
					m_Content.anchoredPosition += vector;
					m_PrevPosition += vector;
					m_ContentStartPosition += vector;
				}
			}
			return num2;
		}

		protected abstract RectTransform GetFromTempPool(int itemIdx);

		protected abstract void ReturnToTempPool(bool fromStart, int count = 1);

		protected abstract void ClearTempPool();

		[Obsolete("SrollToCell(int, float) has been renamed to ScrollToCell(int, float).")]
		public void SrollToCell(int index, float speed)
		{
			if (WrappersManagerImpl.IsPatched(722))
			{
				WrappersManagerImpl.GetPatch(722).__Gen_Wrap_210(this, index, speed);
			}
			else
			{
				ScrollToCell(index, speed);
			}
		}

		[Obsolete("SrollToCellWithinTime(int, float) has been renamed to ScrollToCellWithinTime(int, float).")]
		public void SrollToCellWithinTime(int index, float time)
		{
			if (WrappersManagerImpl.IsPatched(723))
			{
				WrappersManagerImpl.GetPatch(723).__Gen_Wrap_210(this, index, time);
			}
			else
			{
				ScrollToCellWithinTime(index, time);
			}
		}

		public virtual void Rebuild(CanvasUpdate executing)
		{
			if (WrappersManagerImpl.IsPatched(724))
			{
				WrappersManagerImpl.GetPatch(724).__Gen_Wrap_211(this, executing);
				return;
			}
			if (executing == CanvasUpdate.Prelayout)
			{
				UpdateCachedData();
			}
			if (executing == CanvasUpdate.PostLayout)
			{
				UpdateBounds();
				UpdateScrollbars(Vector2.zero);
				UpdatePrevData();
				m_HasRebuiltLayout = true;
			}
		}

		public virtual void LayoutComplete()
		{
			if (WrappersManagerImpl.IsPatched(726))
			{
				WrappersManagerImpl.GetPatch(726).__Gen_Wrap_11(this);
			}
		}

		public virtual void GraphicUpdateComplete()
		{
			if (WrappersManagerImpl.IsPatched(727))
			{
				WrappersManagerImpl.GetPatch(727).__Gen_Wrap_11(this);
			}
		}

		private void UpdateCachedData()
		{
			if (WrappersManagerImpl.IsPatched(725))
			{
				WrappersManagerImpl.GetPatch(725).__Gen_Wrap_11(this);
				return;
			}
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
			if (WrappersManagerImpl.IsPatched(728))
			{
				WrappersManagerImpl.GetPatch(728).__Gen_Wrap_11(this);
				return;
			}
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
			SetDirty();
		}

		protected override void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(729))
			{
				WrappersManagerImpl.GetPatch(729).__Gen_Wrap_11(this);
				return;
			}
			CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
			if ((bool)m_HorizontalScrollbar)
			{
				m_HorizontalScrollbar.onValueChanged.RemoveListener(SetHorizontalNormalizedPosition);
			}
			if ((bool)m_VerticalScrollbar)
			{
				m_VerticalScrollbar.onValueChanged.RemoveListener(SetVerticalNormalizedPosition);
			}
			m_Dragging = false;
			m_Scrolling = false;
			m_HasRebuiltLayout = false;
			m_Tracker.Clear();
			m_Velocity = Vector2.zero;
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			base.OnDisable();
		}

		public override bool IsActive()
		{
			if (WrappersManagerImpl.IsPatched(730))
			{
				return WrappersManagerImpl.GetPatch(730).__Gen_Wrap_21(this);
			}
			if (base.IsActive())
			{
				return m_Content != null;
			}
			return false;
		}

		private void EnsureLayoutHasRebuilt()
		{
			if (WrappersManagerImpl.IsPatched(674))
			{
				WrappersManagerImpl.GetPatch(674).__Gen_Wrap_11(this);
			}
			else if (!m_HasRebuiltLayout && !CanvasUpdateRegistry.IsRebuildingLayout())
			{
				Canvas.ForceUpdateCanvases();
			}
		}

		public virtual void StopMovement()
		{
			if (WrappersManagerImpl.IsPatched(708))
			{
				WrappersManagerImpl.GetPatch(708).__Gen_Wrap_11(this);
			}
			else
			{
				m_Velocity = Vector2.zero;
			}
		}

		public virtual void OnScroll(PointerEventData data)
		{
			if (WrappersManagerImpl.IsPatched(731))
			{
				WrappersManagerImpl.GetPatch(731).__Gen_Wrap_12(this, data);
			}
			else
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
				if (data.IsScrolling())
				{
					m_Scrolling = true;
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
		}

		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(735))
			{
				WrappersManagerImpl.GetPatch(735).__Gen_Wrap_12(this, eventData);
			}
			else if (eventData.button == PointerEventData.InputButton.Left)
			{
				m_Velocity = Vector2.zero;
			}
		}

		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(736))
			{
				WrappersManagerImpl.GetPatch(736).__Gen_Wrap_12(this, eventData);
			}
			else if (canDrag && eventData.button == PointerEventData.InputButton.Left && IsActive())
			{
				UpdateBounds();
				m_PointerStartLocalCursor = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out m_PointerStartLocalCursor);
				m_ContentStartPosition = m_Content.anchoredPosition;
				m_Dragging = true;
				OnBeginDragAction?.Invoke(eventData);
			}
		}

		public void SetOnBeginDragCB(Action<PointerEventData> action)
		{
			if (WrappersManagerImpl.IsPatched(737))
			{
				WrappersManagerImpl.GetPatch(737).__Gen_Wrap_12(this, action);
			}
			else
			{
				OnBeginDragAction = action;
			}
		}

		public virtual void OnEndDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(738))
			{
				WrappersManagerImpl.GetPatch(738).__Gen_Wrap_12(this, eventData);
			}
			else if (eventData.button == PointerEventData.InputButton.Left)
			{
				m_Dragging = false;
				OnEndDragAction?.Invoke(eventData);
			}
		}

		public void SetOnEndDragCB(Action<PointerEventData> action)
		{
			if (WrappersManagerImpl.IsPatched(739))
			{
				WrappersManagerImpl.GetPatch(739).__Gen_Wrap_12(this, action);
			}
			else
			{
				OnEndDragAction = action;
			}
		}

		public virtual void OnDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(740))
			{
				WrappersManagerImpl.GetPatch(740).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (!canDrag || !m_Dragging || eventData.button != PointerEventData.InputButton.Left || !IsActive() || !RectTransformUtility.ScreenPointToLocalPointInRectangle(viewRect, eventData.position, eventData.pressEventCamera, out var localPoint))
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
				OnDragAction?.Invoke(eventData);
			}
		}

		public void SetOnDragCB(Action<PointerEventData> action)
		{
			if (WrappersManagerImpl.IsPatched(742))
			{
				WrappersManagerImpl.GetPatch(742).__Gen_Wrap_12(this, action);
			}
			else
			{
				OnDragAction = action;
			}
		}

		protected virtual void SetContentAnchoredPosition(Vector2 position)
		{
			if (WrappersManagerImpl.IsPatched(734))
			{
				WrappersManagerImpl.GetPatch(734).__Gen_Wrap_23(this, position);
				return;
			}
			if (!m_Horizontal)
			{
				position.x = m_Content.anchoredPosition.x;
			}
			if (!m_Vertical)
			{
				position.y = m_Content.anchoredPosition.y;
			}
			if ((position - m_Content.anchoredPosition).sqrMagnitude > 0.001f)
			{
				m_Content.anchoredPosition = position;
				UpdateBounds(updateItems: true);
			}
		}

		protected virtual void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(743))
			{
				WrappersManagerImpl.GetPatch(743).__Gen_Wrap_11(this);
			}
			else
			{
				if (!m_Content)
				{
					return;
				}
				EnsureLayoutHasRebuilt();
				UpdateBounds();
				float unscaledDeltaTime = Time.unscaledDeltaTime;
				Vector2 vector = CalculateOffset(Vector2.zero);
				if (!m_Dragging && (vector != Vector2.zero || m_Velocity != Vector2.zero))
				{
					Vector2 anchoredPosition = m_Content.anchoredPosition;
					for (int i = 0; i < 2; i++)
					{
						if (m_MovementType == MovementType.Elastic && vector[i] != 0f)
						{
							float currentVelocity = m_Velocity[i];
							float num = m_Elasticity;
							if (m_Scrolling)
							{
								num *= 3f;
							}
							anchoredPosition[i] = Mathf.SmoothDamp(m_Content.anchoredPosition[i], m_Content.anchoredPosition[i] + vector[i], ref currentVelocity, num, float.PositiveInfinity, unscaledDeltaTime);
							if (Mathf.Abs(currentVelocity) < 1f)
							{
								currentVelocity = 0f;
							}
							m_Velocity[i] = currentVelocity;
						}
						else if (m_Inertia)
						{
							m_Velocity[i] *= Mathf.Pow(m_DecelerationRate, unscaledDeltaTime);
							if (Mathf.Abs(m_Velocity[i]) < 1f)
							{
								m_Velocity[i] = 0f;
							}
							anchoredPosition[i] += m_Velocity[i] * unscaledDeltaTime;
						}
						else
						{
							m_Velocity[i] = 0f;
						}
					}
					if (m_MovementType == MovementType.Clamped)
					{
						vector = CalculateOffset(anchoredPosition - m_Content.anchoredPosition);
						anchoredPosition += vector;
					}
					SetContentAnchoredPosition(anchoredPosition);
				}
				if (m_Dragging && m_Inertia)
				{
					Vector3 b = (m_Content.anchoredPosition - m_PrevPosition) / unscaledDeltaTime;
					m_Velocity = Vector3.Lerp(m_Velocity, b, unscaledDeltaTime * 10f);
				}
				if (m_ViewBounds != m_PrevViewBounds || m_ContentBounds != m_PrevContentBounds || m_Content.anchoredPosition != m_PrevPosition)
				{
					UpdateScrollbars(vector);
					UISystemProfilerApi.AddMarker("ScrollRect.value", this);
					m_OnValueChanged.Invoke(normalizedPosition);
					UpdatePrevData();
				}
				UpdateScrollbarVisibility();
				m_Scrolling = false;
			}
		}

		protected void UpdatePrevData()
		{
			if (WrappersManagerImpl.IsPatched(709))
			{
				WrappersManagerImpl.GetPatch(709).__Gen_Wrap_11(this);
				return;
			}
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

		public void GetHorizonalOffsetAndSize(out float totalSize, out float offset)
		{
			if (WrappersManagerImpl.IsPatched(680))
			{
				WrappersManagerImpl.GetPatch(680).__Gen_Wrap_200(this, out totalSize, out offset);
				return;
			}
			float num = m_ContentLeftPadding + m_ContentRightPadding;
			if (sizeHelper != null)
			{
				totalSize = sizeHelper.GetItemsSize(TotalLines).x + contentSpacing * (float)(TotalLines - 1) + num;
				offset = m_ContentBounds.min.x - sizeHelper.GetItemsSize(StartLine).x - contentSpacing * (float)StartLine;
			}
			else
			{
				float num2 = (m_ContentBounds.size.x - num - contentSpacing * (float)(CurrentLines - 1)) / (float)CurrentLines;
				totalSize = num2 * (float)TotalLines + contentSpacing * (float)(TotalLines - 1) + num;
				offset = m_ContentBounds.min.x - num2 * (float)StartLine - contentSpacing * (float)StartLine;
			}
		}

		public void GetVerticalOffsetAndSize(out float totalSize, out float offset)
		{
			if (WrappersManagerImpl.IsPatched(681))
			{
				WrappersManagerImpl.GetPatch(681).__Gen_Wrap_200(this, out totalSize, out offset);
				return;
			}
			float num = m_ContentTopPadding + m_ContentBottomPadding;
			if (sizeHelper != null)
			{
				totalSize = sizeHelper.GetItemsSize(TotalLines).y + contentSpacing * (float)(TotalLines - 1) + num;
				offset = m_ContentBounds.max.y + sizeHelper.GetItemsSize(StartLine).y + contentSpacing * (float)StartLine;
			}
			else
			{
				float num2 = (m_ContentBounds.size.y - num - contentSpacing * (float)(CurrentLines - 1)) / (float)CurrentLines;
				totalSize = num2 * (float)TotalLines + contentSpacing * (float)(TotalLines - 1) + num;
				offset = m_ContentBounds.max.y + num2 * (float)StartLine + contentSpacing * (float)StartLine;
			}
		}

		private void UpdateScrollbars(Vector2 offset)
		{
			if (WrappersManagerImpl.IsPatched(717))
			{
				WrappersManagerImpl.GetPatch(717).__Gen_Wrap_23(this, offset);
				return;
			}
			if ((bool)m_HorizontalScrollbar)
			{
				if (m_ContentBounds.size.x > 0f && totalCount > 0)
				{
					GetHorizonalOffsetAndSize(out var totalSize, out var _);
					m_HorizontalScrollbar.size = Mathf.Clamp01((m_ViewBounds.size.x - Mathf.Abs(offset.x)) / totalSize);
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
					GetVerticalOffsetAndSize(out var totalSize2, out var _);
					m_VerticalScrollbar.size = Mathf.Clamp01((m_ViewBounds.size.y - Mathf.Abs(offset.y)) / totalSize2);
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
			if (WrappersManagerImpl.IsPatched(672))
			{
				WrappersManagerImpl.GetPatch(672).__Gen_Wrap_16(this, value);
			}
			else
			{
				SetNormalizedPosition(value, 0);
			}
		}

		private void SetVerticalNormalizedPosition(float value)
		{
			if (WrappersManagerImpl.IsPatched(684))
			{
				WrappersManagerImpl.GetPatch(684).__Gen_Wrap_16(this, value);
			}
			else
			{
				SetNormalizedPosition(value, 1);
			}
		}

		protected virtual void SetNormalizedPosition(float value, int axis)
		{
			if (WrappersManagerImpl.IsPatched(673))
			{
				WrappersManagerImpl.GetPatch(673).__Gen_Wrap_201(this, value, axis);
			}
			else
			{
				if (totalCount <= 0 || itemTypeEnd <= itemTypeStart)
				{
					return;
				}
				EnsureLayoutHasRebuilt();
				UpdateBounds();
				float num = m_Content.anchoredPosition[axis];
				float totalSize;
				float offset;
				if (axis == 0)
				{
					GetHorizonalOffsetAndSize(out totalSize, out offset);
					if (totalSize >= m_ViewBounds.size.x)
					{
						num += m_ViewBounds.min.x - value * (totalSize - m_ViewBounds.size.x) - offset;
					}
				}
				else
				{
					GetVerticalOffsetAndSize(out totalSize, out offset);
					if (totalSize >= m_ViewBounds.size.y)
					{
						num -= offset - value * (totalSize - m_ViewBounds.size.y) - m_ViewBounds.max.y;
					}
				}
				Vector3 vector = m_Content.anchoredPosition;
				if (Mathf.Abs(vector[axis] - num) > 0.01f)
				{
					vector[axis] = num;
					m_Content.anchoredPosition = vector;
					m_Velocity[axis] = 0f;
					UpdateBounds(updateItems: true);
				}
			}
		}

		private static float RubberDelta(float overStretching, float viewSize)
		{
			if (WrappersManagerImpl.IsPatched(741))
			{
				return WrappersManagerImpl.GetPatch(741).__Gen_Wrap_214(overStretching, viewSize);
			}
			return (1f - 1f / (Mathf.Abs(overStretching) * 0.55f / viewSize + 1f)) * viewSize * Mathf.Sign(overStretching);
		}

		protected override void OnRectTransformDimensionsChange()
		{
			if (WrappersManagerImpl.IsPatched(752))
			{
				WrappersManagerImpl.GetPatch(752).__Gen_Wrap_11(this);
				return;
			}
			SetDirty();
			if (isActiveAndEnabled)
			{
				UpdateBounds(updateItems: true);
			}
		}

		public virtual void CalculateLayoutInputHorizontal()
		{
			if (WrappersManagerImpl.IsPatched(753))
			{
				WrappersManagerImpl.GetPatch(753).__Gen_Wrap_11(this);
			}
		}

		public virtual void CalculateLayoutInputVertical()
		{
			if (WrappersManagerImpl.IsPatched(754))
			{
				WrappersManagerImpl.GetPatch(754).__Gen_Wrap_11(this);
			}
		}

		public virtual void SetLayoutHorizontal()
		{
			if (WrappersManagerImpl.IsPatched(762))
			{
				WrappersManagerImpl.GetPatch(762).__Gen_Wrap_11(this);
				return;
			}
			m_Tracker.Clear();
			if (m_HSliderExpand || m_VSliderExpand)
			{
				m_Tracker.Add(this, viewRect, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta);
				viewRect.anchorMin = Vector2.zero;
				viewRect.anchorMax = Vector2.one;
				viewRect.sizeDelta = Vector2.zero;
				viewRect.anchoredPosition = Vector2.zero;
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
				m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
				m_ContentBounds = GetBounds();
			}
			if (m_VSliderExpand && vScrollingNeeded)
			{
				viewRect.sizeDelta = new Vector2(0f - (m_VSliderWidth + m_VerticalScrollbarSpacing), viewRect.sizeDelta.y);
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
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
			if (WrappersManagerImpl.IsPatched(763))
			{
				WrappersManagerImpl.GetPatch(763).__Gen_Wrap_11(this);
				return;
			}
			UpdateScrollbarLayout();
			m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
			m_ContentBounds = GetBounds();
		}

		private void UpdateScrollbarVisibility()
		{
			if (WrappersManagerImpl.IsPatched(745))
			{
				WrappersManagerImpl.GetPatch(745).__Gen_Wrap_11(this);
				return;
			}
			UpdateOneScrollbarVisibility(vScrollingNeeded, m_Vertical, m_VerticalScrollbarVisibility, m_VerticalScrollbar);
			UpdateOneScrollbarVisibility(hScrollingNeeded, m_Horizontal, m_HorizontalScrollbarVisibility, m_HorizontalScrollbar);
		}

		private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar)
		{
			if (WrappersManagerImpl.IsPatched(747))
			{
				WrappersManagerImpl.GetPatch(747).__Gen_Wrap_215(xScrollingNeeded, xAxisEnabled, scrollbarVisibility, scrollbar);
			}
			else
			{
				if (!scrollbar)
				{
					return;
				}
				if (scrollbarVisibility == ScrollbarVisibility.Permanent)
				{
					if (scrollbar.gameObject.activeSelf != xAxisEnabled)
					{
						scrollbar.gameObject.SetActive(xAxisEnabled);
					}
				}
				else if (scrollbar.gameObject.activeSelf != xScrollingNeeded)
				{
					scrollbar.gameObject.SetActive(xScrollingNeeded);
				}
			}
		}

		private void UpdateScrollbarLayout()
		{
			if (WrappersManagerImpl.IsPatched(764))
			{
				WrappersManagerImpl.GetPatch(764).__Gen_Wrap_11(this);
				return;
			}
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

		public void UpdateBounds(bool updateItems = false)
		{
			if (WrappersManagerImpl.IsPatched(675))
			{
				WrappersManagerImpl.GetPatch(675).__Gen_Wrap_22(this, updateItems);
				return;
			}
			m_ViewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
			m_ContentBounds = GetBounds();
			if (m_Content == null)
			{
				return;
			}
			if ((Application.isPlaying & updateItems) && prefabSource != null && UpdateItems(ref m_ViewBounds, ref m_ContentBounds))
			{
				EnsureLayoutHasRebuilt();
				m_ContentBounds = GetBounds();
			}
			Vector3 contentSize = m_ContentBounds.size;
			Vector3 contentPos = m_ContentBounds.center;
			Vector2 contentPivot = m_Content.pivot;
			AdjustBounds(ref m_ViewBounds, ref contentPivot, ref contentSize, ref contentPos);
			m_ContentBounds.size = contentSize;
			m_ContentBounds.center = contentPos;
			if (movementType != MovementType.Clamped)
			{
				return;
			}
			Vector2 zero = Vector2.zero;
			if (m_ViewBounds.max.x > m_ContentBounds.max.x)
			{
				zero.x = Math.Min(m_ViewBounds.min.x - m_ContentBounds.min.x, m_ViewBounds.max.x - m_ContentBounds.max.x);
			}
			else if (m_ViewBounds.min.x < m_ContentBounds.min.x)
			{
				zero.x = Math.Max(m_ViewBounds.min.x - m_ContentBounds.min.x, m_ViewBounds.max.x - m_ContentBounds.max.x);
			}
			if (m_ViewBounds.min.y < m_ContentBounds.min.y)
			{
				zero.y = Math.Max(m_ViewBounds.min.y - m_ContentBounds.min.y, m_ViewBounds.max.y - m_ContentBounds.max.y);
			}
			else if (m_ViewBounds.max.y > m_ContentBounds.max.y)
			{
				zero.y = Math.Min(m_ViewBounds.min.y - m_ContentBounds.min.y, m_ViewBounds.max.y - m_ContentBounds.max.y);
			}
			if (zero.sqrMagnitude > float.Epsilon)
			{
				contentPos = m_Content.anchoredPosition + zero;
				if (!m_Horizontal)
				{
					contentPos.x = m_Content.anchoredPosition.x;
				}
				if (!m_Vertical)
				{
					contentPos.y = m_Content.anchoredPosition.y;
				}
				AdjustBounds(ref m_ViewBounds, ref contentPivot, ref contentSize, ref contentPos);
			}
		}

		internal static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos)
		{
			if (WrappersManagerImpl.IsPatched(679))
			{
				WrappersManagerImpl.GetPatch(679).__Gen_Wrap_199(ref viewBounds, ref contentPivot, ref contentSize, ref contentPos);
				return;
			}
			Vector3 vector = viewBounds.size - contentSize;
			if (vector.x > 0f)
			{
				contentPos.x -= vector.x * (contentPivot.x - 0.5f);
				contentSize.x = viewBounds.size.x;
			}
			if (vector.y > 0f)
			{
				contentPos.y -= vector.y * (contentPivot.y - 0.5f);
				contentSize.y = viewBounds.size.y;
			}
		}

		private Bounds GetBounds()
		{
			if (WrappersManagerImpl.IsPatched(677))
			{
				return WrappersManagerImpl.GetPatch(677).__Gen_Wrap_198(this);
			}
			if (m_Content == null)
			{
				return default;
			}
			m_Content.GetWorldCorners(m_Corners);
			Matrix4x4 viewWorldToLocalMatrix = viewRect.worldToLocalMatrix;
			return InternalGetBounds(m_Corners, ref viewWorldToLocalMatrix);
		}

		internal static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix)
		{
			if (WrappersManagerImpl.IsPatched(678))
			{
				return WrappersManagerImpl.GetPatch(678).__Gen_Wrap_197(corners, ref viewWorldToLocalMatrix);
			}
			Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			for (int i = 0; i < 4; i++)
			{
				Vector3 lhs = viewWorldToLocalMatrix.MultiplyPoint3x4(corners[i]);
				vector = Vector3.Min(lhs, vector);
				vector2 = Vector3.Max(lhs, vector2);
			}
			Bounds result = new Bounds(vector, Vector3.zero);
			result.Encapsulate(vector2);
			return result;
		}

		private Bounds GetBounds4Item(int index)
		{
			if (WrappersManagerImpl.IsPatched(707))
			{
				return WrappersManagerImpl.GetPatch(707).__Gen_Wrap_206(this, index);
			}
			if (m_Content == null)
			{
				return default;
			}
			int num = index - itemTypeStart;
			if (num < 0 || num >= m_Content.childCount)
			{
				return default;
			}
			RectTransform rectTransform = m_Content.GetChild(num) as RectTransform;
			if (rectTransform == null)
			{
				return default;
			}
			rectTransform.GetWorldCorners(m_Corners);
			Matrix4x4 viewWorldToLocalMatrix = viewRect.worldToLocalMatrix;
			return InternalGetBounds(m_Corners, ref viewWorldToLocalMatrix);
		}

		private Vector2 CalculateOffset(Vector2 delta)
		{
			if (WrappersManagerImpl.IsPatched(732))
			{
				return WrappersManagerImpl.GetPatch(732).__Gen_Wrap_213(this, delta);
			}
			if (totalCount < 0 || movementType == MovementType.Unrestricted)
			{
				return delta;
			}
			Bounds contentBounds = m_ContentBounds;
			if (m_Horizontal)
			{
				GetHorizonalOffsetAndSize(out var totalSize, out var offset);
				Vector3 center = contentBounds.center;
				center.x = offset;
				contentBounds.Encapsulate(center);
				center.x = offset + totalSize;
				contentBounds.Encapsulate(center);
			}
			if (m_Vertical)
			{
				GetVerticalOffsetAndSize(out var totalSize2, out var offset2);
				Vector3 center2 = contentBounds.center;
				center2.y = offset2;
				contentBounds.Encapsulate(center2);
				center2.y = offset2 - totalSize2;
				contentBounds.Encapsulate(center2);
			}
			return InternalCalculateOffset(ref m_ViewBounds, ref contentBounds, m_Horizontal, m_Vertical, m_MovementType, ref delta);
		}

		internal static Vector2 InternalCalculateOffset(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, MovementType movementType, ref Vector2 delta)
		{
			if (WrappersManagerImpl.IsPatched(733))
			{
				return WrappersManagerImpl.GetPatch(733).__Gen_Wrap_212(ref viewBounds, ref contentBounds, horizontal, vertical, movementType, ref delta);
			}
			Vector2 zero = Vector2.zero;
			if (movementType == MovementType.Unrestricted)
			{
				return zero;
			}
			Vector2 vector = contentBounds.min;
			Vector2 vector2 = contentBounds.max;
			if (horizontal)
			{
				vector.x += delta.x;
				vector2.x += delta.x;
				float num = viewBounds.max.x - vector2.x;
				float num2 = viewBounds.min.x - vector.x;
				if (num2 < -0.001f)
				{
					zero.x = num2;
				}
				else if (num > 0.001f)
				{
					zero.x = num;
				}
			}
			if (vertical)
			{
				vector.y += delta.y;
				vector2.y += delta.y;
				float num3 = viewBounds.max.y - vector2.y;
				float num4 = viewBounds.min.y - vector.y;
				if (num3 > 0.001f)
				{
					zero.y = num3;
				}
				else if (num4 < -0.001f)
				{
					zero.y = num4;
				}
			}
			return zero;
		}

		protected void SetDirty()
		{
			if (WrappersManagerImpl.IsPatched(691))
			{
				WrappersManagerImpl.GetPatch(691).__Gen_Wrap_11(this);
			}
			else if (IsActive())
			{
				LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			}
		}

		protected void SetDirtyCaching()
		{
			if (WrappersManagerImpl.IsPatched(668))
			{
				WrappersManagerImpl.GetPatch(668).__Gen_Wrap_11(this);
			}
			else if (IsActive())
			{
				CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
				LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
			}
		}

		public bool IsDragging()
		{
			if (WrappersManagerImpl.IsPatched(702))
			{
				return WrappersManagerImpl.GetPatch(702).__Gen_Wrap_21(this);
			}
			return m_Dragging;
		}

		Transform ICanvasElement.get_transform()
		{
			if (WrappersManagerImpl.IsPatched(765))
			{
				return WrappersManagerImpl.GetPatch(765).__Gen_Wrap_216(this);
			}
			return transform;
		}

		public void <>iFixBaseProxy_OnEnable()
		{
			base.OnEnable();
		}

		public void <>iFixBaseProxy_OnDisable()
		{
			base.OnDisable();
		}

		public bool <>iFixBaseProxy_IsActive()
		{
			return base.IsActive();
		}

		public void <>iFixBaseProxy_OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
		}
	}
}
