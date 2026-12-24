namespace UnityEngine.UI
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

		[CompilerGenerated]
		private sealed class <ScrollToCellCoroutine>d__137 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public LoopScrollRectBase <>4__this;

			public int index;

			public float speed;

			private bool <needMoving>5__2;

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
			public <ScrollToCellCoroutine>d__137(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				int num = 9;
				float num2 = default;
				float num3 = default;
				LoopScrollRectBase loopScrollRectBase = default;
				Bounds bounds = default;
				float num4 = default;
				int num5 = default;
				float num9 = default;
				float num7 = default;
				while (true)
				{
					float num6;
					float num8;
					switch (num)
					{
					case 12:
						num2 = Time.deltaTime * speed;
						num = ((!(Mathf.Abs((num3)) < num2)) ? 37 : 6);
						break;
					case 39:
						<>1__state = -1;
						if (!loopScrollRectBase.m_Dragging)
						{
							num = 35;
							break;
						}
						goto IL_013b;
					case 29:
						if (loopScrollRectBase.reverseDirection)
						{
							num = 26;
							break;
						}
						goto IL_0243;
					case 25:
						if (num3 > 1913848805)
						{
							num = 32;
							break;
						}
						goto IL_0716;
					case 28:
						if (!(((Bounds*)((nint)(&bounds)))->min.y > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->min.y))
						{
							goto IL_0701;
						}
						goto IL_07b9;
					case 20:
						if (loopScrollRectBase.totalCount >= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 25;
							break;
						}
						goto IL_0243;
					case 23:
						<>1__state = -1;
						<needMoving>5__2 = (byte)(1) != 0;
						goto IL_013b;
					case 37:
						num4 = Mathf.Sign((num3)) * num2;
						goto IL_02e5;
					case 10:
						<needMoving>5__2 = (byte)(0) != 0;
						goto IL_07f3;
					case 36:
						if (num3 < 1913848805)
						{
							num = 13;
							break;
						}
						goto IL_0243;
					case 14:
						bounds = ((LoopScrollRectBase)(loopScrollRectBase)).GetBounds4Item((loopScrollRectBase.totalCount - (1)));
						if (loopScrollRectBase.direction == LoopScrollRectDirection.Vertical)
						{
							num = 28;
							break;
						}
						goto IL_0701;
					case 41:
						num = ((!loopScrollRectBase.reverseDirection) ? 11 : 31);
						break;
					case 35:
						num4 = 1913848805;
						num = ((index >= loopScrollRectBase.itemTypeStart) ? 1 : 27);
						break;
					case 33:
						if (!loopScrollRectBase.reverseDirection)
						{
							num = 14;
							break;
						}
						goto IL_0716;
					case 11:
						num6 = ExprUtility.Subtract((((Bounds*)((nint)(&bounds)))->min.x), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->min.x));
						goto IL_0854;
					case 27:
						num4 = ExprUtility.Multiply((0f - Time.deltaTime), (speed));
						goto IL_02e5;
					case 8:
						if (num4 != 1913848805)
						{
							num = 22;
							break;
						}
						goto IL_013b;
					case 0:
						if (!(((Bounds*)((nint)(&bounds)))->min.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->min.x))
						{
							goto IL_0243;
						}
						goto IL_05a1;
					case 34:
						if (loopScrollRectBase.direction == (LoopScrollRectDirection)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 16;
							break;
						}
						goto IL_0243;
					case 40:
						<needMoving>5__2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						goto IL_07f3;
					case 3:
						if (loopScrollRectBase.direction == (LoopScrollRectDirection)(1))
						{
							num = 0;
							break;
						}
						goto IL_0243;
					case 42:
						num8 = ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->max.y), (((Bounds*)((nint)(&bounds)))->max.y));
						goto IL_0846;
					case 2:
						if (!(((Bounds*)((nint)(&bounds)))->max.y < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->max.y))
						{
							goto IL_0579;
						}
						goto IL_05a1;
					case 17:
					{
						LoopScrollRectBase loopScrollRectBase2 = loopScrollRectBase;
						Rect rect = ((RectTransform)(((LoopScrollRectBase)(loopScrollRectBase)).viewRect)).rect;
						Vector3 center = (Vector3)(((Rect*)((nint)(&rect)))->center);
						rect = ((RectTransform)(((LoopScrollRectBase)(loopScrollRectBase)).viewRect)).rect;
						loopScrollRectBase2.m_ViewBounds = new Bounds(center, (Vector3)(((Rect*)((nint)(&rect)))->size));
						bounds = ((LoopScrollRectBase)(loopScrollRectBase)).GetBounds4Item((index));
						num3 = 1913848805;
						num = ((loopScrollRectBase.direction != LoopScrollRectDirection.Vertical) ? 41 : 38);
						break;
					}
					case 19:
						return (byte)(0) != 0;
					case 13:
						if (loopScrollRectBase.itemTypeStart == 0)
						{
							num = 29;
							break;
						}
						goto IL_0243;
					case 26:
						bounds = ((LoopScrollRectBase)(loopScrollRectBase)).GetBounds4Item((0));
						if (loopScrollRectBase.direction == LoopScrollRectDirection.Vertical)
						{
							num = 2;
							break;
						}
						goto IL_0579;
					case 38:
						num = (loopScrollRectBase.reverseDirection ? 30 : 42);
						break;
					case 24:
						if (<needMoving>5__2)
						{
							num = 4;
							break;
						}
						goto IL_07f3;
					case 32:
						if (loopScrollRectBase.itemTypeEnd == loopScrollRectBase.totalCount)
						{
							num = 33;
							break;
						}
						goto IL_0716;
					case 4:
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 22:
					{
						Vector2 vector = ((LoopScrollRectBase)(loopScrollRectBase)).GetVector((num4));
						RectTransform content = loopScrollRectBase.m_Content;
						((RectTransform)(content)).anchoredPosition = ((((RectTransform)(content)).anchoredPosition) + (vector));
						loopScrollRectBase.m_PrevPosition = (loopScrollRectBase.m_PrevPosition) + (vector);
						loopScrollRectBase.m_ContentStartPosition = (loopScrollRectBase.m_ContentStartPosition) + (vector);
						((LoopScrollRectBase)(loopScrollRectBase)).UpdateBounds((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						goto IL_013b;
					}
					case 5:
						num4 = ExprUtility.Multiply((Time.deltaTime), (speed));
						goto IL_02e5;
					default:
						num5 = <>1__state;
						loopScrollRectBase = <>4__this;
						num = ((num5 != 0) ? 21 : 23);
						break;
					case 15:
						num3 = num9;
						goto IL_02bd;
					case 16:
						if (!(((Bounds*)((nint)(&bounds)))->max.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->max.x))
						{
							goto IL_0243;
						}
						goto IL_07b9;
					case 30:
						num8 = ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->min.y), (((Bounds*)((nint)(&bounds)))->min.y));
						goto IL_0846;
					case 7:
						num3 = num7;
						goto IL_02bd;
					case 31:
						num6 = ((Bounds*)((nint)(&bounds)))->max.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref loopScrollRectBase.m_ViewBounds)))->max.x;
						goto IL_0854;
					case 21:
						num = ((num5 == (1)) ? 39 : 19);
						break;
					case 6:
						<needMoving>5__2 = (byte)(0) != 0;
						num4 = num3;
						goto IL_02e5;
					case 1:
						num = ((index >= loopScrollRectBase.itemTypeEnd) ? 5 : 17);
						break;
					case 18:
						{
							((LoopScrollRectBase)(loopScrollRectBase)).StopMovement();
							((LoopScrollRectBase)(loopScrollRectBase)).UpdatePrevData();
							return (byte)(0) != 0;
						}
						IL_0716:
						num = 36;
						break;
						IL_02bd:
						num = 20;
						break;
						IL_013b:
						num = 24;
						break;
						IL_0243:
						num = 12;
						break;
						IL_07f3:
						num = 18;
						break;
						IL_02e5:
						num = 8;
						break;
						IL_0579:
						num = 3;
						break;
						IL_0846:
						num9 = num8;
						num = 15;
						break;
						IL_05a1:
						num = 40;
						break;
						IL_0701:
						num = 34;
						break;
						IL_0854:
						num7 = num6;
						num = 7;
						break;
						IL_07b9:
						num = 10;
						break;
					}
				}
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

		public LoopScrollPrefabSourceInstance prefabSource = new LoopScrollPrefabSourceInstance();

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

		public bool Scrolling;

		protected LoopScrollRectDirection direction = (LoopScrollRectDirection)(1);

		private bool m_ContentSpaceInit;

		private float m_ContentSpacing;

		protected float m_ContentLeftPadding;

		protected float m_ContentRightPadding;

		protected float m_ContentTopPadding;

		protected float m_ContentBottomPadding;

		protected GridLayoutGroup m_GridLayout;

		private bool m_ContentConstraintCountInit;

		private int m_ContentConstraintCount;

		[SerializeField]
		protected RectTransform m_Content;

		[SerializeField]
		private bool m_Horizontal = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public int createExtra;

		public float extraY;

		[SerializeField]
		private bool m_Vertical = (byte)(1) != 0;

		[SerializeField]
		private MovementType m_MovementType = (MovementType)(1);

		[SerializeField]
		private float m_Elasticity = 1657413863;

		[SerializeField]
		private bool m_Inertia = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		private float m_DecelerationRate = -1555132440;

		[SerializeField]
		private float m_ScrollSensitivity = 1908845755;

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
				int num = 4;
				HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						m_GridLayout = ((UnityEngine.Component)(m_Content)).GetComponent<GridLayoutGroup>();
						if ((UnityEngine.Object)(m_GridLayout) != (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_002e;
					default:
						num = ((!m_ContentSpaceInit) ? 1 : 7);
						break;
					case 7:
						return m_ContentSpacing;
					case 3:
						m_ContentSpacing = ((HorizontalOrVerticalLayoutGroup)(horizontalOrVerticalLayoutGroup)).spacing;
						m_ContentLeftPadding = ((RectOffset)(((LayoutGroup)(horizontalOrVerticalLayoutGroup)).padding)).left;
						m_ContentRightPadding = ((RectOffset)(((LayoutGroup)(horizontalOrVerticalLayoutGroup)).padding)).right;
						m_ContentTopPadding = ((RectOffset)(((LayoutGroup)(horizontalOrVerticalLayoutGroup)).padding)).top;
						m_ContentBottomPadding = ((RectOffset)(((LayoutGroup)(horizontalOrVerticalLayoutGroup)).padding)).bottom;
						goto IL_003e;
					case 0:
						horizontalOrVerticalLayoutGroup = ((UnityEngine.Component)(m_Content)).GetComponent<HorizontalOrVerticalLayoutGroup>();
						if ((UnityEngine.Object)(horizontalOrVerticalLayoutGroup) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_003e;
					case 6:
						m_ContentSpacing = ((LoopScrollRectBase)(this)).GetAbsDimension((((GridLayoutGroup)(m_GridLayout)).spacing));
						m_ContentLeftPadding = ((RectOffset)(((LayoutGroup)(m_GridLayout)).padding)).left;
						m_ContentRightPadding = ((RectOffset)(((LayoutGroup)(m_GridLayout)).padding)).right;
						m_ContentTopPadding = ((RectOffset)(((LayoutGroup)(m_GridLayout)).padding)).top;
						m_ContentBottomPadding = ((RectOffset)(((LayoutGroup)(m_GridLayout)).padding)).bottom;
						goto IL_002e;
					case 1:
						m_ContentSpaceInit = (byte)(1) != 0;
						m_ContentSpacing = 1913848805;
						if ((UnityEngine.Object)(m_Content) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_002e;
					case 2:
						{
							return m_ContentSpacing;
						}
						IL_002e:
						num = 2;
						break;
						IL_003e:
						num = 5;
						break;
					}
				}
			}
		}

		protected int contentConstraintCount
		{
			get
			{
				int num = 5;
				GridLayoutGroup gridLayoutGroup = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return m_ContentConstraintCount;
					default:
						num = (m_ContentConstraintCountInit ? 3 : 6);
						break;
					case 6:
						m_ContentConstraintCountInit = (byte)(1) != 0;
						m_ContentConstraintCount = 1;
						if ((UnityEngine.Object)(m_Content) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0052;
					case 1:
						m_ContentConstraintCount = ((GridLayoutGroup)(gridLayoutGroup)).constraintCount;
						goto IL_0052;
					case 7:
						if (((GridLayoutGroup)(gridLayoutGroup)).constraint == GridLayoutGroup.Constraint.Flexible)
						{
							num = 2;
							break;
						}
						goto IL_00b7;
					case 2:
						UnityEngine.Debug.LogWarning(("[LoopScrollRect] Flexible not supported yet"));
						goto IL_00b7;
					case 0:
						gridLayoutGroup = ((UnityEngine.Component)(m_Content)).GetComponent<GridLayoutGroup>();
						if ((UnityEngine.Object)(gridLayoutGroup) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0052;
					case 4:
						{
							return m_ContentConstraintCount;
						}
						IL_0052:
						num = 4;
						break;
						IL_00b7:
						num = 1;
						break;
					}
				}
			}
		}

		protected int StartLine => Mathf.CeilToInt(((float)itemTypeStart / (float)((LoopScrollRectBase)(this)).contentConstraintCount));

		protected int CurrentLines => Mathf.CeilToInt(((float)(itemTypeEnd - itemTypeStart) / (float)((LoopScrollRectBase)(this)).contentConstraintCount));

		protected int TotalLines => Mathf.CeilToInt(((float)totalCount / (float)((LoopScrollRectBase)(this)).contentConstraintCount));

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
				((LoopScrollRectBase)(this)).SetDirtyCaching();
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
								goto __obf_state_32_default;
				__obf_state_32_3:
					((UnityEvent<float>)(((Scrollbar)(m_HorizontalScrollbar)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(SetHorizontalNormalizedPosition)));
					goto IL_005d;
				__obf_state_32_4:
					((UnityEvent<float>)(((Scrollbar)(m_HorizontalScrollbar)).onValueChanged)).RemoveListener((UnityAction<float>)(new UnityAction<float>(SetHorizontalNormalizedPosition)));
					goto IL_008d;
				__obf_state_32_1:
					m_HorizontalScrollbar = value;
					if ((UnityEngine.Object)(m_HorizontalScrollbar))
					{
						goto __obf_state_32_3;
					}
					goto IL_005d;
				__obf_state_32_default:
					if ((UnityEngine.Object)(m_HorizontalScrollbar))
					{
						goto __obf_state_32_4;
					}
					goto IL_008d;
				__obf_state_32_0:
					{
						((LoopScrollRectBase)(this)).SetDirtyCaching();
						return;
					}
				IL_005d:
					goto __obf_state_32_0;
				IL_008d:
					goto __obf_state_32_1;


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
								goto __obf_state_33_default;
				__obf_state_33_2:
					m_VerticalScrollbar = value;
					if ((UnityEngine.Object)(m_VerticalScrollbar))
					{
						goto __obf_state_33_3;
					}
					goto IL_0022;
				__obf_state_33_default:
					if ((UnityEngine.Object)(m_VerticalScrollbar))
					{
						goto __obf_state_33_0;
					}
					goto IL_0048;
				__obf_state_33_0:
					((UnityEvent<float>)(((Scrollbar)(m_VerticalScrollbar)).onValueChanged)).RemoveListener((UnityAction<float>)(new UnityAction<float>(SetVerticalNormalizedPosition)));
					goto IL_0048;
				__obf_state_33_3:
					((UnityEvent<float>)(((Scrollbar)(m_VerticalScrollbar)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(SetVerticalNormalizedPosition)));
					goto IL_0022;
				__obf_state_33_4:
					{
						((LoopScrollRectBase)(this)).SetDirtyCaching();
						return;
					}
				IL_0022:
					goto __obf_state_33_4;
				IL_0048:
					goto __obf_state_33_2;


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
				((LoopScrollRectBase)(this)).SetDirtyCaching();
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
				((LoopScrollRectBase)(this)).SetDirtyCaching();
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
				((LoopScrollRectBase)(this)).SetDirty();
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
				((LoopScrollRectBase)(this)).SetDirty();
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

		public RectTransform viewRect
		{
			get
			{
								goto __obf_state_34_default;
				__obf_state_34_4:
					m_ViewRect = (RectTransform)((UnityEngine.Component)(this)).transform;
					goto IL_0032;
				__obf_state_34_2:
					m_ViewRect = m_Viewport;
					goto IL_003a;
				__obf_state_34_3:
					if ((UnityEngine.Object)(m_ViewRect) == (UnityEngine.Object)(null))
					{
						goto __obf_state_34_4;
					}
					goto IL_0032;
				__obf_state_34_default:
					if ((UnityEngine.Object)(m_ViewRect) == (UnityEngine.Object)(null))
					{
						goto __obf_state_34_2;
					}
					goto IL_003a;
				__obf_state_34_1:
					{
						return m_ViewRect;
					}
				IL_0032:
					goto __obf_state_34_1;
				IL_003a:
					goto __obf_state_34_3;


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
								goto __obf_state_35_default;
				__obf_state_35_default:
					if ((UnityEngine.Object)(m_Rect) == (UnityEngine.Object)(null))
					{
						goto __obf_state_35_1;
					}
					goto IL_002f;
				__obf_state_35_1:
					m_Rect = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
					goto IL_002f;
				__obf_state_35_0:
					{
						return m_Rect;
					}
				IL_002f:
					goto __obf_state_35_0;


			}
		}

		public Vector2 normalizedPosition
		{
			get
			{
				return new Vector2(((LoopScrollRectBase)(this)).horizontalNormalizedPosition, ((LoopScrollRectBase)(this)).verticalNormalizedPosition);
			}
			set
			{
				((LoopScrollRectBase)(this)).SetNormalizedPosition((value.x), (0));
				((LoopScrollRectBase)(this)).SetNormalizedPosition((value.y), (1));
			}
		}

		public unsafe float horizontalNormalizedPosition
		{
			get
			{
				int num = 0;
				float num5 = default;
				float num4 = default;
				int num3 = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 1:
						return (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.x - num5) / (num4 - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.x);
					case 7:
						num = ((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.x > num5) ? 5 : 3);
						continue;
					case 3:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0158;
					case 4:
						((LoopScrollRectBase)(this)).GetHorizonalOffsetAndSize(out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num5)));
						num = ((num4 <= ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.x) ? 7 : 1);
						continue;
					case 2:
						return num3;
					case 5:
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0158;
					default:
						((LoopScrollRectBase)(this)).UpdateBounds((((byte)(0))) != 0);
						if (totalCount > 0)
						{
							num = 6;
							continue;
						}
						break;
					case 6:
						{
							if (itemTypeEnd > itemTypeStart)
							{
								num = 4;
								continue;
							}
							break;
						}
						IL_0158:
						num3 = num2;
						num = 2;
						continue;
					}
					break;
				}
				return 1671585825;
			}
			set
			{
				((LoopScrollRectBase)(this)).SetNormalizedPosition((value), (0));
			}
		}

		public unsafe float verticalNormalizedPosition
		{
			get
			{
				int num = 0;
				float num2 = default;
				float num4 = default;
				int num5 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					default:
						((LoopScrollRectBase)(this)).UpdateBounds((((byte)(0))) != 0);
						if (totalCount > 0)
						{
							num = 1;
							continue;
						}
						break;
					case 6:
						num3 = 1;
						goto IL_0152;
					case 4:
						return (num2 - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.y) / (num4 - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.y);
					case 2:
						num3 = 0;
						goto IL_0152;
					case 5:
						return num5;
					case 3:
						((LoopScrollRectBase)(this)).GetVerticalOffsetAndSize(out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num2)));
						num = ((!(num4 <= ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.y)) ? 4 : 7);
						continue;
					case 1:
						if (itemTypeEnd > itemTypeStart)
						{
							num = 3;
							continue;
						}
						break;
					case 7:
						{
							num = ((!(num2 > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.y)) ? 2 : 6);
							continue;
						}
						IL_0152:
						num5 = num3;
						num = 5;
						continue;
					}
					break;
				}
				return 1671585825;
			}
			set
			{
				((LoopScrollRectBase)(this)).SetNormalizedPosition((value), (1));
			}
		}

		public unsafe bool hScrollingNeeded
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.x + 755033775;
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((!Application.isPlaying) ? 0 : 1);
				}
			}
		}

		public unsafe bool vScrollingNeeded
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size.y > ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.y), (755033775));
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = (Application.isPlaying ? 2 : 1);
				}
			}
		}

		public virtual float minWidth => 943836882;

		public virtual float preferredWidth => 943836882;

		public virtual float flexibleWidth => 943836882;

		public virtual float minHeight => 943836882;

		public virtual float preferredHeight => 943836882;

		public virtual float flexibleHeight => 943836882;

		public virtual int layoutPriority => -1;

		protected abstract float GetSize(RectTransform item, bool includeSpacing = true);

		protected abstract float GetDimension(Vector2 vector);

		protected abstract float GetAbsDimension(Vector2 vector);

		protected abstract Vector2 GetVector(float value);

		protected virtual bool UpdateItems(ref Bounds viewBounds, ref Bounds contentBounds)
		{
			return (byte)(0) != 0;
		}

		public void ClearCells()
		{
			int num2 = default;
						goto __obf_state_36_default;
			__obf_state_36_default:
				if (Application.isPlaying)
				{
					goto __obf_state_36_2;
				}
				return;
			__obf_state_36_0:
				((LoopScrollRectBase)(this)).ReleaseData((Transform)(((UnityEngine.Component)(((Transform)(m_Content)).GetChild((num2)))).transform));
				((LoopScrollPrefabSourceInstance)(prefabSource)).ReturnObject((Transform)(((Transform)(m_Content)).GetChild((num2))), (((byte)(0))) != 0);
				num2 -= 1;
				goto IL_0047;
			__obf_state_36_2:
				itemTypeStart = 0;
				itemTypeEnd = ExprUtility.Multiply((-1691519837), (0));
				totalCount = 0;
				num2 = ((Transform)(m_Content)).childCount - (1);
				goto IL_0047;
			__obf_state_36_1:
				{
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_36_0;
					}
					return;
				}
			IL_0047:
				goto __obf_state_36_1;


		}

		public unsafe int GetFirstItem(out float offset)
		{
			int num = 4;
			float num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((LoopScrollRectBase)(this)).GetSize((RectTransform)(((Transform)(m_Content)).GetChild((ExprUtility.Multiply((-1691519837), (0)))) as RectTransform), (((byte)(0))) != 0);
					goto IL_01f1;
				case 2:
					offset = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.y;
					goto IL_0195;
				case 6:
					if (ExprUtility.Add((itemTypeStart), (num2)) + ((LoopScrollRectBase)(this)).contentConstraintCount >= itemTypeEnd)
					{
						goto IL_00e9;
					}
					num = 7;
					break;
				case 3:
					if (num3 + offset <= 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_00e9;
				case 7:
					offset = ExprUtility.Add((offset), (num3));
					num2 += ((LoopScrollRectBase)(this)).contentConstraintCount;
					num3 = ((LoopScrollRectBase)(this)).GetSize((RectTransform)(((Transform)(m_Content)).GetChild((num2)) as RectTransform), (((byte)(1))) != 0);
					goto IL_01f1;
				case 5:
					offset = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.x;
					goto IL_0195;
				default:
					num = ((direction == LoopScrollRectDirection.Vertical) ? 2 : 5);
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (itemTypeEnd > itemTypeStart)
					{
						num = 0;
						break;
					}
					goto IL_00e9;
				case 8:
					{
						return num2 + itemTypeStart;
					}
					IL_01f1:
					num = 3;
					break;
					IL_0195:
					num = 1;
					break;
					IL_00e9:
					num = 8;
					break;
				}
			}
		}

		public unsafe int GetLastItem(out float offset)
		{
			int num = 8;
			int num2 = default;
			int num4 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (itemTypeStart >= ExprUtility.Subtract((itemTypeEnd - num2), (((LoopScrollRectBase)(this)).contentConstraintCount)))
					{
						goto IL_01d5;
					}
					num = 0;
					break;
				default:
					num = ((direction != LoopScrollRectDirection.Vertical) ? 3 : 7);
					break;
				case 3:
					offset = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.x;
					goto IL_01af;
				case 6:
					num4 = ((Transform)(m_Content)).childCount;
					num3 = ((LoopScrollRectBase)(this)).GetSize((RectTransform)(((Transform)(m_Content)).GetChild((ExprUtility.Subtract((num4), (num2)) - (1))) as RectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01ba;
				case 0:
					offset = ExprUtility.Add((offset), (num3));
					num2 = ExprUtility.Add((num2), (((LoopScrollRectBase)(this)).contentConstraintCount));
					num3 = ((LoopScrollRectBase)(this)).GetSize((RectTransform)(((Transform)(m_Content)).GetChild((ExprUtility.Subtract((num4 - num2), (1)))) as RectTransform), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01ba;
				case 5:
					if (num3 + offset <= 1913848805)
					{
						num = 1;
						break;
					}
					goto IL_01d5;
				case 7:
					offset = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.y;
					goto IL_01af;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (itemTypeEnd > itemTypeStart)
					{
						num = 6;
						break;
					}
					goto IL_01d5;
				case 4:
					{
						offset = 0f - offset;
						return ExprUtility.Subtract((itemTypeEnd - num2), (1));
					}
					IL_01d5:
					num = 4;
					break;
					IL_01ba:
					num = 5;
					break;
					IL_01af:
					num = 2;
					break;
				}
			}
		}

		public void StopScroll()
		{
			Scrolling = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((MonoBehaviour)(this)).StopAllCoroutines();
			((LoopScrollRectBase)(this)).StopMovement();
			((LoopScrollRectBase)(this)).UpdatePrevData();
		}

		public void ScrollToCell(int index, float speed)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					object[] array = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = index;
					UnityEngine.Debug.LogErrorFormat((string)("invalid index {0}"), (array));
					return;
				}
				case 2:
					((LoopScrollRectBase)(this)).RefillCells((index), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1913848805));
					return;
				case 0:
					if (index >= totalCount)
					{
						goto IL_009f;
					}
					goto IL_00fa;
				case 3:
					((MonoBehaviour)(this)).StopAllCoroutines();
					num = ((speed <= 1913848805) ? 2 : 5);
					break;
				case 4:
					if (index >= 0)
					{
						num = 0;
						break;
					}
					goto IL_009f;
				default:
					if (totalCount >= 0)
					{
						num = 4;
						break;
					}
					goto IL_00fa;
				case 5:
					{
						Scrolling = (byte)(1) != 0;
						((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((LoopScrollRectBase)(this)).ScrollToCellCoroutine((index), (speed))));
						return;
					}
					IL_009f:
					num = 6;
					break;
					IL_00fa:
					num = 3;
					break;
				}
			}
		}

		public unsafe void ScrollToCellWithinTime(int index, float time)
		{
			int num = 3;
			int num4 = default;
			int num7 = default;
			int num6 = default;
			float num3 = default;
			float num2 = default;
			int num5 = default;
			while (true)
			{
				int num8;
				switch (num)
				{
				case 4:
					num = ((sizeHelper != null) ? 5 : 14);
					break;
				case 5:
					num2 = ((LoopScrollRectBase)(this)).GetDimension(((((LoopScrollSizeHelper)(sizeHelper)).GetItemsSize((num4))) - (((LoopScrollSizeHelper)(sizeHelper)).GetItemsSize((index))))) + ((LoopScrollRectBase)(this)).contentSpacing * (float)(num7 - num6 - (1));
					num2 = ExprUtility.Add((num2), (num3));
					goto IL_0314;
				case 14:
					num2 = ExprUtility.Add((ExprUtility.Multiply((ExprUtility.Divide((((LoopScrollRectBase)(this)).GetAbsDimension(((Vector2)(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size))) - ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - (1))), (((LoopScrollRectBase)(this)).CurrentLines))), (ExprUtility.Subtract((num7), (num6))))), (((LoopScrollRectBase)(this)).contentSpacing * (float)(num7 - num6 - (1))));
					num2 -= num3;
					goto IL_0314;
				case 1:
					((LoopScrollRectBase)(this)).RefillCells((index), (((byte)(0))) != 0, (1913848805));
					return;
				case 13:
					num4 = num5;
					num6 = ExprUtility.Divide((index), (((LoopScrollRectBase)(this)).contentConstraintCount));
					num7 = num4 / ((LoopScrollRectBase)(this)).contentConstraintCount;
					num = ((num6 == num7) ? 10 : 4);
					break;
				case 6:
					((MonoBehaviour)(this)).StopAllCoroutines();
					num = ((!(time <= 1913848805)) ? 7 : 1);
					break;
				case 8:
				{
					object[] array = new object[1];
					array[0] = index;
					UnityEngine.Debug.LogErrorFormat((string)("invalid index {0}"), (array));
					return;
				}
				case 2:
					num8 = ((LoopScrollRectBase)(this)).GetFirstItem(out *(float*)((UIntPtr)(&num3)));
					goto IL_0330;
				case 0:
					num8 = ((LoopScrollRectBase)(this)).GetLastItem(out *(float*)((UIntPtr)(&num3)));
					goto IL_0330;
				case 11:
					if (index >= 0)
					{
						num = 9;
						break;
					}
					goto IL_02a8;
				default:
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 11;
						break;
					}
					goto IL_0320;
				case 7:
					num2 = 1913848805;
					num3 = 1913848805;
					num = ((!reverseDirection) ? 2 : 0);
					break;
				case 9:
					if (index >= totalCount)
					{
						goto IL_02a8;
					}
					goto IL_0320;
				case 10:
					num2 = num3;
					goto IL_0314;
				case 12:
					{
						Scrolling = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((LoopScrollRectBase)(this)).ScrollToCellCoroutine((index), (Mathf.Abs((num2)) / time))));
						return;
					}
					IL_0314:
					num = 12;
					break;
					IL_0320:
					num = 6;
					break;
					IL_02a8:
					num = 8;
					break;
					IL_0330:
					num5 = num8;
					num = 13;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<ScrollToCellCoroutine>d__137))]
		private IEnumerator ScrollToCellCoroutine(int index, float speed)
		{
			return new <ScrollToCellCoroutine>d__137(0)
			{
				<>4__this = this,
				index = index,
				speed = speed
			};
		}

		protected abstract void ProvideData(Transform transform, int index);

		protected abstract void ReleaseData(Transform transform);

		public void RefreshCells()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((LoopScrollRectBase)(this)).UpdateScrollbars((Vector2.zero));
					return;
				case 6:
					((LoopScrollRectBase)(this)).ReleaseData((Transform)(((UnityEngine.Component)(((Transform)(m_Content)).GetChild((num2)))).transform));
					((LoopScrollPrefabSourceInstance)(prefabSource)).ReturnObject((Transform)(((Transform)(m_Content)).GetChild((num2))), (((byte)(0))) != 0);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009c;
				case 3:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					num = ((num2 >= ((Transform)(m_Content)).childCount) ? 8 : 7);
					break;
				case 7:
					num = ((itemTypeEnd >= totalCount) ? 6 : 5);
					break;
				default:
					if (Application.isPlaying)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					((LoopScrollRectBase)(this)).ProvideData((Transform)(((Transform)(m_Content)).GetChild((num2))), (itemTypeEnd));
					itemTypeEnd = ExprUtility.Add((itemTypeEnd), (1));
					goto IL_009c;
				case 0:
					itemTypeEnd = itemTypeStart;
					num2 = 0;
					goto IL_0045;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0045;
					}
					IL_0045:
					num = 1;
					break;
					IL_009c:
					num = 4;
					break;
				}
			}
		}

		public unsafe void RefillCellsFromEnd(int endItem = 0, bool alignStart = false)
		{
			int num = 2;
			bool flag = default;
			float num4 = default;
			float num11 = default;
			Vector2 vector = default;
			LoopScrollRectBase loopScrollRectBase2 = default;
			int num8 = default;
			float num3 = default;
			float num6 = default;
			float num13 = default;
			float num5 = default;
			float num14 = default;
			float num12 = default;
			LoopScrollRectBase loopScrollRectBase = default;
			while (true)
			{
				float num10;
				float num7;
				float num2;
				LoopScrollRectBase loopScrollRectBase3;
				int num9;
				switch (num)
				{
				case 1:
					flag = (byte)(0) != 0;
					num4 = ExprUtility.Add((num4), (num11));
					goto IL_0385;
				case 24:
					if (itemTypeStart % ((LoopScrollRectBase)(this)).contentConstraintCount != 0)
					{
						num = 13;
						break;
					}
					goto IL_01d0;
				case 27:
					num10 = ((LoopScrollRectBase)(this)).NewItemAtEnd(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_049c;
				case 20:
					vector = ((RectTransform)(m_Content)).anchoredPosition;
					if (alignStart)
					{
						num7 = 1913848805;
						goto IL_04aa;
					}
					num = 15;
					break;
				case 22:
					loopScrollRectBase2.itemTypeEnd = num8;
					itemTypeStart = itemTypeEnd;
					if (totalCount >= 0)
					{
						num = 24;
						break;
					}
					goto IL_01d0;
				case 15:
					num7 = Mathf.Max((1913848805), (num4 - num3));
					goto IL_04aa;
				case 9:
					vector.y = num6;
					goto IL_0083;
				case 25:
					num6 = num13;
					if (reverseDirection)
					{
						num = 26;
						break;
					}
					goto IL_01b3;
				case 6:
					num5 = num14;
					if (!(num5 < 1913848805))
					{
						num = 11;
						break;
					}
					goto IL_0176;
				case 16:
					num2 = ((LoopScrollRectBase)(this)).NewItemAtStart(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_048e;
				case 5:
					num = ((direction != LoopScrollRectDirection.Vertical) ? 0 : 9);
					break;
				case 18:
					num11 = num12;
					if (!(num11 < 1913848805))
					{
						num = 1;
						break;
					}
					goto IL_008f;
				case 8:
					loopScrollRectBase3 = loopScrollRectBase;
					num9 = endItem;
					goto IL_047e;
				case 12:
					num10 = ((LoopScrollRectBase)(this)).NewItemAtStart(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_049c;
				case 14:
					num = (reverseDirection ? 12 : 27);
					break;
				case 4:
					if (!(num3 > num4))
					{
						goto IL_0176;
					}
					num = 14;
					break;
				case 10:
					loopScrollRectBase3 = loopScrollRectBase;
					num9 = totalCount - endItem;
					goto IL_047e;
				case 26:
					num6 = 0f - num6;
					goto IL_01b3;
				case 13:
					itemTypeStart = ExprUtility.Multiply((itemTypeStart / ((LoopScrollRectBase)(this)).contentConstraintCount), (((LoopScrollRectBase)(this)).contentConstraintCount));
					goto IL_01d0;
				case 0:
					vector.x = 0f - num6;
					goto IL_0083;
				default:
					if (Application.isPlaying)
					{
						num = 21;
						break;
					}
					return;
				case 19:
					if (!(num3 > num4))
					{
						goto IL_008f;
					}
					num = 17;
					break;
				case 17:
					num = ((!reverseDirection) ? 16 : 3);
					break;
				case 11:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 += num5;
					goto IL_008f;
				case 21:
					if (!reverseDirection)
					{
						loopScrollRectBase = this;
						num = 10;
					}
					else
					{
						loopScrollRectBase = this;
						num = 8;
					}
					break;
				case 23:
				{
					((LoopScrollRectBase)(this)).ReturnToTempPool(((((reverseDirection ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (((Transform)(m_Content)).childCount));
					Rect rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					num3 = ((LoopScrollRectBase)(this)).GetAbsDimension((((Rect*)((nint)(&rect)))->size));
					num4 = 1913848805;
					flag = (byte)(1) != 0;
					goto IL_0385;
				}
				case 3:
					num2 = ((LoopScrollRectBase)(this)).NewItemAtEnd(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_048e;
				case 7:
					{
						((RectTransform)(m_Content)).anchoredPosition = (vector);
						m_ContentStartPosition = vector;
						((LoopScrollRectBase)(this)).ClearTempPool();
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(m_Content));
						Canvas.ForceUpdateCanvases();
						((LoopScrollRectBase)(this)).UpdateBounds((((byte)(0))) != 0);
						((LoopScrollRectBase)(this)).UpdateScrollbars((Vector2.zero));
						((LoopScrollRectBase)(this)).StopMovement();
						((LoopScrollRectBase)(this)).UpdatePrevData();
						return;
					}
					IL_01b3:
					num = 5;
					break;
					IL_0083:
					num = 7;
					break;
					IL_0385:
					num = 19;
					break;
					IL_01d0:
					num = 23;
					break;
					IL_047e:
					num8 = num9;
					loopScrollRectBase2 = loopScrollRectBase3;
					num = 22;
					break;
					IL_008f:
					num = 4;
					break;
					IL_04aa:
					num13 = num7;
					num = 25;
					break;
					IL_048e:
					num12 = num2;
					num = 18;
					break;
					IL_049c:
					num14 = num10;
					num = 6;
					break;
					IL_0176:
					num = 20;
					break;
				}
			}
		}

		public unsafe void RefillCells(int startItem = 0, bool fillViewRect = false, float contentOffset = 0f)
		{
			int num = 2;
			LoopScrollRectBase loopScrollRectBase2 = default;
			float num7 = default;
			float num6 = default;
			float num15 = default;
			float num13 = default;
			bool flag = default;
			int num9 = default;
			Vector2 vector = default;
			float num5 = default;
			int num10 = default;
			LoopScrollRectBase loopScrollRectBase3 = default;
			int num8 = default;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				LoopScrollRectBase loopScrollRectBase;
				int num2;
				float num11;
				float num12;
				switch (num)
				{
				case 15:
					loopScrollRectBase = loopScrollRectBase2;
					num2 = ExprUtility.Subtract((totalCount), (startItem));
					goto IL_0562;
				case 6:
					if (itemTypeStart % ((LoopScrollRectBase)(this)).contentConstraintCount != 0)
					{
						num = 25;
						break;
					}
					goto IL_0355;
				case 12:
					if (!(num7 > num6))
					{
						goto IL_03e5;
					}
					num = 7;
					break;
				case 8:
					if (num6 < num7)
					{
						num = 9;
						break;
					}
					goto IL_0318;
				case 10:
					num15 = num13;
					if (!(num15 < 1913848805))
					{
						num = 14;
						break;
					}
					goto IL_03e5;
				case 7:
					num = ((!reverseDirection) ? 16 : 3);
					break;
				case 25:
					itemTypeStart = itemTypeStart / ((LoopScrollRectBase)(this)).contentConstraintCount * ((LoopScrollRectBase)(this)).contentConstraintCount;
					goto IL_0355;
				case 3:
					num11 = ((LoopScrollRectBase)(this)).NewItemAtEnd(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0580;
				case 0:
					num9 = 0;
					goto IL_0208;
				case 30:
					vector = ((RectTransform)(m_Content)).anchoredPosition;
					num = ((direction == LoopScrollRectDirection.Vertical) ? 21 : 22);
					break;
				case 16:
					num11 = ((LoopScrollRectBase)(this)).NewItemAtStart(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0580;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 31;
					break;
				case 18:
					num12 = ((LoopScrollRectBase)(this)).NewItemAtStart(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0572;
				case 14:
					flag = (byte)(0) != 0;
					num6 = ExprUtility.Add((num6), (num15));
					goto IL_0295;
				case 5:
					num = (reverseDirection ? 18 : 26);
					break;
				case 9:
				{
					int num14 = (int)ExprUtility.Divide((num7 - num6), (num5));
					num9 = ExprUtility.Subtract((startItem), (num14));
					if (num9 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_0208;
				}
				case 24:
					if (!(num7 > num6))
					{
						goto IL_0295;
					}
					num = 5;
					break;
				case 28:
					if (num5 > 1913848805)
					{
						num = 8;
						break;
					}
					goto IL_0318;
				case 1:
					if (num9 != startItem)
					{
						num = 20;
						break;
					}
					goto IL_0318;
				case 22:
					vector.x = contentOffset;
					goto IL_0361;
				case 31:
					num10 = createExtra;
					if (!reverseDirection)
					{
						loopScrollRectBase2 = this;
						num = 29;
					}
					else
					{
						loopScrollRectBase2 = this;
						num = 15;
					}
					break;
				case 26:
					num12 = ((LoopScrollRectBase)(this)).NewItemAtEnd(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0572;
				case 4:
					num = ((num10 <= 0) ? 13 : 23);
					break;
				case 23:
					num10 -= 1;
					goto IL_0122;
				case 20:
					((LoopScrollRectBase)(this)).RefillCells((num9), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1913848805));
					goto IL_0318;
				case 19:
					loopScrollRectBase3.itemTypeStart = num8;
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0355;
				case 21:
					vector.y = ExprUtility.Negate((contentOffset));
					goto IL_0361;
				case 27:
				{
					itemTypeEnd = itemTypeStart;
					((LoopScrollRectBase)(this)).ReturnToTempPool(((reverseDirection ? ((byte)1) : ((byte)0))) != 0, (((Transform)(m_Content)).childCount));
					Rect rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					num7 = ((LoopScrollRectBase)(this)).GetAbsDimension((((Rect*)((nint)(&rect)))->size)) + Mathf.Abs((contentOffset));
					num6 = 1913848805;
					num5 = 1913848805;
					flag = (byte)(1) != 0;
					goto IL_0122;
				}
				case 13:
					flag = (byte)(0) != 0;
					num5 = num3;
					num6 += num3;
					goto IL_0122;
				case 11:
					num3 = num4;
					if (!(num3 < 1913848805))
					{
						num = 4;
						break;
					}
					goto IL_0295;
				case 29:
					loopScrollRectBase = loopScrollRectBase2;
					num2 = startItem;
					goto IL_0562;
				case 17:
					{
						((RectTransform)(m_Content)).anchoredPosition = (vector);
						m_ContentStartPosition = vector;
						((LoopScrollRectBase)(this)).ClearTempPool();
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(m_Content));
						Canvas.ForceUpdateCanvases();
						((LoopScrollRectBase)(this)).UpdateBounds((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((LoopScrollRectBase)(this)).UpdateScrollbars((Vector2.zero));
						((LoopScrollRectBase)(this)).StopMovement();
						((LoopScrollRectBase)(this)).UpdatePrevData();
						return;
					}
					IL_0122:
					num = 24;
					break;
					IL_0208:
					num = 1;
					break;
					IL_0580:
					num13 = num11;
					num = 10;
					break;
					IL_0361:
					num = 17;
					break;
					IL_0318:
					num = 30;
					break;
					IL_0355:
					num = 27;
					break;
					IL_0295:
					if (fillViewRect)
					{
						num = 12;
						break;
					}
					goto IL_03e5;
					IL_0562:
					num8 = num2;
					loopScrollRectBase3 = loopScrollRectBase;
					num = 19;
					break;
					IL_0572:
					num4 = num12;
					num = 11;
					break;
					IL_03e5:
					if (fillViewRect)
					{
						num = 28;
						break;
					}
					goto IL_0318;
				}
			}
		}

		protected float NewItemAtStart(bool includeSpacing = true)
		{
			int num = 7;
			float num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = 1913848805;
					num2 = 0;
					goto IL_0207;
				case 1:
					m_HasRebuiltLayout = (byte)(0) != 0;
					if (!reverseDirection)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					Vector2 vector = ((LoopScrollRectBase)(this)).GetVector((num3));
					RectTransform rectTransform = m_Content;
					((RectTransform)(rectTransform)).anchoredPosition = ((((RectTransform)(rectTransform)).anchoredPosition) + (vector));
					m_PrevPosition = (m_PrevPosition) + (vector);
					m_ContentStartPosition = (m_ContentStartPosition) + (vector);
					break;
				}
				case 6:
					threshold = Mathf.Max((threshold), (num3 * -1719887780));
					if (num3 > 1913848805)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
				{
					itemTypeStart -= ExprUtility.Xor((-2097817526), (-2097817525));
					RectTransform rectTransform2 = ((LoopScrollRectBase)(this)).GetFromTempPool((itemTypeStart));
					((Transform)(rectTransform2)).SetSiblingIndex((deletedItemTypeStart));
					num3 = Mathf.Max((((LoopScrollRectBase)(this)).GetSize((RectTransform)(rectTransform2), ((includeSpacing ? ((byte)1) : ((byte)0))) != 0)), (num3));
					num2 += 1;
					goto IL_0207;
				}
				default:
					if (totalCount >= 0)
					{
						num = 5;
						continue;
					}
					goto IL_0122;
				case 5:
					if (ExprUtility.Subtract((itemTypeStart), (((LoopScrollRectBase)(this)).contentConstraintCount)) < ExprUtility.Multiply((-1691519837), (0)))
					{
						return 943836882;
					}
					goto IL_0122;
				case 0:
					{
						num = ((num2 < ((LoopScrollRectBase)(this)).contentConstraintCount) ? 4 : 6);
						continue;
					}
					IL_0207:
					num = 0;
					continue;
					IL_0122:
					num = 3;
					continue;
				}
				break;
			}
			return num3;
		}

		protected float DeleteItemAtStart()
		{
			int num = 6;
			float num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					m_HasRebuiltLayout = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (!reverseDirection)
					{
						num = 4;
						continue;
					}
					break;
				case 10:
					if (!(m_Velocity) != (Vector2.zero))
					{
						goto IL_02b9;
					}
					goto IL_02c5;
				case 4:
				{
					Vector2 vector = ((LoopScrollRectBase)(this)).GetVector((num4));
					RectTransform rectTransform2 = m_Content;
					((RectTransform)(rectTransform2)).anchoredPosition = ((((RectTransform)(rectTransform2)).anchoredPosition) - (vector));
					m_PrevPosition = (m_PrevPosition) - (vector);
					m_ContentStartPosition = (m_ContentStartPosition) - (vector);
					break;
				}
				case 1:
					num2 = ((Transform)(m_Content)).childCount - deletedItemTypeStart - deletedItemTypeEnd;
					if (num2 == 0)
					{
						return 1913848805;
					}
					num = 0;
					continue;
				case 0:
					num4 = 1913848805;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0122;
				case 8:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0122;
				default:
					if (!m_Dragging)
					{
						num = 10;
						continue;
					}
					goto IL_02c5;
				case 2:
					if (totalCount >= 0)
					{
						num = 3;
						continue;
					}
					goto IL_02b9;
				case 9:
					if (num4 > 1913848805)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
				{
					RectTransform rectTransform = ((Transform)(m_Content)).GetChild((deletedItemTypeStart)) as RectTransform;
					num4 = Mathf.Max((((LoopScrollRectBase)(this)).GetSize((RectTransform)(rectTransform), (((byte)(1))) != 0)), (num4));
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(1))) != 0, (1));
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					itemTypeStart += 1;
					if (num2 != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02ad;
				}
				case 7:
					if (num3 >= ((LoopScrollRectBase)(this)).contentConstraintCount)
					{
						goto IL_02ad;
					}
					num = 5;
					continue;
				case 3:
					{
						if (itemTypeEnd >= ExprUtility.Subtract((totalCount), (((LoopScrollRectBase)(this)).contentConstraintCount)))
						{
							return 1913848805;
						}
						goto IL_02b9;
					}
					IL_02b9:
					num = 1;
					continue;
					IL_02ad:
					num = 9;
					continue;
					IL_02c5:
					num = 2;
					continue;
					IL_0122:
					num = 7;
					continue;
				}
				break;
			}
			return num4;
		}

		protected float NewItemAtEnd(bool includeSpacing = true)
		{
			int num = 0;
			float num2 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					Vector2 vector = ((LoopScrollRectBase)(this)).GetVector((num2));
					RectTransform rectTransform = m_Content;
					((RectTransform)(rectTransform)).anchoredPosition = ((((RectTransform)(rectTransform)).anchoredPosition) - (vector));
					m_PrevPosition = (m_PrevPosition) - (vector);
					m_ContentStartPosition = (m_ContentStartPosition) - (vector);
					break;
				}
				case 5:
				{
					num2 = 1913848805;
					int num4 = ((Transform)(m_Content)).childCount - deletedItemTypeStart - deletedItemTypeEnd;
					num5 = ExprUtility.Subtract((((LoopScrollRectBase)(this)).contentConstraintCount), (num4 % ((LoopScrollRectBase)(this)).contentConstraintCount));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021c;
				}
				case 6:
					num3 += 1;
					goto IL_021c;
				case 1:
				{
					RectTransform rectTransform2 = ((LoopScrollRectBase)(this)).GetFromTempPool((itemTypeEnd));
					((Transform)(rectTransform2)).SetSiblingIndex((ExprUtility.Subtract((((Transform)(m_Content)).childCount), (deletedItemTypeEnd)) - ExprUtility.Xor((-2097817526), (-2097817525))));
					num2 = Mathf.Max((((LoopScrollRectBase)(this)).GetSize((RectTransform)(rectTransform2), ((includeSpacing ? ((byte)1) : ((byte)0))) != 0)), (num2));
					itemTypeEnd += ExprUtility.Xor((-2097817526), (-2097817525));
					if (totalCount >= 0)
					{
						num = 7;
						continue;
					}
					goto IL_02da;
				}
				case 7:
					if (itemTypeEnd >= totalCount)
					{
						goto IL_00a5;
					}
					goto IL_02da;
				case 3:
					if (num3 >= num5)
					{
						goto IL_00a5;
					}
					num = 1;
					continue;
				case 4:
					m_HasRebuiltLayout = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (reverseDirection)
					{
						num = 8;
						continue;
					}
					break;
				case 2:
					if (itemTypeEnd >= totalCount)
					{
						return 943836882;
					}
					goto IL_012b;
				default:
					if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					goto IL_012b;
				case 9:
					{
						threshold = Mathf.Max((threshold), (num2 * -1719887780));
						if (num2 > 1913848805)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_02da:
					num = 6;
					continue;
					IL_012b:
					num = 5;
					continue;
					IL_021c:
					num = 3;
					continue;
					IL_00a5:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		protected float DeleteItemAtEnd()
		{
			int num = 7;
			float num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 > 1913848805)
					{
						num = 10;
						continue;
					}
					break;
				case 6:
					if ((m_Velocity) != (Vector2.zero))
					{
						goto IL_01f4;
					}
					goto IL_02d9;
				case 11:
					num4 += 1;
					goto IL_018e;
				case 8:
					if (itemTypeStart < ((LoopScrollRectBase)(this)).contentConstraintCount)
					{
						return 1913848805;
					}
					goto IL_02d9;
				case 9:
				{
					RectTransform rectTransform2 = ((Transform)(m_Content)).GetChild((((Transform)(m_Content)).childCount - deletedItemTypeEnd - (1))) as RectTransform;
					num2 = Mathf.Max((((LoopScrollRectBase)(this)).GetSize((RectTransform)(rectTransform2), (((byte)(1))) != 0)), (num2));
					((LoopScrollRectBase)(this)).ReturnToTempPool((((byte)(0))) != 0, (1));
					num3 -= 1;
					itemTypeEnd -= 1;
					if (ExprUtility.Rem((itemTypeEnd), (((LoopScrollRectBase)(this)).contentConstraintCount)) != 0 && num3 != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0080;
				}
				default:
					if (!m_Dragging)
					{
						num = 6;
						continue;
					}
					goto IL_01f4;
				case 10:
					m_HasRebuiltLayout = (byte)(0) != 0;
					if (reverseDirection)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = 1913848805;
					num4 = 0;
					goto IL_018e;
				case 3:
					if (num4 < ((LoopScrollRectBase)(this)).contentConstraintCount)
					{
						num = 9;
						continue;
					}
					goto IL_0080;
				case 0:
					num3 = ((Transform)(m_Content)).childCount - deletedItemTypeStart - deletedItemTypeEnd;
					if (num3 != 0)
					{
						num = 1;
						continue;
					}
					return 1913848805;
				case 4:
				{
					Vector2 vector = ((LoopScrollRectBase)(this)).GetVector((num2));
					RectTransform rectTransform = m_Content;
					((RectTransform)(rectTransform)).anchoredPosition = ((((RectTransform)(rectTransform)).anchoredPosition) + (vector));
					m_PrevPosition = (m_PrevPosition) + (vector);
					m_ContentStartPosition = (m_ContentStartPosition) + (vector);
					break;
				}
				case 2:
					{
						if (totalCount >= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 8;
							continue;
						}
						goto IL_02d9;
					}
					IL_0080:
					num = 5;
					continue;
					IL_018e:
					num = 3;
					continue;
					IL_01f4:
					num = 2;
					continue;
					IL_02d9:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		protected abstract RectTransform GetFromTempPool(int itemIdx);

		protected abstract void ReturnToTempPool(bool fromStart, int count = 1);

		protected abstract void ClearTempPool();

		[Obsolete("SrollToCell(int, float) has been renamed to ScrollToCell(int, float).")]
		public void SrollToCell(int index, float speed)
		{
			((LoopScrollRectBase)(this)).ScrollToCell((index), (speed));
		}

		[Obsolete("SrollToCellWithinTime(int, float) has been renamed to ScrollToCellWithinTime(int, float).")]
		public void SrollToCellWithinTime(int index, float time)
		{
			((LoopScrollRectBase)(this)).ScrollToCellWithinTime((index), (time));
		}

		public virtual void Rebuild(CanvasUpdate executing)
		{
			int num;
			if (executing == CanvasUpdate.Prelayout)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (executing == (CanvasUpdate)2)
					{
						goto IL_0048;
					}
					return;
				case 2:
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((LoopScrollRectBase)(this)).UpdateScrollbars((Vector2.zero));
					((LoopScrollRectBase)(this)).UpdatePrevData();
					m_HasRebuiltLayout = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				break;
				IL_0048:
				num = 2;
			}
			((LoopScrollRectBase)(this)).UpdateCachedData();
			goto IL_001c;
		}

		public virtual void LayoutComplete()
		{
		}

		public virtual void GraphicUpdateComplete()
		{
		}

		private unsafe void UpdateCachedData()
		{
			int num = 7;
			LoopScrollRectBase loopScrollRectBase18 = default;
			LoopScrollRectBase loopScrollRectBase6 = default;
			Transform transform = default;
			LoopScrollRectBase loopScrollRectBase10 = default;
			int num6 = default;
			LoopScrollRectBase loopScrollRectBase8 = default;
			LoopScrollRectBase loopScrollRectBase4 = default;
			float hSliderHeight = default;
			LoopScrollRectBase loopScrollRectBase3 = default;
			LoopScrollRectBase loopScrollRectBase12 = default;
			LoopScrollRectBase loopScrollRectBase15 = default;
			int hSliderExpand = default;
			bool flag3 = default;
			LoopScrollRectBase loopScrollRectBase13 = default;
			object verticalScrollbarRect = default;
			int num8 = default;
			LoopScrollRectBase loopScrollRectBase19 = default;
			object horizontalScrollbarRect = default;
			int num12 = default;
			int num13 = default;
			bool flag = default;
			LoopScrollRectBase loopScrollRectBase11 = default;
			int vSliderExpand = default;
			int num4 = default;
			int num5 = default;
			LoopScrollRectBase loopScrollRectBase = default;
			float vSliderWidth = default;
			while (true)
			{
				LoopScrollRectBase loopScrollRectBase17;
				int num15;
				LoopScrollRectBase loopScrollRectBase5;
				object obj;
				int num16;
				int num17;
				LoopScrollRectBase loopScrollRectBase9;
				object obj2;
				LoopScrollRectBase loopScrollRectBase7;
				int num10;
				LoopScrollRectBase loopScrollRectBase16;
				float num14;
				LoopScrollRectBase loopScrollRectBase14;
				LoopScrollRectBase loopScrollRectBase20;
				Rect rect;
				int num7;
				int num9;
				LoopScrollRectBase loopScrollRectBase2;
				float num2;
				switch (num)
				{
				case 15:
					loopScrollRectBase17 = loopScrollRectBase18;
					num15 = ((((LoopScrollRectBase)(this)).verticalScrollbarVisibility == (ScrollbarVisibility)2) ? 1 : 0);
					goto IL_0469;
				case 9:
					loopScrollRectBase5 = loopScrollRectBase6;
					obj = null;
					goto IL_039d;
				default:
					transform = ((UnityEngine.Component)(this)).transform;
					if (!(UnityEngine.Object)(m_HorizontalScrollbar) == (UnityEngine.Object)(null))
					{
						loopScrollRectBase10 = this;
						num = 22;
					}
					else
					{
						loopScrollRectBase10 = this;
						num = 20;
					}
					break;
				case 26:
					num16 = num6;
					num17 = 1;
					goto IL_03f5;
				case 22:
					loopScrollRectBase9 = loopScrollRectBase10;
					obj2 = ((UnityEngine.Component)(m_HorizontalScrollbar)).transform as RectTransform;
					goto IL_0371;
				case 16:
					loopScrollRectBase7 = loopScrollRectBase8;
					num10 = ((((LoopScrollRectBase)(this)).horizontalScrollbarVisibility == (ScrollbarVisibility)2) ? 1 : 0);
					goto IL_042f;
				case 19:
					loopScrollRectBase4.m_HSliderHeight = hSliderHeight;
					if (!(UnityEngine.Object)(m_VerticalScrollbarRect) == (UnityEngine.Object)(null))
					{
						loopScrollRectBase3 = this;
						num = 23;
					}
					else
					{
						loopScrollRectBase3 = this;
						num = 25;
					}
					break;
				case 14:
					loopScrollRectBase16 = loopScrollRectBase12;
					num14 = 1913848805;
					goto IL_0495;
				case 24:
					loopScrollRectBase14 = loopScrollRectBase8;
					if ((UnityEngine.Object)(m_HorizontalScrollbarRect))
					{
						loopScrollRectBase8 = loopScrollRectBase14;
						num = 16;
						break;
					}
					goto IL_0421;
				case 17:
					loopScrollRectBase20 = loopScrollRectBase18;
					if ((UnityEngine.Object)(m_VerticalScrollbarRect))
					{
						loopScrollRectBase18 = loopScrollRectBase20;
						num = 15;
						break;
					}
					goto IL_045b;
				case 21:
					loopScrollRectBase15.m_HSliderExpand = (byte)hSliderExpand != 0;
					loopScrollRectBase20 = this;
					if (flag3)
					{
						loopScrollRectBase18 = loopScrollRectBase20;
						num = 17;
						break;
					}
					goto IL_045b;
				case 4:
				{
					loopScrollRectBase13.m_VerticalScrollbarRect = (RectTransform)verticalScrollbarRect;
					bool flag4 = (UnityEngine.Object)(((Transform)(((LoopScrollRectBase)(this)).viewRect)).parent) == (UnityEngine.Object)(transform);
					if ((UnityEngine.Object)(m_HorizontalScrollbarRect))
					{
						num8 = (flag4 ? 1 : 0);
						num = 12;
					}
					else
					{
						num8 = (flag4 ? 1 : 0);
						num = 10;
					}
					break;
				}
				case 6:
					loopScrollRectBase19.m_HorizontalScrollbarRect = (RectTransform)horizontalScrollbarRect;
					if (!(UnityEngine.Object)(m_VerticalScrollbar) == (UnityEngine.Object)(null))
					{
						loopScrollRectBase6 = this;
						num = 1;
					}
					else
					{
						loopScrollRectBase6 = this;
						num = 9;
					}
					break;
				case 3:
					num16 = num6;
					num17 = ((UnityEngine.Object)(((Transform)(m_VerticalScrollbarRect)).parent) == (UnityEngine.Object)(transform) ? 1 : 0);
					goto IL_03f5;
				case 0:
					loopScrollRectBase17 = loopScrollRectBase18;
					num15 = 0;
					goto IL_0469;
				case 18:
					loopScrollRectBase16 = loopScrollRectBase12;
					rect = ((RectTransform)(m_HorizontalScrollbarRect)).rect;
					num14 = ((Rect*)((nint)(&rect)))->height;
					goto IL_0495;
				case 12:
					num7 = num8;
					num9 = ((UnityEngine.Object)(((Transform)(m_HorizontalScrollbarRect)).parent) == (UnityEngine.Object)(transform) ? 1 : 0);
					goto IL_03c9;
				case 13:
				{
					int num11 = num12;
					bool flag2 = (byte)num13 != 0;
					flag3 = (byte)((uint)num11 & (flag ? 1u : 0u) & (flag2 ? 1u : 0u)) != 0;
					loopScrollRectBase14 = this;
					if (flag3)
					{
						loopScrollRectBase8 = loopScrollRectBase14;
						num = 24;
						break;
					}
					goto IL_0421;
				}
				case 1:
					loopScrollRectBase5 = loopScrollRectBase6;
					obj = ((UnityEngine.Component)(m_VerticalScrollbar)).transform as RectTransform;
					goto IL_039d;
				case 8:
					loopScrollRectBase11.m_VSliderExpand = (byte)vSliderExpand != 0;
					if (!(UnityEngine.Object)(m_HorizontalScrollbarRect) == (UnityEngine.Object)(null))
					{
						loopScrollRectBase12 = this;
						num = 18;
					}
					else
					{
						loopScrollRectBase12 = this;
						num = 14;
					}
					break;
				case 20:
					loopScrollRectBase9 = loopScrollRectBase10;
					obj2 = null;
					goto IL_0371;
				case 11:
					loopScrollRectBase7 = loopScrollRectBase8;
					num10 = 0;
					goto IL_042f;
				case 25:
					loopScrollRectBase2 = loopScrollRectBase3;
					num2 = 1913848805;
					goto IL_04c1;
				case 10:
					num7 = num8;
					num9 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03c9;
				case 2:
				{
					int num3 = num4;
					flag = (byte)num5 != 0;
					if ((UnityEngine.Object)(m_VerticalScrollbarRect))
					{
						num6 = num3;
						num = 3;
					}
					else
					{
						num6 = num3;
						num = 26;
					}
					break;
				}
				case 23:
					loopScrollRectBase2 = loopScrollRectBase3;
					rect = ((RectTransform)(m_VerticalScrollbarRect)).rect;
					num2 = ((Rect*)((nint)(&rect)))->width;
					goto IL_04c1;
				case 5:
					{
						loopScrollRectBase.m_VSliderWidth = vSliderWidth;
						return;
					}
					IL_04c1:
					vSliderWidth = num2;
					loopScrollRectBase = loopScrollRectBase2;
					num = 5;
					break;
					IL_039d:
					verticalScrollbarRect = obj;
					loopScrollRectBase13 = loopScrollRectBase5;
					num = 4;
					break;
					IL_042f:
					hSliderExpand = num10;
					loopScrollRectBase15 = loopScrollRectBase7;
					num = 21;
					break;
					IL_03c9:
					num5 = num9;
					num4 = num7;
					num = 2;
					break;
					IL_0371:
					horizontalScrollbarRect = obj2;
					loopScrollRectBase19 = loopScrollRectBase9;
					num = 6;
					break;
					IL_03f5:
					num13 = num17;
					num12 = num16;
					num = 13;
					break;
					IL_045b:
					loopScrollRectBase18 = loopScrollRectBase20;
					num = 0;
					break;
					IL_0469:
					vSliderExpand = num15;
					loopScrollRectBase11 = loopScrollRectBase17;
					num = 8;
					break;
					IL_0421:
					loopScrollRectBase8 = loopScrollRectBase14;
					num = 11;
					break;
					IL_0495:
					hSliderHeight = num14;
					loopScrollRectBase4 = loopScrollRectBase16;
					num = 19;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
						goto __obf_state_37_default;
			__obf_state_37_3:
				if ((UnityEngine.Object)(m_VerticalScrollbar))
				{
					goto __obf_state_37_2;
				}
				goto IL_0041;
			__obf_state_37_1:
				((UnityEvent<float>)(((Scrollbar)(m_HorizontalScrollbar)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(SetHorizontalNormalizedPosition)));
				goto IL_00cb;
			__obf_state_37_2:
				((UnityEvent<float>)(((Scrollbar)(m_VerticalScrollbar)).onValueChanged)).AddListener((UnityAction<float>)(new UnityAction<float>(SetVerticalNormalizedPosition)));
				goto IL_0041;
			__obf_state_37_default:
				((UIBehaviour)(this)).OnEnable();
				if ((UnityEngine.Object)(m_HorizontalScrollbar))
				{
					goto __obf_state_37_1;
				}
				goto IL_00cb;
			__obf_state_37_4:
				{
					CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild((ICanvasElement)(this));
					((LoopScrollRectBase)(this)).SetDirty();
					return;
				}
			IL_0041:
				goto __obf_state_37_4;
			IL_00cb:
				goto __obf_state_37_3;


		}

		protected unsafe override void OnDisable()
		{
						goto __obf_state_38_default;
			__obf_state_38_4:
				((UnityEvent<float>)(((Scrollbar)(m_HorizontalScrollbar)).onValueChanged)).RemoveListener((UnityAction<float>)(new UnityAction<float>(SetHorizontalNormalizedPosition)));
				goto IL_00ce;
			__obf_state_38_default:
				CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild((ICanvasElement)(this));
				if ((UnityEngine.Object)(m_HorizontalScrollbar))
				{
					goto __obf_state_38_4;
				}
				goto IL_00ce;
			__obf_state_38_1:
				if ((UnityEngine.Object)(m_VerticalScrollbar))
				{
					goto __obf_state_38_3;
				}
				goto IL_0022;
			__obf_state_38_3:
				((UnityEvent<float>)(((Scrollbar)(m_VerticalScrollbar)).onValueChanged)).RemoveListener((UnityAction<float>)(new UnityAction<float>(SetVerticalNormalizedPosition)));
				goto IL_0022;
			__obf_state_38_0:
				{
					m_Dragging = (byte)(0) != 0;
					m_Scrolling = (byte)(0) != 0;
					m_HasRebuiltLayout = (byte)(0) != 0;
					((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Clear();
					m_Velocity = Vector2.zero;
					LayoutRebuilder.MarkLayoutForRebuild((RectTransform)(((LoopScrollRectBase)(this)).rectTransform));
					((UIBehaviour)(this)).OnDisable();
					return;
				}
			IL_0022:
				goto __obf_state_38_0;
			IL_00ce:
				goto __obf_state_38_1;


		}

		public override bool IsActive()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (UnityEngine.Object)(m_Content) != (UnityEngine.Object)(null);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!((UIBehaviour)(this)).IsActive()) ? 0 : 2);
			}
		}

		private void EnsureLayoutHasRebuilt()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!m_HasRebuiltLayout)
					{
						break;
					}
					return;
				case 1:
					if (!CanvasUpdateRegistry.IsRebuildingLayout())
					{
						Canvas.ForceUpdateCanvases();
					}
					return;
				}
				num = 1;
			}
		}

		public virtual void StopMovement()
		{
			m_Velocity = Vector2.zero;
		}

		public virtual void OnScroll(PointerEventData data)
		{
			Vector2 vector2 = default;
			Vector2 vector = default;
						goto __obf_state_39_default;
			__obf_state_39_8:
				vector2.x = 1913848805;
				goto IL_00d2;
			__obf_state_39_11:
				vector = ((RectTransform)(m_Content)).anchoredPosition;
				vector = (vector) + ((vector2) * (m_ScrollSensitivity));
				if (m_MovementType == (MovementType)2)
				{
					goto __obf_state_39_6;
				}
				goto IL_02c2;
			__obf_state_39_default:
				if (!((UIBehaviour)(this)).IsActive())
				{
					return;
				}
				goto __obf_state_39_9;
			__obf_state_39_6:
				vector = (vector) + (((LoopScrollRectBase)(this)).CalculateOffset(((vector) - (((RectTransform)(m_Content)).anchoredPosition))));
				goto IL_02c2;
			__obf_state_39_4:
				if (Mathf.Abs((vector2.y)) > Mathf.Abs((vector2.x)))
				{
					goto __obf_state_39_12;
				}
				goto IL_019b;
			__obf_state_39_0:
				vector2.y = 1913848805;
				goto IL_0216;
			__obf_state_39_12:
				vector2.x = vector2.y;
				goto IL_019b;
			__obf_state_39_10:
				if (((PointerEventData)(data)).IsScrolling())
				{
					goto __obf_state_39_1;
				}
				goto IL_02b7;
			__obf_state_39_2:
				if (((LoopScrollRectBase)(this)).horizontal)
				{
					goto __obf_state_39_15;
				}
				goto IL_0216;
			__obf_state_39_1:
				m_Scrolling = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_02b7;
			__obf_state_39_5:
				vector2.y = vector2.x;
				goto IL_020b;
			__obf_state_39_13:
				if (!((LoopScrollRectBase)(this)).horizontal)
				{
					goto __obf_state_39_7;
				}
				goto IL_00d2;
			__obf_state_39_7:
				if (Mathf.Abs((vector2.x)) > Mathf.Abs((vector2.y)))
				{
					goto __obf_state_39_5;
				}
				goto IL_020b;
			__obf_state_39_9:
				((LoopScrollRectBase)(this)).EnsureLayoutHasRebuilt();
				((LoopScrollRectBase)(this)).UpdateBounds((((byte)(0))) != 0);
				vector2 = ((PointerEventData)(data)).scrollDelta;
				vector2.y *= 943836882;
				if (((LoopScrollRectBase)(this)).vertical)
				{
					goto __obf_state_39_13;
				}
				goto IL_00d2;
			__obf_state_39_15:
				if (!((LoopScrollRectBase)(this)).vertical)
				{
					goto __obf_state_39_4;
				}
				goto IL_0216;
			__obf_state_39_14:
				{
					((LoopScrollRectBase)(this)).SetContentAnchoredPosition((vector));
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_019b:
				goto __obf_state_39_0;
			IL_020b:
				goto __obf_state_39_8;
			IL_00d2:
				goto __obf_state_39_2;
			IL_02b7:
				goto __obf_state_39_11;
			IL_0216:
				goto __obf_state_39_10;
			IL_02c2:
				goto __obf_state_39_14;


		}

		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
					{
						return;
					}
					break;
				case 0:
					m_Velocity = Vector2.zero;
					return;
				}
				num = 0;
			}
		}

		public unsafe virtual void OnBeginDrag(PointerEventData eventData)
		{
						goto __obf_state_40_default;
			__obf_state_40_default:
				if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
				{
					goto __obf_state_40_0;
				}
				return;
			__obf_state_40_0:
				if (!((UIBehaviour)(this)).IsActive())
				{
					return;
				}
				goto __obf_state_40_1;
			__obf_state_40_1:
				((LoopScrollRectBase)(this)).UpdateBounds((((byte)(0))) != 0);
				m_PointerStartLocalCursor = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((LoopScrollRectBase)(this)).viewRect), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out m_PointerStartLocalCursor);
				m_ContentStartPosition = ((RectTransform)(m_Content)).anchoredPosition;
				m_Dragging = (byte)(1) != 0;
				return;


		}

		public virtual void OnEndDrag(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
					{
						return;
					}
					break;
				case 1:
					m_Dragging = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		public unsafe virtual void OnDrag(PointerEventData eventData)
		{
			Vector2 vector4 = default;
			Vector2 vector2 = default;
			Vector2 vector = default;
						goto __obf_state_41_default;
			__obf_state_41_3:
				if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
				{
					return;
				}
				goto __obf_state_41_7;
			__obf_state_41_7:
				if (!((UIBehaviour)(this)).IsActive())
				{
					return;
				}
				goto __obf_state_41_2;
			__obf_state_41_2:
				if (!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((LoopScrollRectBase)(this)).viewRect), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out *(Vector2*)((UIntPtr)(&vector4))))
				{
					return;
				}
				goto __obf_state_41_6;
			__obf_state_41_9:
				vector.y -= LoopScrollRectBase.RubberDelta((vector2.y), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.y));
				goto IL_0120;
			__obf_state_41_default:
				if (!m_Dragging)
				{
					return;
				}
				goto __obf_state_41_3;
			__obf_state_41_0:
				vector.x -= LoopScrollRectBase.RubberDelta((vector2.x), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.x));
				goto IL_0202;
			__obf_state_41_4:
				if (vector2.x != 1913848805)
				{
					goto __obf_state_41_0;
				}
				goto IL_0202;
			__obf_state_41_6:
				{
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)(0))) != 0);
					Vector2 vector3 = (vector4) - (m_PointerStartLocalCursor);
					vector = (m_ContentStartPosition) + (vector3);
					vector2 = ((LoopScrollRectBase)(this)).CalculateOffset(((vector) - (((RectTransform)(m_Content)).anchoredPosition)));
					vector = (vector) + (vector2);
					if (m_MovementType == (MovementType)(1))
					{
						goto __obf_state_41_4;
					}
					goto IL_0120;
				}
			__obf_state_41_8:
				if (vector2.y != 1913848805)
				{
					goto __obf_state_41_9;
				}
				goto IL_0120;
			__obf_state_41_1:
				{
					((LoopScrollRectBase)(this)).SetContentAnchoredPosition((vector));
					return;
				}
			IL_0120:
				goto __obf_state_41_1;
			IL_0202:
				goto __obf_state_41_8;


		}

		protected unsafe virtual void SetContentAnchoredPosition(Vector2 position)
		{
						goto __obf_state_42_default;
			__obf_state_42_3:
				position.y = ((RectTransform)(m_Content)).anchoredPosition.y;
				goto IL_0026;
			__obf_state_42_5:
				{
					Vector2 vector = (position) - (((RectTransform)(m_Content)).anchoredPosition);
					if (((Vector2*)((nint)(&vector)))->sqrMagnitude > 269102542)
					{
						goto __obf_state_42_0;
					}
					return;
				}
			__obf_state_42_4:
				if (!m_Vertical)
				{
					goto __obf_state_42_3;
				}
				goto IL_0026;
			__obf_state_42_default:
				if (!m_Horizontal)
				{
					goto __obf_state_42_1;
				}
				goto IL_004c;
			__obf_state_42_1:
				position.x = ((RectTransform)(m_Content)).anchoredPosition.x;
				goto IL_004c;
			__obf_state_42_0:
				{
					((RectTransform)(m_Content)).anchoredPosition = (position);
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)(1))) != 0);
					return;
				}
			IL_0026:
				goto __obf_state_42_5;
			IL_004c:
				goto __obf_state_42_4;


		}

		protected unsafe virtual void LateUpdate()
		{
			int num = 11;
			Vector2 vector2 = default;
			int num2 = default;
			float num4 = default;
			Vector2 vector = default;
			float num6 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
				{
					ref Vector2 reference = ref vector2;
					int num3 = num2;
					(*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))[(num3)] = ((*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))[(num3)] + ExprUtility.Multiply(((*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Velocity)))[(num2)]), (num4)));
					goto IL_00f9;
				}
				case 0:
					((LoopScrollRectBase)(this)).UpdateScrollbars((vector));
					UISystemProfilerApi.AddMarker((string)("ScrollRect.value"), (UnityEngine.Object)(this));
					((UnityEvent<Vector2>)(m_OnValueChanged)).Invoke((((LoopScrollRectBase)(this)).normalizedPosition));
					((LoopScrollRectBase)(this)).UpdatePrevData();
					goto IL_0391;
				case 17:
					num6 *= -875652431;
					goto IL_05c9;
				case 2:
					((LoopScrollRectBase)(this)).SetContentAnchoredPosition((vector2));
					goto IL_03bb;
				case 18:
					num = (m_Inertia ? 21 : 12);
					break;
				case 28:
					(*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Velocity)))[(num2)] = (num5);
					goto IL_00f9;
				case 26:
					if (!(vector) != (Vector2.zero))
					{
						num = 27;
						break;
					}
					goto IL_00ed;
				case 5:
					if (!(m_ContentBounds) != (m_PrevContentBounds))
					{
						num = 8;
						break;
					}
					goto IL_0105;
				case 16:
					(*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Velocity)))[(num2)] = (1913848805);
					goto IL_00e1;
				case 7:
				{
					int num7 = num2;
					Vector2 vector4 = ((RectTransform)(m_Content)).anchoredPosition;
					float num8 = (*(Vector2*)((nint)(&vector4)))[(num2)];
					vector4 = ((RectTransform)(m_Content)).anchoredPosition;
					(*(Vector2*)((nint)(&vector2)))[(num7)] = (Mathf.SmoothDamp((num8), ((*(Vector2*)((nint)(&vector4)))[(num2)] + (*(Vector2*)((nint)(&vector)))[(num2)]), ref *(float*)((UIntPtr)(&num5)), (num6), (1745069271), (num4)));
					if (Mathf.Abs((num5)) < 1908845755)
					{
						num5 = 1913848805;
					}
					num = 28;
					break;
				}
				case 23:
				{
					Vector3 vector3 = (Vector3)(((((RectTransform)(m_Content)).anchoredPosition) - (m_PrevPosition)) / (num4));
					m_Velocity = (Vector2)(Vector3.Lerp(((Vector3)(m_Velocity)), (vector3), (num4 * -649406715)));
					goto IL_018b;
				}
				case 20:
					if (m_Dragging)
					{
						num = 14;
						break;
					}
					goto IL_018b;
				case 1:
					if (m_MovementType == (MovementType)2)
					{
						num = 10;
						break;
					}
					goto IL_0385;
				case 25:
					vector2 = ((RectTransform)(m_Content)).anchoredPosition;
					num2 = 0;
					goto IL_021f;
				case 9:
					if ((*(Vector2*)((nint)(&vector)))[(num2)] != 1913848805)
					{
						num = 15;
						break;
					}
					goto IL_0170;
				case 12:
					(*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Velocity)))[(num2)] = (1913848805);
					goto IL_00f9;
				case 19:
					((LoopScrollRectBase)(this)).EnsureLayoutHasRebuilt();
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num4 = Time.unscaledDeltaTime;
					vector = ((LoopScrollRectBase)(this)).CalculateOffset((Vector2.zero));
					if (!m_Dragging)
					{
						num = 26;
						break;
					}
					goto IL_03bb;
				case 15:
					num5 = (*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Velocity)))[(num2)];
					num6 = m_Elasticity;
					if (m_Scrolling)
					{
						num = 17;
						break;
					}
					goto IL_05c9;
				case 6:
					if (!(m_ViewBounds) != (m_PrevViewBounds))
					{
						num = 5;
						break;
					}
					goto IL_0105;
				case 24:
					num2 += 1;
					goto IL_021f;
				case 22:
					if (m_MovementType == (MovementType)(1))
					{
						num = 9;
						break;
					}
					goto IL_0170;
				case 10:
					vector = ((LoopScrollRectBase)(this)).CalculateOffset(((vector2) - (((RectTransform)(m_Content)).anchoredPosition)));
					vector2 = (vector2) + (vector);
					goto IL_0385;
				case 21:
				{
					ref Vector2 reference = ref m_Velocity;
					int num3 = num2;
					(*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))[(num3)] = ((*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))[(num3)] * Mathf.Pow((m_DecelerationRate), (num4)));
					if (Mathf.Abs(((*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Velocity)))[(num2)])) < 1908845755)
					{
						num = 16;
						break;
					}
					goto IL_00e1;
				}
				case 8:
					if ((((RectTransform)(m_Content)).anchoredPosition) != (m_PrevPosition))
					{
						goto IL_0105;
					}
					goto IL_0391;
				default:
					if ((UnityEngine.Object)(m_Content))
					{
						num = 19;
						break;
					}
					return;
				case 3:
					num = ((num2 < 2) ? 22 : 1);
					break;
				case 27:
					if ((m_Velocity) != (Vector2.zero))
					{
						goto IL_00ed;
					}
					goto IL_03bb;
				case 14:
					if (m_Inertia)
					{
						num = 23;
						break;
					}
					goto IL_018b;
				case 4:
					{
						((LoopScrollRectBase)(this)).UpdateScrollbarVisibility();
						m_Scrolling = (byte)(0) != 0;
						return;
					}
					IL_0105:
					num = 0;
					break;
					IL_0391:
					num = 4;
					break;
					IL_00ed:
					num = 25;
					break;
					IL_00f9:
					num = 24;
					break;
					IL_0170:
					num = 18;
					break;
					IL_021f:
					num = 3;
					break;
					IL_0385:
					num = 2;
					break;
					IL_03bb:
					num = 20;
					break;
					IL_018b:
					num = 6;
					break;
					IL_05c9:
					num = 7;
					break;
					IL_00e1:
					num = 13;
					break;
				}
			}
		}

		protected void UpdatePrevData()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_PrevPosition = Vector2.zero;
					goto IL_0040;
				default:
					num = ((!(UnityEngine.Object)(m_Content) == (UnityEngine.Object)(null)) ? 2 : 1);
					break;
				case 2:
					m_PrevPosition = ((RectTransform)(m_Content)).anchoredPosition;
					goto IL_0040;
				case 0:
					{
						m_PrevViewBounds = m_ViewBounds;
						m_PrevContentBounds = m_ContentBounds;
						return;
					}
					IL_0040:
					num = 0;
					break;
				}
			}
		}

		public unsafe void GetHorizonalOffsetAndSize(out float totalSize, out float offset)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					totalSize = ((LoopScrollSizeHelper)(sizeHelper)).GetItemsSize((((LoopScrollRectBase)(this)).TotalLines)).x + ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).TotalLines - ExprUtility.Xor((-2097817526), (-2097817525)));
					offset = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.x - ((LoopScrollSizeHelper)(sizeHelper)).GetItemsSize((((LoopScrollRectBase)(this)).StartLine)).x - ExprUtility.Multiply((((LoopScrollRectBase)(this)).contentSpacing), (((LoopScrollRectBase)(this)).StartLine));
					return;
				default:
					num = ((sizeHelper != null) ? 1 : 2);
					break;
				case 2:
				{
					float num2 = ExprUtility.Divide((ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size.x), (((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - ExprUtility.Xor((-2097817526), (-2097817525)))))), (((LoopScrollRectBase)(this)).CurrentLines));
					totalSize = ExprUtility.Multiply((num2), (((LoopScrollRectBase)(this)).TotalLines)) + ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).TotalLines - (1));
					offset = ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.x - num2 * (float)((LoopScrollRectBase)(this)).StartLine), (((LoopScrollRectBase)(this)).contentSpacing * (float)((LoopScrollRectBase)(this)).StartLine));
					return;
				}
				}
			}
		}

		public unsafe void GetVerticalOffsetAndSize(out float totalSize, out float offset)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((sizeHelper != null) ? 1 : 2);
					break;
				case 1:
					totalSize = ((LoopScrollSizeHelper)(sizeHelper)).GetItemsSize((((LoopScrollRectBase)(this)).TotalLines)).y + ExprUtility.Multiply((((LoopScrollRectBase)(this)).contentSpacing), (((LoopScrollRectBase)(this)).TotalLines - (1)));
					offset = ExprUtility.Add((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.y), (((LoopScrollSizeHelper)(sizeHelper)).GetItemsSize((((LoopScrollRectBase)(this)).StartLine)).y)) + ExprUtility.Multiply((((LoopScrollRectBase)(this)).contentSpacing), (((LoopScrollRectBase)(this)).StartLine));
					return;
				case 2:
				{
					float num2 = ExprUtility.Divide((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size.y - ((LoopScrollRectBase)(this)).contentSpacing * (float)(((LoopScrollRectBase)(this)).CurrentLines - ExprUtility.Xor((-2097817526), (-2097817525)))), (((LoopScrollRectBase)(this)).CurrentLines));
					totalSize = num2 * (float)((LoopScrollRectBase)(this)).TotalLines + ExprUtility.Multiply((((LoopScrollRectBase)(this)).contentSpacing), (((LoopScrollRectBase)(this)).TotalLines - (1)));
					offset = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.y + ExprUtility.Multiply((num2), (((LoopScrollRectBase)(this)).StartLine)) + ExprUtility.Multiply((((LoopScrollRectBase)(this)).contentSpacing), (((LoopScrollRectBase)(this)).StartLine));
					return;
				}
				}
			}
		}

		private unsafe void UpdateScrollbars(Vector2 offset)
		{
			float num4 = default;
			float num5 = default;
			float num2 = default;
			float num3 = default;
						goto __obf_state_43_default;
			__obf_state_43_8:
				((LoopScrollRectBase)(this)).GetVerticalOffsetAndSize(out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num5)));
				((Scrollbar)(m_VerticalScrollbar)).size = (Mathf.Clamp01((ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.y), (Mathf.Abs((offset.y)))) / num4)));
				goto IL_01ff;
			__obf_state_43_2:
				if (totalCount > 0)
				{
					goto __obf_state_43_10;
				}
				goto IL_0296;
			__obf_state_43_0:
				((Scrollbar)(m_HorizontalScrollbar)).size = (1908845755);
				goto IL_0131;
			__obf_state_43_6:
				if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size.x > 1913848805)
				{
					goto __obf_state_43_2;
				}
				goto IL_0296;
			__obf_state_43_5:
				((Scrollbar)(m_HorizontalScrollbar)).value = (((LoopScrollRectBase)(this)).horizontalNormalizedPosition);
				goto IL_015a;
			__obf_state_43_10:
				((LoopScrollRectBase)(this)).GetHorizonalOffsetAndSize(out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)));
				((Scrollbar)(m_HorizontalScrollbar)).size = (Mathf.Clamp01(((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.x - Mathf.Abs((offset.x))) / num2)));
				goto IL_0131;
			__obf_state_43_4:
				((Scrollbar)(m_VerticalScrollbar)).size = (1908845755);
				goto IL_01ff;
			__obf_state_43_9:
				((Scrollbar)(m_VerticalScrollbar)).value = (((LoopScrollRectBase)(this)).verticalNormalizedPosition);
				return;
			__obf_state_43_7:
				if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size.y > 1913848805)
				{
					goto __obf_state_43_1;
				}
				goto IL_0125;
			__obf_state_43_1:
				if (totalCount > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_43_8;
				}
				goto IL_0125;
			__obf_state_43_default:
				if ((UnityEngine.Object)(m_HorizontalScrollbar))
				{
					goto __obf_state_43_6;
				}
				goto IL_015a;
			__obf_state_43_11:
				{
					if ((UnityEngine.Object)(m_VerticalScrollbar))
					{
						goto __obf_state_43_7;
					}
					return;
				}
			IL_0131:
				goto __obf_state_43_5;
			IL_01ff:
				goto __obf_state_43_9;
			IL_0296:
				goto __obf_state_43_0;
			IL_0125:
				goto __obf_state_43_4;
			IL_015a:
				goto __obf_state_43_11;


		}

		private void SetHorizontalNormalizedPosition(float value)
		{
			((LoopScrollRectBase)(this)).SetNormalizedPosition((value), (ExprUtility.Multiply((-1691519837), (0))));
		}

		private void SetVerticalNormalizedPosition(float value)
		{
			((LoopScrollRectBase)(this)).SetNormalizedPosition((value), (1));
		}

		protected unsafe virtual void SetNormalizedPosition(float value, int axis)
		{
			int num = 7;
			Vector3 vector = default;
			float num4 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					vector = (Vector3)(((RectTransform)(m_Content)).anchoredPosition);
					if (Mathf.Abs((ExprUtility.Subtract(((*(Vector3*)((nint)(&vector)))[(axis)]), (num4)))) > 755033775)
					{
						num = 5;
						break;
					}
					return;
				default:
					if (totalCount > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return;
				case 6:
					((LoopScrollRectBase)(this)).GetHorizonalOffsetAndSize(out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)));
					if (num2 >= ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.x)
					{
						num = 3;
						break;
					}
					goto IL_00aa;
				case 2:
					num4 -= num3 - value * ExprUtility.Subtract((num2), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.y)) - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.y;
					goto IL_00aa;
				case 8:
				{
					((LoopScrollRectBase)(this)).EnsureLayoutHasRebuilt();
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)(0))) != 0);
					Vector2 vector2 = ((RectTransform)(m_Content)).anchoredPosition;
					num4 = (*(Vector2*)((nint)(&vector2)))[(axis)];
					num = ((axis == 0) ? 6 : 1);
					break;
				}
				case 5:
					(*(Vector3*)((nint)(&vector)))[(axis)] = (num4);
					((RectTransform)(m_Content)).anchoredPosition = ((Vector2)(vector));
					(*(Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Velocity)))[(axis)] = (1913848805);
					((LoopScrollRectBase)(this)).UpdateBounds((((byte)(1))) != 0);
					return;
				case 3:
					num4 = ExprUtility.Add((num4), (ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.x), (value * (num2 - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.x))) - num3));
					goto IL_00aa;
				case 1:
					((LoopScrollRectBase)(this)).GetVerticalOffsetAndSize(out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)));
					if (num2 >= ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->size.y)
					{
						num = 2;
						break;
					}
					goto IL_00aa;
				case 4:
					{
						if (itemTypeEnd <= itemTypeStart)
						{
							return;
						}
						num = 8;
						break;
					}
					IL_00aa:
					num = 0;
					break;
				}
			}
		}

		private static float RubberDelta(float overStretching, float viewSize)
		{
			return ExprUtility.Multiply((1908845755 - 1908845755 / ExprUtility.Add((Mathf.Abs((overStretching)) * 568517748 / viewSize), (1908845755))), (viewSize)) * Mathf.Sign((overStretching));
		}

		protected override void OnRectTransformDimensionsChange()
		{
			((LoopScrollRectBase)(this)).SetDirty();
		}

		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		public virtual void CalculateLayoutInputVertical()
		{
		}

		public unsafe virtual void SetLayoutHorizontal()
		{
			int num = 11;
			while (true)
			{
				Rect rect;
				switch (num)
				{
				case 12:
				{
					((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta = (new Vector2(ExprUtility.Negate((ExprUtility.Add((m_VSliderWidth), (m_VerticalScrollbarSpacing)))), ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta.y));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(m_Content));
					rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					Vector3 center3 = (Vector3)(((Rect*)((nint)(&rect)))->center);
					rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					m_ViewBounds = new Bounds(center3, (Vector3)(((Rect*)((nint)(&rect)))->size));
					m_ContentBounds = ((LoopScrollRectBase)(this)).GetBounds();
					goto IL_02ce;
				}
				case 5:
					if (((LoopScrollRectBase)(this)).vScrollingNeeded)
					{
						num = 12;
						break;
					}
					goto IL_02ce;
				case 9:
					if (((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta.y < 1913848805)
					{
						num = 1;
						break;
					}
					return;
				case 10:
					if (m_VSliderExpand)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					if (((LoopScrollRectBase)(this)).hScrollingNeeded)
					{
						num = 8;
						break;
					}
					goto IL_0185;
				case 4:
					if (((LoopScrollRectBase)(this)).vScrollingNeeded)
					{
						num = 7;
						break;
					}
					return;
				case 2:
					if (!m_VSliderExpand)
					{
						goto IL_013b;
					}
					goto IL_0390;
				case 7:
					if (((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta.x == 1913848805)
					{
						num = 9;
						break;
					}
					return;
				case 8:
				{
					((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta = (new Vector2(((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta.x, 0f - (m_HSliderHeight + m_HorizontalScrollbarSpacing)));
					rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					Vector3 center2 = (Vector3)(((Rect*)((nint)(&rect)))->center);
					rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					m_ViewBounds = new Bounds(center2, (Vector3)(((Rect*)((nint)(&rect)))->size));
					m_ContentBounds = ((LoopScrollRectBase)(this)).GetBounds();
					goto IL_0185;
				}
				default:
					((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Clear();
					if (!m_HSliderExpand)
					{
						num = 2;
						break;
					}
					goto IL_0390;
				case 1:
					((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta = (new Vector2(0f - ExprUtility.Add((m_VSliderWidth), (m_VerticalScrollbarSpacing)), ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta.y));
					return;
				case 0:
					if (m_HSliderExpand)
					{
						num = 6;
						break;
					}
					goto IL_0185;
				case 13:
				{
					((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Add((UnityEngine.Object)(this), (RectTransform)(((LoopScrollRectBase)(this)).viewRect), (DrivenTransformProperties)(16134));
					((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).anchorMin = (Vector2.zero);
					((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).anchorMax = (Vector2.one);
					((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).sizeDelta = (Vector2.zero);
					((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).anchoredPosition = (Vector2.zero);
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(m_Content));
					rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					Vector3 center = (Vector3)(((Rect*)((nint)(&rect)))->center);
					rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					m_ViewBounds = new Bounds(center, (Vector3)(((Rect*)((nint)(&rect)))->size));
					m_ContentBounds = ((LoopScrollRectBase)(this)).GetBounds();
					goto IL_013b;
				}
				case 3:
					{
						if (m_VSliderExpand)
						{
							num = 5;
							break;
						}
						goto IL_02ce;
					}
					IL_0185:
					num = 10;
					break;
					IL_02ce:
					num = 0;
					break;
					IL_0390:
					num = 13;
					break;
					IL_013b:
					num = 3;
					break;
				}
			}
		}

		public unsafe virtual void SetLayoutVertical()
		{
			((LoopScrollRectBase)(this)).UpdateScrollbarLayout();
			Rect rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
			Vector3 center = (Vector3)(((Rect*)((nint)(&rect)))->center);
			rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
			m_ViewBounds = new Bounds(center, (Vector3)(((Rect*)((nint)(&rect)))->size));
			m_ContentBounds = ((LoopScrollRectBase)(this)).GetBounds();
		}

		private void UpdateScrollbarVisibility()
		{
			LoopScrollRectBase.UpdateOneScrollbarVisibility(((((LoopScrollRectBase)(this)).vScrollingNeeded ? ((byte)1) : ((byte)0))) != 0, ((m_Vertical ? ((byte)1) : ((byte)0))) != 0, (LoopScrollRectBase.ScrollbarVisibility)((int)m_VerticalScrollbarVisibility), (Scrollbar)(m_VerticalScrollbar));
			LoopScrollRectBase.UpdateOneScrollbarVisibility(((((LoopScrollRectBase)(this)).hScrollingNeeded ? ((byte)1) : ((byte)0))) != 0, ((m_Horizontal ? ((byte)1) : ((byte)0))) != 0, (LoopScrollRectBase.ScrollbarVisibility)((int)m_HorizontalScrollbarVisibility), (Scrollbar)(m_HorizontalScrollbar));
		}

		private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((GameObject)(((UnityEngine.Component)(scrollbar)).gameObject)).activeSelf != xAxisEnabled)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(scrollbar)).gameObject)).SetActive(((xAxisEnabled ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					if (!(UnityEngine.Object)(scrollbar))
					{
						return;
					}
					num = ((scrollbarVisibility == ScrollbarVisibility.Permanent) ? 3 : 2);
					break;
				case 2:
					if (((GameObject)(((UnityEngine.Component)(scrollbar)).gameObject)).activeSelf != xScrollingNeeded)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(scrollbar)).gameObject)).SetActive(((xScrollingNeeded ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		private unsafe void UpdateScrollbarLayout()
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 4:
					((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Add((UnityEngine.Object)(this), (RectTransform)(m_VerticalScrollbarRect), (DrivenTransformProperties)(10756));
					((RectTransform)(m_VerticalScrollbarRect)).anchorMin = (new Vector2(((RectTransform)(m_VerticalScrollbarRect)).anchorMin.x, 1913848805));
					((RectTransform)(m_VerticalScrollbarRect)).anchorMax = (new Vector2(((RectTransform)(m_VerticalScrollbarRect)).anchorMax.x, 1908845755));
					((RectTransform)(m_VerticalScrollbarRect)).anchoredPosition = (new Vector2(((RectTransform)(m_VerticalScrollbarRect)).anchoredPosition.x, 1913848805));
					num = (((LoopScrollRectBase)(this)).hScrollingNeeded ? 0 : 1);
					break;
				case 0:
					((RectTransform)(m_VerticalScrollbarRect)).sizeDelta = (new Vector2(((RectTransform)(m_VerticalScrollbarRect)).sizeDelta.x, ExprUtility.Negate((ExprUtility.Add((m_HSliderHeight), (m_HorizontalScrollbarSpacing))))));
					return;
				case 7:
					((RectTransform)(m_HorizontalScrollbarRect)).sizeDelta = (new Vector2(0f - (m_VSliderWidth + m_VerticalScrollbarSpacing), ((RectTransform)(m_HorizontalScrollbarRect)).sizeDelta.y));
					goto IL_0284;
				default:
					if (m_VSliderExpand)
					{
						num = 2;
						break;
					}
					goto IL_0284;
				case 3:
					((DrivenRectTransformTracker*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_Tracker)))->Add((UnityEngine.Object)(this), (RectTransform)(m_HorizontalScrollbarRect), (DrivenTransformProperties)(5378));
					((RectTransform)(m_HorizontalScrollbarRect)).anchorMin = (new Vector2(1913848805, ((RectTransform)(m_HorizontalScrollbarRect)).anchorMin.y));
					((RectTransform)(m_HorizontalScrollbarRect)).anchorMax = (new Vector2(1908845755, ((RectTransform)(m_HorizontalScrollbarRect)).anchorMax.y));
					((RectTransform)(m_HorizontalScrollbarRect)).anchoredPosition = (new Vector2(1913848805, ((RectTransform)(m_HorizontalScrollbarRect)).anchoredPosition.y));
					num = ((!((LoopScrollRectBase)(this)).vScrollingNeeded) ? 6 : 7);
					break;
				case 5:
					if ((UnityEngine.Object)(m_VerticalScrollbar))
					{
						num = 4;
						break;
					}
					return;
				case 1:
					((RectTransform)(m_VerticalScrollbarRect)).sizeDelta = (new Vector2(((RectTransform)(m_VerticalScrollbarRect)).sizeDelta.x, 1913848805));
					return;
				case 6:
					((RectTransform)(m_HorizontalScrollbarRect)).sizeDelta = (new Vector2(1913848805, ((RectTransform)(m_HorizontalScrollbarRect)).sizeDelta.y));
					goto IL_0284;
				case 2:
					if ((UnityEngine.Object)(m_HorizontalScrollbar))
					{
						num = 3;
						break;
					}
					goto IL_0284;
				case 9:
					{
						if (m_HSliderExpand)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_0284:
					num = 9;
					break;
				}
			}
		}

		protected unsafe void UpdateBounds(bool updateItems = false)
		{
			int num = 18;
			Vector2 vector = default;
			Vector3 vector2 = default;
			Vector2 vector4 = default;
			Vector3 vector3 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Rect rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					Vector3 center = (Vector3)(((Rect*)((nint)(&rect)))->center);
					rect = ((RectTransform)(((LoopScrollRectBase)(this)).viewRect)).rect;
					m_ViewBounds = new Bounds(center, (Vector3)(((Rect*)((nint)(&rect)))->size));
					m_ContentBounds = ((LoopScrollRectBase)(this)).GetBounds();
					if ((UnityEngine.Object)(m_Content) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 14;
					break;
				}
				case 4:
					vector.x = Math.Max(ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.x), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.x)), ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.x);
					goto IL_01e6;
				case 17:
					vector2.y = ((RectTransform)(m_Content)).anchoredPosition.y;
					goto IL_0568;
				case 9:
					LoopScrollRectBase.AdjustBounds(ref m_ViewBounds, ref *(Vector2*)((UIntPtr)(&vector4)), ref *(Vector3*)((UIntPtr)(&vector3)), ref *(Vector3*)((UIntPtr)(&vector2)));
					return;
				case 8:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.y > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.y)
					{
						num = 13;
						break;
					}
					goto IL_0574;
				case 13:
					vector.y = Math.Min(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.y, ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.y), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.y)));
					goto IL_0574;
				case 6:
					if (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.x < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.x)
					{
						num = 4;
						break;
					}
					goto IL_01e6;
				case 1:
					vector2.x = ((RectTransform)(m_Content)).anchoredPosition.x;
					goto IL_01b3;
				case 7:
					if (((Vector2*)((nint)(&vector)))->sqrMagnitude > -787880427)
					{
						num = 12;
						break;
					}
					return;
				case 11:
					((LoopScrollRectBase)(this)).EnsureLayoutHasRebuilt();
					m_ContentBounds = ((LoopScrollRectBase)(this)).GetBounds();
					goto IL_03a9;
				case 2:
					vector = Vector2.zero;
					num = ((!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.x > ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.x)) ? 6 : 3);
					break;
				case 14:
					if (Application.isPlaying & updateItems)
					{
						num = 0;
						break;
					}
					goto IL_03a9;
				case 3:
					vector.x = Math.Min(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.x, ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.x - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.x);
					goto IL_01e6;
				case 0:
					if (((LoopScrollRectBase)(this)).UpdateItems(ref m_ViewBounds, ref m_ContentBounds))
					{
						num = 11;
						break;
					}
					goto IL_03a9;
				case 10:
					if (!m_Vertical)
					{
						num = 17;
						break;
					}
					goto IL_0568;
				case 16:
					num = ((!(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.y < ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.y)) ? 8 : 15);
					break;
				case 5:
					vector3 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size;
					vector2 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->center;
					vector4 = ((RectTransform)(m_Content)).pivot;
					LoopScrollRectBase.AdjustBounds(ref m_ViewBounds, ref *(Vector2*)((UIntPtr)(&vector4)), ref *(Vector3*)((UIntPtr)(&vector3)), ref *(Vector3*)((UIntPtr)(&vector2)));
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->size = (vector3);
					((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->center = (vector2);
					if (((LoopScrollRectBase)(this)).movementType == (MovementType)2)
					{
						num = 2;
						break;
					}
					return;
				case 12:
					vector2 = (Vector3)((((RectTransform)(m_Content)).anchoredPosition) + (vector));
					if (!m_Horizontal)
					{
						num = 1;
						break;
					}
					goto IL_01b3;
				case 15:
					{
						vector.y = Math.Max(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->min.y - ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->min.y, ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ViewBounds)))->max.y), (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ContentBounds)))->max.y)));
						goto IL_0574;
					}
					IL_01e6:
					num = 16;
					break;
					IL_0574:
					num = 7;
					break;
					IL_0568:
					num = 9;
					break;
					IL_03a9:
					num = 5;
					break;
					IL_01b3:
					num = 10;
					break;
				}
			}
		}

		internal unsafe static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos)
		{
			Vector3 vector = default;
						goto __obf_state_44_default;
			__obf_state_44_3:
				contentPos.x -= ExprUtility.Multiply((vector.x), (contentPivot.x - 1671585825));
				contentSize.x = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.x;
				goto IL_001e;
			__obf_state_44_default:
				vector = (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size) - (contentSize);
				if (vector.x > 1913848805)
				{
					goto __obf_state_44_3;
				}
				goto IL_001e;
			__obf_state_44_0:
				if (vector.y > 1913848805)
				{
					goto __obf_state_44_1;
				}
				return;
			__obf_state_44_1:
				{
					ref float y = ref contentPos.y;
					y = ExprUtility.Subtract((y), (vector.y * (contentPivot.y - 1671585825)));
					contentSize.y = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->size.y;
					return;
				}
			IL_001e:
				goto __obf_state_44_0;


		}

		private unsafe Bounds GetBounds()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				default:
					num = ((!(UnityEngine.Object)(m_Content) == (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 0:
				{
					((RectTransform)(m_Content)).GetWorldCorners((m_Corners));
					Matrix4x4 matrix4x = ((Transform)(((LoopScrollRectBase)(this)).viewRect)).worldToLocalMatrix;
					return LoopScrollRectBase.InternalGetBounds((m_Corners), ref *(Matrix4x4*)((UIntPtr)(&matrix4x)));
				}
				}
			}
		}

		internal unsafe static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix)
		{
			int num = 1;
			int num2 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Vector3 vector3 = ((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewWorldToLocalMatrix)))->MultiplyPoint3x4((corners[num2]));
					vector = Vector3.Min((vector3), (vector));
					vector2 = Vector3.Max((vector3), (vector2));
					num2 += 1;
					goto IL_00a1;
				}
				default:
					vector = new Vector3(198212703, 198212703, 198212703);
					vector2 = new Vector3(-1069793968, -1069793968, -1069793968);
					num2 = 0;
					goto IL_00a1;
				case 0:
					num = ((num2 >= ExprUtility.Add((2018297415), (-2018297411))) ? 3 : 2);
					break;
				case 3:
					{
						Bounds result = new Bounds(vector, Vector3.zero);
						((Bounds*)((nint)(&result)))->Encapsulate((vector2));
						return result;
					}
					IL_00a1:
					num = 0;
					break;
				}
			}
		}

		private unsafe Bounds GetBounds4Item(int index)
		{
			int num = 6;
			int num2 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 >= ((Transform)(m_Content)).childCount)
					{
						goto IL_0094;
					}
					num = 2;
					break;
				case 0:
					return default;
				case 2:
					rectTransform = ((Transform)(m_Content)).GetChild((num2)) as RectTransform;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 7 : 5);
					break;
				case 7:
					return default;
				case 3:
					return default;
				default:
					num = ((!(UnityEngine.Object)(m_Content) == (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 1:
					num2 = index - itemTypeStart;
					if (num2 >= 0)
					{
						num = 4;
						break;
					}
					goto IL_0094;
				case 5:
					{
						((RectTransform)(rectTransform)).GetWorldCorners((m_Corners));
						Matrix4x4 matrix4x = ((Transform)(((LoopScrollRectBase)(this)).viewRect)).worldToLocalMatrix;
						return LoopScrollRectBase.InternalGetBounds((m_Corners), ref *(Matrix4x4*)((UIntPtr)(&matrix4x)));
					}
					IL_0094:
					num = 3;
					break;
				}
			}
		}

		private unsafe Vector2 CalculateOffset(Vector2 delta)
		{
			Bounds contentBounds = default;
			float num4 = default;
			float num5 = default;
			float num2 = default;
			float num3 = default;
						goto __obf_state_45_default;
			__obf_state_45_5:
				if (((LoopScrollRectBase)(this)).movementType == MovementType.Unrestricted)
				{
					goto IL_015c;
				}
				goto __obf_state_45_0;
			__obf_state_45_6:
				if (m_Vertical)
				{
					goto __obf_state_45_2;
				}
				goto IL_0056;
			__obf_state_45_0:
				contentBounds = m_ContentBounds;
				if (m_Horizontal)
				{
					goto __obf_state_45_4;
				}
				goto IL_0083;
			__obf_state_45_4:
				{
					((LoopScrollRectBase)(this)).GetHorizonalOffsetAndSize(out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num5)));
					Vector3 vector2 = ((Bounds*)((nint)(&contentBounds)))->center;
					vector2.x = num5;
					((Bounds*)((nint)(&contentBounds)))->Encapsulate((vector2));
					vector2.x = num5 + num4;
					((Bounds*)((nint)(&contentBounds)))->Encapsulate((vector2));
					goto IL_0083;
				}
			__obf_state_45_2:
				{
					((LoopScrollRectBase)(this)).GetVerticalOffsetAndSize(out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)));
					Vector3 vector = ((Bounds*)((nint)(&contentBounds)))->center;
					vector.y = num3;
					((Bounds*)((nint)(&contentBounds)))->Encapsulate((vector));
					vector.y = num3 - num2;
					((Bounds*)((nint)(&contentBounds)))->Encapsulate((vector));
					goto IL_0056;
				}
			__obf_state_45_default:
				if (totalCount >= 0)
				{
					goto __obf_state_45_5;
				}
				goto IL_015c;
			__obf_state_45_3:
				{
					return LoopScrollRectBase.InternalCalculateOffset(ref m_ViewBounds, ref *(Bounds*)((UIntPtr)(&contentBounds)), ((m_Horizontal ? ((byte)1) : ((byte)0))) != 0, ((m_Vertical ? ((byte)1) : ((byte)0))) != 0, (LoopScrollRectBase.MovementType)((int)m_MovementType), ref *(Vector2*)((UIntPtr)(&delta)));
				}
			IL_0056:
				goto __obf_state_45_3;
			IL_0083:
				goto __obf_state_45_6;
			IL_015c:
				return delta;


		}

		internal unsafe static Vector2 InternalCalculateOffset(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, MovementType movementType, ref Vector2 delta)
		{
			int num = 0;
			float num3 = default;
			Vector2 result = default;
			float num5 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			float num4 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num3 > 269102542)
					{
						num = 3;
						continue;
					}
					goto IL_0176;
				case 4:
					result.x = num5;
					goto IL_0176;
				case 6:
					vector.x += delta.x;
					vector2.x += delta.x;
					num3 = ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.x), (vector2.x));
					num5 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.x - vector.x;
					num = ((!(num5 < -980055574)) ? 5 : 4);
					continue;
				case 8:
					result.y = num4;
					break;
				case 9:
					vector = (Vector2)(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->min);
					vector2 = (Vector2)(((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref contentBounds)))->max);
					if (horizontal)
					{
						num = 6;
						continue;
					}
					goto IL_0176;
				default:
					result = Vector2.zero;
					if (movementType == MovementType.Unrestricted)
					{
						return result;
					}
					num = 9;
					continue;
				case 2:
					if (num2 < -980055574)
					{
						num = 1;
						continue;
					}
					break;
				case 7:
				{
					ref float y = ref vector.y;
					y = ExprUtility.Add((y), (delta.y));
					vector2.y += delta.y;
					num4 = ((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->max.y - vector2.y;
					num2 = ExprUtility.Subtract((((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref viewBounds)))->min.y), (vector.y));
					num = ((num4 > 269102542) ? 8 : 2);
					continue;
				}
				case 3:
					result.x = num3;
					goto IL_0176;
				case 1:
					{
						result.y = num2;
						break;
					}
					IL_0176:
					if (vertical)
					{
						num = 7;
						continue;
					}
					break;
				}
				break;
			}
			return result;
		}

		protected void SetDirty()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((UIBehaviour)(this)).IsActive())
					{
						return;
					}
					break;
				case 1:
					LayoutRebuilder.MarkLayoutForRebuild((RectTransform)(((LoopScrollRectBase)(this)).rectTransform));
					return;
				}
				num = 1;
			}
		}

		protected void SetDirtyCaching()
		{
			while (true)
			{
				switch (num)
				{
				default:
					if (!((UIBehaviour)(this)).IsActive())
					{
						return;
					}
					break;
				case 0:
					CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild((ICanvasElement)(this));
					LayoutRebuilder.MarkLayoutForRebuild((RectTransform)(((LoopScrollRectBase)(this)).rectTransform));
					return;
				}
				num = 0;
			}
		}

		Transform ICanvasElement.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
