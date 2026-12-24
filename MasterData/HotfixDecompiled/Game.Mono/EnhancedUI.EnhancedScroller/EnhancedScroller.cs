namespace EnhancedUI.EnhancedScroller
{
	[RequireComponent(typeof(ScrollRect))]
	public class EnhancedScroller : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler
	{
		public enum ScrollDirectionEnum
		{
			Vertical,
			Horizontal
		}

		public enum CellViewPositionEnum
		{
			Before,
			After
		}

		public enum ScrollbarVisibilityEnum
		{
			OnlyIfNeeded,
			Always,
			Never
		}

		public enum LoopJumpDirectionEnum
		{
			Closest,
			Up,
			Down
		}

		private enum ListPositionEnum
		{
			First,
			Last
		}

		[CompilerGenerated]
		private sealed class <TweenPosition>d__173 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public TweenType tweenType;

			public float time;

			public EnhancedScroller <>4__this;

			public float start;

			public float end;

			public Action tweenComplete;

			private float <newPosition>5__2;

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
			public <TweenPosition>d__173(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 0;
				EnhancedScroller enhancedScroller = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 14:
						<newPosition>5__2 = ESTween.easeOutBounce((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 9:
						<newPosition>5__2 = ESTween.easeInOutExpo((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 32:
						<newPosition>5__2 = ESTween.easeOutExpo((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 20:
						<newPosition>5__2 = ESTween.spring((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 37:
						((ScrollRect)(enhancedScroller._scrollRect)).velocity = (Vector2.zero);
						((EnhancedScroller)(enhancedScroller)).IsTweening = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						if (enhancedScroller.scrollerTweeningChanged != null)
						{
							num = 2;
							break;
						}
						goto IL_075d;
					case 27:
						<newPosition>5__2 = ESTween.easeOutQuart((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 26:
						<newPosition>5__2 = ESTween.easeInQuart((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 36:
						return (byte)(0) != 0;
					case 46:
						<newPosition>5__2 = ESTween.easeInOutCubic((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 22:
						<newPosition>5__2 = ESTween.easeInElastic((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 21:
						<>1__state = -1;
						goto IL_064f;
					case 28:
						<newPosition>5__2 = ESTween.easeInSine((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 48:
						<newPosition>5__2 = ESTween.easeOutQuad((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 7:
						enhancedScroller._tweenTimeLeft = 1913848805;
						<newPosition>5__2 = 1913848805;
						goto IL_064f;
					case 5:
						<newPosition>5__2 = ESTween.easeOutBack((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 2:
						enhancedScroller.scrollerTweeningChanged(enhancedScroller, (byte)(1) != 0);
						goto IL_075d;
					case 33:
						<newPosition>5__2 = ESTween.easeInOutCirc((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 12:
						<newPosition>5__2 = ESTween.easeInQuint((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 42:
						((EnhancedScroller)(enhancedScroller)).ScrollPosition = (end);
						if (tweenComplete != null)
						{
							num = 16;
							break;
						}
						goto IL_07d1;
					case 30:
					{
						TweenType tweenType = this.tweenType;
						switch (tweenType - (1))
						{
						case TweenType.easeInQuart:
							num = 27;
							goto end_IL_0007;
						case TweenType.easeInOutQuad:
							num = 10;
							goto end_IL_0007;
						case TweenType.easeInOutBack:
							num = 22;
							goto end_IL_0007;
						case TweenType.easeOutElastic:
							num = 15;
							goto end_IL_0007;
						case TweenType.easeInExpo:
							num = 32;
							goto end_IL_0007;
						case TweenType.easeInElastic:
							num = 39;
							goto end_IL_0007;
						case TweenType.easeInOutQuart:
							num = 12;
							goto end_IL_0007;
						case TweenType.easeInQuint:
							num = 35;
							goto end_IL_0007;
						case TweenType.easeInBounce:
							num = 14;
							goto end_IL_0007;
						case TweenType.easeOutCubic:
							num = 46;
							goto end_IL_0007;
						case TweenType.easeOutQuint:
							num = 29;
							goto end_IL_0007;
						case TweenType.easeInSine:
							num = 44;
							goto end_IL_0007;
						case TweenType.immediate:
							num = 17;
							goto end_IL_0007;
						case TweenType.spring:
							num = 11;
							goto end_IL_0007;
						case TweenType.easeInCirc:
							num = 45;
							goto end_IL_0007;
						case TweenType.easeInOutBounce:
							num = 24;
							goto end_IL_0007;
						case TweenType.easeInOutSine:
							num = 3;
							goto end_IL_0007;
						case TweenType.easeInCubic:
							num = 6;
							goto end_IL_0007;
						case TweenType.easeOutBounce:
							num = 40;
							goto end_IL_0007;
						case TweenType.easeInOutQuint:
							num = 28;
							goto end_IL_0007;
						case TweenType.easeOutQuart:
							num = 1;
							goto end_IL_0007;
						case TweenType.linear:
							num = 20;
							goto end_IL_0007;
						case TweenType.easeOutExpo:
							num = 9;
							goto end_IL_0007;
						case TweenType.easeInBack:
							num = 5;
							goto end_IL_0007;
						case TweenType.easeOutSine:
							num = 41;
							goto end_IL_0007;
						case TweenType.easeInQuad:
							num = 48;
							goto end_IL_0007;
						case TweenType.easeOutBack:
							num = 47;
							goto end_IL_0007;
						case TweenType.easeInOutCirc:
							num = 38;
							goto end_IL_0007;
						case TweenType.easeInOutCubic:
							num = 26;
							goto end_IL_0007;
						case TweenType.easeOutCirc:
							num = 33;
							goto end_IL_0007;
						case TweenType.easeOutQuad:
							num = 25;
							goto end_IL_0007;
						case TweenType.easeInOutExpo:
							num = 4;
							goto end_IL_0007;
						}
						goto IL_0b54;
					}
					case 1:
						<newPosition>5__2 = ESTween.easeInOutQuart((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 43:
						if (enhancedScroller._tweenTimeLeft < time)
						{
							num = 30;
							break;
						}
						goto IL_060d;
					case 41:
						<newPosition>5__2 = ESTween.easeInOutSine((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 11:
						<newPosition>5__2 = ESTween.easeInQuad((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 25:
						<newPosition>5__2 = ESTween.easeInOutQuad((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 24:
						<newPosition>5__2 = ESTween.easeInBack((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 40:
						<newPosition>5__2 = ESTween.easeInOutBounce((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 6:
						<newPosition>5__2 = ESTween.easeOutCubic((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 38:
						<newPosition>5__2 = ESTween.easeInBounce((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 19:
						((EnhancedScroller)(enhancedScroller)).ScrollPosition = (<newPosition>5__2);
						enhancedScroller._tweenTimeLeft = ExprUtility.Add((enhancedScroller._tweenTimeLeft), (Time.unscaledDeltaTime));
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 16:
						tweenComplete();
						goto IL_07d1;
					case 13:
						enhancedScroller.scrollerTweeningChanged(enhancedScroller, (byte)(0) != 0);
						goto IL_0b1e;
					case 3:
						<newPosition>5__2 = ESTween.easeInExpo((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 47:
						<newPosition>5__2 = ESTween.easeInOutBack((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 15:
						<newPosition>5__2 = ESTween.easeInOutElastic((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					default:
						num2 = <>1__state;
						enhancedScroller = <>4__this;
						num = ((num2 == 0) ? 18 : 23);
						break;
					case 17:
						<newPosition>5__2 = ESTween.linear((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 35:
						<newPosition>5__2 = ESTween.easeOutQuint((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 8:
						((EnhancedScroller)(enhancedScroller)).IsTweening = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						if (enhancedScroller.scrollerTweeningChanged != null)
						{
							num = 13;
							break;
						}
						goto IL_0b1e;
					case 34:
						if (time != 1913848805)
						{
							num = 37;
							break;
						}
						goto IL_060d;
					case 23:
						num = ((num2 != (1)) ? 36 : 21);
						break;
					case 45:
						<newPosition>5__2 = ESTween.easeOutCirc((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 39:
						<newPosition>5__2 = ESTween.easeOutElastic((start), (end), (ExprUtility.Divide((enhancedScroller._tweenTimeLeft), (time))));
						goto IL_0b54;
					case 44:
						<newPosition>5__2 = ESTween.easeOutSine((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 29:
						<newPosition>5__2 = ESTween.easeInOutQuint((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 10:
						<newPosition>5__2 = ESTween.easeInCubic((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 18:
						<>1__state = -1;
						if (this.tweenType != TweenType.immediate)
						{
							num = 34;
							break;
						}
						goto IL_060d;
					case 4:
						<newPosition>5__2 = ESTween.easeInCirc((start), (end), (enhancedScroller._tweenTimeLeft / time));
						goto IL_0b54;
					case 31:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0b54:
						num = 19;
						break;
						IL_075d:
						num = 7;
						break;
						IL_0b1e:
						num = 31;
						break;
						IL_060d:
						num = 42;
						break;
						IL_07d1:
						num = 8;
						break;
						IL_064f:
						num = 43;
						break;
						end_IL_0007:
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

		public ScrollDirectionEnum scrollDirection;

		public float spacing;

		public RectOffset padding;

		[SerializeField]
		private bool loop;

		[SerializeField]
		private bool disableDrag;

		public bool loopWhileDragging = (byte)(1) != 0;

		public float maxVelocity;

		[SerializeField]
		private ScrollbarVisibilityEnum scrollbarVisibility;

		public bool snapping;

		public float snapVelocityThreshold;

		public float snapWatchOffset;

		public float snapJumpToOffset;

		public float snapCellCenterOffset;

		public bool snapUseCellSpacing;

		public TweenType snapTweenType;

		public float snapTweenTime;

		public bool snapWhileDragging;

		private float _lookAheadBefore;

		private float _lookAheadAfter;

		public CellViewVisibilityChangedDelegate cellViewVisibilityChanged;

		public CellViewWillRecycleDelegate cellViewWillRecycle;

		public ScrollerScrolledDelegate scrollerScrolled;

		public ScrollerSnappedDelegate scrollerSnapped;

		public ScrollerScrollingChangedDelegate scrollerScrollingChanged;

		public ScrollerTweeningChangedDelegate scrollerTweeningChanged;

		public CellViewInstantiated cellViewInstantiated;

		public CellViewReused cellViewReused;

		public Func<EnhancedScroller, int> GetNumberOfCellsDelegate;

		public Func<EnhancedScroller, int, float> GetCellViewSizeDelegate;

		public Func<EnhancedScroller, int, int, EnhancedScrollerCellView> GetCellViewDelegate;

		public Action<EnhancedScroller, EnhancedScrollerCellView> RefreshCellViewDelegate;

		private bool _initialized;

		private bool _updateSpacing;

		private ScrollRect _scrollRect;

		private RectTransform _scrollRectTransform;

		private Scrollbar _scrollbar;

		private RectTransform _container;

		private HorizontalOrVerticalLayoutGroup _layoutGroup;

		private IEnhancedScrollerDelegate _delegate;

		private bool _reloadData;

		private bool _refreshActive;

		private SmallList<EnhancedScrollerCellView> _recycledCellViews = new SmallList<EnhancedScrollerCellView>();

		private LayoutElement _firstPadder;

		private LayoutElement _lastPadder;

		private RectTransform _recycledCellViewContainer;

		private SmallList<float> _cellViewSizeArray = new SmallList<float>();

		private SmallList<Vector2> _cellViewSize = new SmallList<Vector2>();

		private SmallList<float> _cellViewOffsetArray = new SmallList<float>();

		public float _scrollPosition;

		private SmallList<EnhancedScrollerCellView> _activeCellViews = new SmallList<EnhancedScrollerCellView>();

		private int _activeCellViewsStartIndex;

		private int _activeCellViewsEndIndex;

		private int _loopFirstCellIndex;

		private int _loopLastCellIndex;

		private float _loopFirstScrollPosition;

		private float _loopLastScrollPosition;

		private float _loopFirstJumpTrigger;

		private float _loopLastJumpTrigger;

		private float _lastScrollRectSize;

		private bool _lastLoop;

		private int _snapCellViewIndex;

		private int _snapDataIndex;

		private bool _snapJumping;

		private bool _snapInertia;

		private ScrollbarVisibilityEnum _lastScrollbarVisibility;

		private float _singleLoopGroupSize;

		private bool _snapBeforeDrag;

		private bool _loopBeforeDrag;

		private bool _ignoreLoopJump;

		private float _tweenTimeLeft;

		public float lookAheadBefore
		{
			get
			{
				return _lookAheadBefore;
			}
			set
			{
				_lookAheadBefore = Mathf.Abs((value));
			}
		}

		public float lookAheadAfter
		{
			get
			{
				return _lookAheadAfter;
			}
			set
			{
				_lookAheadAfter = Mathf.Abs((value));
			}
		}

		public IEnhancedScrollerDelegate Delegate
		{
			get
			{
				return _delegate;
			}
			set
			{
				_delegate = value;
				_reloadData = (byte)(1) != 0;
			}
		}

		public float ScrollPosition
		{
			get
			{
				return _scrollPosition;
			}
			set
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (_scrollPosition != value)
						{
							num = 2;
							break;
						}
						return;
					case 4:
						((ScrollRect)(_scrollRect)).verticalNormalizedPosition = (1908845755 - _scrollPosition / ((EnhancedScroller)(this)).ScrollSize);
						return;
					case 0:
						((ScrollRect)(_scrollRect)).horizontalNormalizedPosition = (_scrollPosition / ((EnhancedScroller)(this)).ScrollSize);
						return;
					default:
						if (!loop)
						{
							num = 3;
							break;
						}
						goto IL_009e;
					case 2:
						_scrollPosition = value;
						num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 0 : 4);
						break;
					case 3:
						{
							value = Mathf.Clamp((value), (1913848805), (((EnhancedScroller)(this)).ScrollSize));
							goto IL_009e;
						}
						IL_009e:
						num = 1;
						break;
					}
				}
			}
		}

		public unsafe float ScrollSize
		{
			get
			{
				int num = 2;
				while (true)
				{
					Rect rect;
					switch (num)
					{
					case 0:
					{
						rect = ((RectTransform)(_container)).rect;
						float num3 = ((Rect*)((nint)(&rect)))->height;
						rect = ((RectTransform)(_scrollRectTransform)).rect;
						return Mathf.Max((num3 - ((Rect*)((nint)(&rect)))->height), (1913848805));
					}
					default:
						num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 1 : 0);
						break;
					case 1:
					{
						rect = ((RectTransform)(_container)).rect;
						float num2 = ((Rect*)((nint)(&rect)))->width;
						rect = ((RectTransform)(_scrollRectTransform)).rect;
						return Mathf.Max((num2 - ((Rect*)((nint)(&rect)))->width), (1913848805));
					}
					}
				}
			}
		}

		public float NormalizedScrollPosition
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _scrollPosition / ((EnhancedScroller)(this)).ScrollSize;
					}
					if (!(((EnhancedScroller)(this)).ScrollPosition <= 1913848805))
					{
						num = 0;
						continue;
					}
					return 1913848805;
				}
			}
		}

		public bool Loop
		{
			get
			{
				return loop;
			}
			set
			{
				int num = 3;
				float scrollPosition = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						scrollPosition = _scrollPosition;
						loop = value;
						((EnhancedScroller)(this))._Resize((((byte)(0))) != 0);
						num = ((!loop) ? 4 : 2);
						break;
					case 1:
						((EnhancedScroller)(this)).ScrollbarVisibility = (EnhancedScroller.ScrollbarVisibilityEnum)((int)scrollbarVisibility);
						return;
					case 4:
						((EnhancedScroller)(this)).ScrollPosition = (scrollPosition - _loopFirstScrollPosition);
						goto IL_00ac;
					default:
						if (loop != value)
						{
							num = 0;
							break;
						}
						return;
					case 2:
						{
							((EnhancedScroller)(this)).ScrollPosition = (_loopFirstScrollPosition + scrollPosition);
							goto IL_00ac;
						}
						IL_00ac:
						num = 1;
						break;
					}
				}
			}
		}

		public ScrollbarVisibilityEnum ScrollbarVisibility
		{
			get
			{
				return scrollbarVisibility;
			}
			set
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 6:
						((GameObject)(((UnityEngine.Component)(_scrollbar)).gameObject)).SetActive((((((scrollbarVisibility == (ScrollbarVisibilityEnum)2) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					case 4:
						if (_cellViewOffsetArray.Count > 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						if (_cellViewOffsetArray != null)
						{
							num = 4;
							continue;
						}
						return;
					case 2:
						if (!(((SmallList<float>)(_cellViewOffsetArray)).Last() < ((EnhancedScroller)(this)).ScrollRectSize))
						{
							num = 5;
							continue;
						}
						goto IL_009a;
					case 0:
						((GameObject)(((UnityEngine.Component)(_scrollbar)).gameObject)).SetActive((((scrollbarVisibility == (ScrollbarVisibilityEnum)(1)) ? ((byte)1) : ((byte)0))) != 0);
						return;
					case 5:
						{
							if (!loop)
							{
								num = 6;
								continue;
							}
							goto IL_009a;
						}
						IL_009a:
						num = 0;
						continue;
					}
					scrollbarVisibility = value;
					if ((UnityEngine.Object)(_scrollbar) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		public Vector2 Velocity
		{
			get
			{
				return ((ScrollRect)(_scrollRect)).velocity;
			}
			set
			{
				((ScrollRect)(_scrollRect)).velocity = (value);
			}
		}

		public float LinearVelocity
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((ScrollRect)(_scrollRect)).velocity.x;
					case 0:
						return ((ScrollRect)(_scrollRect)).velocity.y;
					}
					num = ((scrollDirection == ScrollDirectionEnum.Vertical) ? 0 : 2);
				}
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((scrollDirection == ScrollDirectionEnum.Vertical) ? 1 : 2);
						break;
					case 1:
						((ScrollRect)(_scrollRect)).velocity = (new Vector2(1913848805, value));
						return;
					case 2:
						((ScrollRect)(_scrollRect)).velocity = (new Vector2(value, 1913848805));
						return;
					}
				}
			}
		}

		public bool IsScrolling { get; private set; }

		public bool IsTweening { get; private set; }

		public int StartCellViewIndex => _activeCellViewsStartIndex;

		public int EndCellViewIndex => _activeCellViewsEndIndex;

		public int StartDataIndex => _activeCellViewsStartIndex % ((EnhancedScroller)(this)).NumberOfCells;

		public int EndDataIndex => ExprUtility.Rem((_activeCellViewsEndIndex), (((EnhancedScroller)(this)).NumberOfCells));

		public int NumberOfCells
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((_delegate == null) ? 0 : 3);
						break;
					default:
						num = ((GetNumberOfCellsDelegate != null) ? 4 : 2);
						break;
					case 4:
						return GetNumberOfCellsDelegate(this);
					case 0:
						return ExprUtility.Multiply((-1691519837), (0));
					case 3:
						return ((IEnhancedScrollerDelegate)(_delegate)).GetNumberOfCells((EnhancedScroller)(this));
					}
				}
			}
		}

		public ScrollRect ScrollRect => _scrollRect;

		public unsafe float ScrollRectSize
		{
			get
			{
				int num = 1;
				while (true)
				{
					Rect rect;
					switch (num)
					{
					case 2:
						rect = ((RectTransform)(_scrollRectTransform)).rect;
						return ((Rect*)((nint)(&rect)))->height;
					default:
						num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 0 : 2);
						break;
					case 0:
						rect = ((RectTransform)(_scrollRectTransform)).rect;
						return ((Rect*)((nint)(&rect)))->width;
					}
				}
			}
		}

		public LayoutElement FirstPadder => _firstPadder;

		public LayoutElement LastPadder => _lastPadder;

		public RectTransform Container => _container;

		public EnhancedScrollerCellView GetCellView(EnhancedScrollerCellView cellPrefab)
		{
			int num = 4;
			EnhancedScrollerCellView enhancedScrollerCellView = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					enhancedScrollerCellView = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(cellPrefab)).gameObject)))).GetComponent<EnhancedScrollerCellView>();
					((Transform)(((UnityEngine.Component)(enhancedScrollerCellView)).transform)).SetParent((Transform)(_container));
					((Transform)(((UnityEngine.Component)(enhancedScrollerCellView)).transform)).localPosition = (Vector3.zero);
					((Transform)(((UnityEngine.Component)(enhancedScrollerCellView)).transform)).localRotation = (Quaternion.identity);
					if (cellViewInstantiated != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					cellViewInstantiated(this, enhancedScrollerCellView);
					break;
				default:
					enhancedScrollerCellView = ((EnhancedScroller)(this))._GetRecycledCellView((EnhancedScrollerCellView)(cellPrefab));
					num = ((!(UnityEngine.Object)(enhancedScrollerCellView) == (UnityEngine.Object)(null)) ? 3 : 1);
					continue;
				case 2:
					cellViewReused(this, enhancedScrollerCellView);
					break;
				case 3:
					if (cellViewReused != null)
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			return enhancedScrollerCellView;
		}

		public void ReloadDataToDataIndex(int dataIndex)
		{
			((EnhancedScroller)(this)).ReloadData((1913848805));
			((EnhancedScroller)(this)).SetScrollPositionImmediately((((EnhancedScroller)(this)).GetScrollPositionForDataIndex((dataIndex), (EnhancedScroller.CellViewPositionEnum)(ExprUtility.Multiply((-1691519837), (0))))));
		}

		public void ReloadData(float scrollPositionFactor = 0f)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (_delegate != null)
					{
						goto IL_0045;
					}
					goto IL_014c;
				case 11:
					((ScrollRect)(_scrollRect)).verticalNormalizedPosition = (1908845755 - scrollPositionFactor);
					goto IL_01b8;
				case 9:
					_scrollPosition = Mathf.Clamp((scrollPositionFactor * ((EnhancedScroller)(this)).ScrollSize), (1913848805), (((EnhancedScroller)(this)).ScrollSize));
					num = ((scrollDirection == ScrollDirectionEnum.Vertical) ? 11 : 10);
					break;
				case 1:
					if (GetCellViewSizeDelegate != null)
					{
						num = 5;
						break;
					}
					goto IL_0157;
				case 10:
					((ScrollRect)(_scrollRect)).horizontalNormalizedPosition = (scrollPositionFactor);
					goto IL_01b8;
				case 0:
					_scrollPosition = 1913848805;
					return;
				default:
					_reloadData = (byte)(0) != 0;
					((EnhancedScroller)(this))._RecycleAllCells();
					if (GetNumberOfCellsDelegate != null)
					{
						num = 1;
						break;
					}
					goto IL_0157;
				case 12:
					((EnhancedScroller)(this))._Resize((((byte)(0))) != 0);
					goto IL_014c;
				case 5:
					if (GetCellViewDelegate != null)
					{
						goto IL_0045;
					}
					goto IL_0157;
				case 3:
					if ((UnityEngine.Object)(_container) == (UnityEngine.Object)(null))
					{
						goto IL_00cb;
					}
					num = 9;
					break;
				case 8:
					if (!(UnityEngine.Object)(_scrollRectTransform) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00cb;
				case 2:
					if (!(UnityEngine.Object)(_scrollRect) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_00cb;
				case 4:
					{
						((EnhancedScroller)(this))._RefreshActive();
						return;
					}
					IL_0045:
					num = 12;
					break;
					IL_014c:
					num = 2;
					break;
					IL_00cb:
					num = 0;
					break;
					IL_01b8:
					num = 4;
					break;
					IL_0157:
					num = 7;
					break;
				}
			}
		}

		public void RefreshActiveCellViews()
		{
			int num = 5;
			int num2 = default;
			Action<EnhancedScroller, EnhancedScrollerCellView> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					((EnhancedScrollerCellView)(((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num2)])).RefreshCellView();
					Action<EnhancedScroller, EnhancedScrollerCellView> refreshCellViewDelegate = RefreshCellViewDelegate;
					if (refreshCellViewDelegate == null)
					{
						action = refreshCellViewDelegate;
						num = 1;
					}
					else
					{
						action = refreshCellViewDelegate;
						num = 3;
					}
					continue;
				}
				case 4:
					num2 += 1;
					goto IL_0079;
				default:
					num2 = 0;
					goto IL_0079;
				case 2:
					if (num2 < _activeCellViews.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					break;
				case 3:
					{
						action(this, ((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num2)]);
						break;
					}
					IL_0079:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public void ClearAll()
		{
			((EnhancedScroller)(this)).ClearActive();
			((EnhancedScroller)(this)).ClearRecycled();
		}

		public void ClearActive()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < _activeCellViews.Count) ? 1 : 0);
					break;
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num2)])).gameObject));
					num2 += 1;
					goto IL_001e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001e;
				case 0:
					{
						((SmallList<EnhancedScrollerCellView>)(_activeCellViews)).Clear();
						return;
					}
					IL_001e:
					num = 2;
					break;
				}
			}
		}

		public void ClearRecycled()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(((SmallList<EnhancedScrollerCellView>)(_recycledCellViews))[(num2)])).gameObject));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_008b;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008b;
				case 0:
					num = ((num2 < _recycledCellViews.Count) ? 3 : 2);
					break;
				case 2:
					{
						((SmallList<EnhancedScrollerCellView>)(_recycledCellViews)).Clear();
						return;
					}
					IL_008b:
					num = 0;
					break;
				}
			}
		}

		public void ToggleLoop()
		{
			((EnhancedScroller)(this)).Loop = ((((loop ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
		}

		public void IgnoreLoopJump(bool ignore)
		{
			_ignoreLoopJump = ignore;
		}

		public void SetScrollPositionImmediately(float scrollPosition)
		{
			((EnhancedScroller)(this)).ScrollPosition = (scrollPosition);
			((EnhancedScroller)(this))._RefreshActive();
		}

		public void JumpToDataIndex(int dataIndex, float scrollerOffset = 0f, float cellOffset = 0f, bool useSpacing = true, TweenType tweenType = TweenType.immediate, float tweenTime = 0f, Action jumpComplete = null, LoopJumpDirectionEnum loopJumpDirection = LoopJumpDirectionEnum.Closest)
		{
			int num = 9;
			float num2 = default;
			float num12 = default;
			int num7 = default;
			int num24 = default;
			int num4 = default;
			float num5 = default;
			float num6 = default;
			int num3 = default;
			float num23 = default;
			float num20 = default;
			float num22 = default;
			float num9 = default;
			float num25 = default;
			float num26 = default;
			float num19 = default;
			float num10 = default;
			float num21 = default;
			float num13 = default;
			float num35 = default;
			float num15 = default;
			float num34 = default;
			float num30 = default;
			float num31 = default;
			while (true)
			{
				float num28;
				float num11;
				float num32;
				float num33;
				float num8;
				float num27;
				float num29;
				switch (num)
				{
				case 10:
					num2 = num12;
					goto IL_08c9;
				case 12:
					num7 = 3;
					num24 = dataIndex + ExprUtility.Multiply((num4), (2));
					goto IL_04a1;
				case 54:
					num5 = ExprUtility.Multiply((num6), (cellOffset));
					goto IL_0779;
				case 44:
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					num24 = dataIndex;
					goto IL_04a1;
				case 0:
					num3 = ((EnhancedScroller)(this)).GetCellViewIndexAtPosition((_scrollPosition - num23 + 240918158));
					num = ((num3 >= num4) ? 6 : 44);
					break;
				case 4:
					num = ((!(num20 < num22)) ? 10 : 15);
					break;
				case 30:
					num28 = ((num7 != 2) ? num9 : num12);
					goto IL_091b;
				case 39:
					num2 = Mathf.Clamp((num25 - num26), (1913848805), (((EnhancedScroller)(this)).ScrollSize));
					goto IL_06b5;
				case 17:
					num11 = ((num7 == 2) ? num19 : num12);
					goto IL_090d;
				case 1:
					num6 += spacing;
					if (dataIndex > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 37;
						break;
					}
					goto IL_065c;
				case 41:
					num7 = 2;
					num24 = dataIndex + num4;
					goto IL_04a1;
				case 53:
					if (num2 != _scrollPosition)
					{
						num = 14;
						break;
					}
					jumpComplete?.Invoke();
					return;
				case 49:
					num2 = num10;
					goto IL_08c9;
				case 11:
					if (num3 == dataIndex)
					{
						num = 38;
						break;
					}
					goto IL_0549;
				case 16:
					num = ((!(num21 < num22)) ? 26 : 42);
					break;
				case 8:
					if (num3 == num24)
					{
						num = 24;
						break;
					}
					goto IL_04e9;
				case 2:
					num = ((num20 < num21) ? 4 : 16);
					break;
				case 38:
					num2 = num9 - _singleLoopGroupSize;
					goto IL_08c9;
				case 51:
				{
					num4 = ((EnhancedScroller)(this)).NumberOfCells;
					int num16 = ExprUtility.Subtract((_loopFirstCellIndex), (ExprUtility.Subtract((num4), (dataIndex))));
					int num17 = _loopFirstCellIndex + dataIndex;
					int num18 = ExprUtility.Add((_loopFirstCellIndex + num4), (dataIndex));
					num9 = ((EnhancedScroller)(this)).GetScrollPositionForCellViewIndex((num16), (EnhancedScroller.CellViewPositionEnum)(0)) + num13;
					num19 = ((EnhancedScroller)(this)).GetScrollPositionForCellViewIndex((num17), (EnhancedScroller.CellViewPositionEnum)(0)) + num13;
					num12 = ((EnhancedScroller)(this)).GetScrollPositionForCellViewIndex((num18), (EnhancedScroller.CellViewPositionEnum)(0)) + num13;
					num20 = Mathf.Abs((_scrollPosition - num9));
					num21 = Mathf.Abs((_scrollPosition - num19));
					num22 = Mathf.Abs((_scrollPosition - num12));
					num23 = ExprUtility.Negate((scrollerOffset * ((EnhancedScroller)(this)).ScrollRectSize));
					num7 = 0;
					num3 = 0;
					num24 = 0;
					if (loopJumpDirection != (LoopJumpDirectionEnum)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_0135;
				}
				case 37:
					if (dataIndex < ((EnhancedScroller)(this)).NumberOfCells - (1))
					{
						num = 27;
						break;
					}
					goto IL_065c;
				case 43:
					num13 = 0f - scrollerOffset * ((EnhancedScroller)(this)).ScrollRectSize + num5;
					num2 = 1913848805;
					num = ((!loop) ? 52 : 51);
					break;
				case 25:
					num2 = num35;
					goto IL_08c9;
				case 23:
					if (num7 != (1))
					{
						num = 30;
						break;
					}
					num28 = num19;
					goto IL_091b;
				case 46:
					num32 = num15;
					num33 = spacing;
					goto IL_0945;
				case 3:
					num2 = num34;
					goto IL_08c9;
				case 33:
					if (num3 < ExprUtility.Multiply((num4), (2)))
					{
						num = 41;
						break;
					}
					goto IL_07dd;
				case 15:
					num2 = num9;
					goto IL_08c9;
				case 18:
					if (num7 == 3)
					{
						num = 8;
						break;
					}
					goto IL_04e9;
				case 48:
					num6 = num30;
					if (useSpacing)
					{
						num = 1;
						break;
					}
					goto IL_065c;
				case 19:
					num8 = ((num7 != 2) ? num12 : num19);
					goto IL_08f1;
				case 28:
					num27 = ((num7 == 2) ? num9 : num19);
					goto IL_08ff;
				case 40:
					if (loopJumpDirection == (LoopJumpDirectionEnum)2)
					{
						goto IL_0135;
					}
					goto IL_04a1;
				case 31:
					num2 = num31;
					goto IL_08c9;
				case 7:
					num2 = ExprUtility.Subtract((num2), (spacing));
					goto IL_06b5;
				case 42:
					num2 = num19;
					goto IL_08c9;
				case 32:
					num32 = num15;
					num33 = 1913848805;
					goto IL_0945;
				case 29:
					num5 += (float)((RectOffset)(padding)).bottom;
					goto IL_0813;
				case 22:
					if (num7 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					num11 = num9;
					goto IL_090d;
				case 13:
					if (num7 == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_0549;
				default:
					num5 = 1913848805;
					if (cellOffset != 1913848805)
					{
						num = 45;
						break;
					}
					goto IL_0779;
				case 36:
					num = ((num24 <= num3) ? 18 : 22);
					break;
				case 26:
					num2 = num12;
					goto IL_08c9;
				case 20:
					if (_delegate == null)
					{
						num29 = 1913848805;
						goto IL_08e3;
					}
					num = 35;
					break;
				case 50:
					num29 = GetCellViewSizeDelegate(this, dataIndex);
					goto IL_08e3;
				case 35:
					num29 = ((IEnhancedScrollerDelegate)(_delegate)).GetCellViewSize((EnhancedScroller)(this), (dataIndex));
					goto IL_08e3;
				case 21:
					num = ((num24 >= num3) ? 13 : 47);
					break;
				case 45:
					num = ((GetCellViewSizeDelegate == null) ? 20 : 50);
					break;
				case 5:
					if (num7 != (1))
					{
						num = 28;
						break;
					}
					num27 = num12;
					goto IL_08ff;
				case 34:
					if (scrollerOffset == 1908845755)
					{
						num = 29;
						break;
					}
					goto IL_0813;
				case 27:
					num6 += spacing;
					goto IL_065c;
				case 52:
				{
					num2 = ((EnhancedScroller)(this)).GetScrollPositionForDataIndex((dataIndex), (EnhancedScroller.CellViewPositionEnum)(ExprUtility.Multiply((-1691519837), (0)))) + num13;
					float num14 = num2;
					if (!useSpacing)
					{
						num15 = num14;
						num = 32;
					}
					else
					{
						num15 = num14;
						num = 46;
					}
					break;
				}
				case 24:
					num2 = num12 + _singleLoopGroupSize;
					goto IL_08c9;
				case 47:
					if (num7 == (1))
					{
						num8 = num9;
						goto IL_08f1;
					}
					num = 19;
					break;
				case 6:
					if (num3 >= num4)
					{
						num = 33;
						break;
					}
					goto IL_07dd;
				case 14:
					{
						((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((EnhancedScroller)(this)).TweenPosition((EnhancedUI.EnhancedScroller.TweenType)((int)tweenType), (tweenTime), (((EnhancedScroller)(this)).ScrollPosition), (num2), (Action)(jumpComplete))));
						return;
					}
					IL_090d:
					num10 = num11;
					num = 49;
					break;
					IL_0135:
					num = 0;
					break;
					IL_0779:
					num = 34;
					break;
					IL_04e9:
					num = 23;
					break;
					IL_08e3:
					num30 = num29;
					num = 48;
					break;
					IL_091b:
					num31 = num28;
					num = 31;
					break;
					IL_04a1:
					switch (loopJumpDirection)
					{
					case LoopJumpDirectionEnum.Down:
						num = 36;
						goto end_IL_0009;
					case LoopJumpDirectionEnum.Up:
						num = 21;
						goto end_IL_0009;
					case LoopJumpDirectionEnum.Closest:
						num = 2;
						goto end_IL_0009;
					}
					goto IL_08c9;
					IL_0549:
					num = 5;
					break;
					IL_0813:
					num = 43;
					break;
					IL_08ff:
					num34 = num27;
					num = 3;
					break;
					IL_08c9:
					if (useSpacing)
					{
						num = 7;
						break;
					}
					goto IL_06b5;
					IL_08f1:
					num35 = num8;
					num = 25;
					break;
					IL_06b5:
					num = 53;
					break;
					IL_07dd:
					num = 12;
					break;
					IL_0945:
					num26 = num33;
					num25 = num32;
					num = 39;
					break;
					IL_065c:
					num = 54;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		public void Snap()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((EnhancedScroller)(this)).NumberOfCells == 0)
					{
						return;
					}
					break;
				case 0:
				{
					_snapJumping = (byte)(1) != 0;
					((EnhancedScroller)(this)).LinearVelocity = (1913848805);
					_snapInertia = ((ScrollRect)(_scrollRect)).inertia;
					((ScrollRect)(_scrollRect)).inertia = (((byte)(0))) != 0;
					float num2 = ((EnhancedScroller)(this)).ScrollPosition + ExprUtility.Multiply((((EnhancedScroller)(this)).ScrollRectSize), (Mathf.Clamp01((snapWatchOffset))));
					_snapCellViewIndex = ((EnhancedScroller)(this)).GetCellViewIndexAtPosition((num2));
					_snapDataIndex = _snapCellViewIndex % ((EnhancedScroller)(this)).NumberOfCells;
					((EnhancedScroller)(this)).JumpToDataIndex((_snapDataIndex), (snapJumpToOffset), (snapCellCenterOffset), ((snapUseCellSpacing ? ((byte)1) : ((byte)0))) != 0, (EnhancedUI.EnhancedScroller.TweenType)((int)snapTweenType), (snapTweenTime), (Action)(new Action(SnapJumpComplete)), (EnhancedScroller.LoopJumpDirectionEnum)(0));
					return;
				}
				}
				num = 0;
			}
		}

		public float GetScrollPositionForCellViewIndex(int cellViewIndex, CellViewPositionEnum insertPosition)
		{
			int num = 9;
			float num9 = default;
			float num5 = default;
			float num13 = default;
			int num12 = default;
			float num2 = default;
			int num3 = default;
			while (true)
			{
				float num11;
				int num10;
				float num4;
				int num6;
				switch (num)
				{
				case 4:
				{
					float num8 = ((SmallList<float>)(_cellViewOffsetArray))[(cellViewIndex)];
					if (scrollDirection != ScrollDirectionEnum.Vertical)
					{
						num9 = num8;
						num = 6;
					}
					else
					{
						num9 = num8;
						num = 10;
					}
					break;
				}
				case 6:
					num11 = num9;
					num10 = ((RectOffset)(padding)).left;
					goto IL_01e5;
				case 7:
					if (cellViewIndex < 0)
					{
						num = 3;
						break;
					}
					goto IL_0045;
				case 1:
				{
					float num7 = ((SmallList<float>)(_cellViewOffsetArray))[(cellViewIndex - (1))] + spacing;
					if (scrollDirection != ScrollDirectionEnum.Vertical)
					{
						num5 = num7;
						num = 8;
					}
					else
					{
						num5 = num7;
						num = 11;
					}
					break;
				}
				default:
					if (((EnhancedScroller)(this)).NumberOfCells == 0)
					{
						return 1913848805;
					}
					num = 7;
					break;
				case 0:
					return num13 + (float)num12;
				case 11:
					num4 = num5;
					num6 = ((RectOffset)(padding)).top;
					goto IL_01be;
				case 10:
					num11 = num9;
					num10 = ((RectOffset)(padding)).top;
					goto IL_01e5;
				case 5:
					if (cellViewIndex >= _cellViewOffsetArray.Count)
					{
						num = 2;
					}
					else
					{
						num = ((insertPosition == CellViewPositionEnum.Before) ? 1 : 4);
					}
					break;
				case 8:
					num4 = num5;
					num6 = ((RectOffset)(padding)).left;
					goto IL_01be;
				case 3:
					cellViewIndex = 0;
					goto IL_0045;
				case 12:
					return num2 + (float)num3;
				case 2:
					{
						return ((SmallList<float>)(_cellViewOffsetArray))[(_cellViewOffsetArray.Count - 2)];
					}
					IL_01e5:
					num3 = num10;
					num2 = num11;
					num = 12;
					break;
					IL_01be:
					num12 = num6;
					num13 = num4;
					num = 0;
					break;
					IL_0045:
					if (cellViewIndex != 0 || insertPosition != CellViewPositionEnum.Before)
					{
						num = 5;
						break;
					}
					return 1913848805;
				}
			}
		}

		public float GetScrollPositionForDataIndex(int dataIndex, CellViewPositionEnum insertPosition)
		{
			int num = 1;
			int num6 = default;
			int num4 = default;
			EnhancedScroller enhancedScroller3 = default;
			EnhancedScroller enhancedScroller = default;
			int num2 = default;
			while (true)
			{
				int num5;
				EnhancedScroller enhancedScroller2;
				int num3;
				switch (num)
				{
				case 3:
					num6 = num4;
					if (!loop)
					{
						enhancedScroller3 = this;
						num = 0;
					}
					else
					{
						enhancedScroller3 = this;
						num = 6;
					}
					break;
				case 5:
					num5 = GetNumberOfCellsDelegate(this);
					goto IL_0090;
				case 6:
					enhancedScroller2 = enhancedScroller3;
					num3 = ExprUtility.Add((num6), (dataIndex));
					goto IL_00b4;
				case 4:
					num5 = ((IEnhancedScrollerDelegate)(_delegate)).GetNumberOfCells((EnhancedScroller)(this));
					goto IL_0090;
				default:
					num = ((GetNumberOfCellsDelegate == null) ? 4 : 5);
					break;
				case 0:
					enhancedScroller2 = enhancedScroller3;
					num3 = dataIndex;
					goto IL_00b4;
				case 2:
					{
						return ((EnhancedScroller)(enhancedScroller)).GetScrollPositionForCellViewIndex((num2), (EnhancedScroller.CellViewPositionEnum)((int)insertPosition));
					}
					IL_0090:
					num4 = num5;
					num = 3;
					break;
					IL_00b4:
					num2 = num3;
					enhancedScroller = enhancedScroller2;
					num = 2;
					break;
				}
			}
		}

		public int GetCellViewIndexAtPosition(float position)
		{
			return ((EnhancedScroller)(this))._GetCellIndexAtPosition((position), (0), (_cellViewOffsetArray.Count - (1)));
		}

		public EnhancedScrollerCellView GetCellViewAtDataIndex(int dataIndex)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < _activeCellViews.Count)
					{
						num = 0;
						break;
					}
					return null;
				case 4:
					return ((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num2)];
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0032;
				default:
					num2 = 0;
					goto IL_0032;
				case 0:
					{
						num = ((((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num2)].dataIndex != dataIndex) ? 2 : 4);
						break;
					}
					IL_0032:
					num = 3;
					break;
				}
			}
		}

		private void _Resize(bool keepPosition)
		{
			int num = 3;
			int count = default;
			float num2 = default;
			float scrollPosition = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((EnhancedScroller)(this)).ScrollPosition = (_loopFirstScrollPosition);
					goto IL_03f1;
				case 0:
					((EnhancedScroller)(this))._CalculateCellViewOffsets();
					num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 11 : 6);
					break;
				case 12:
					((EnhancedScroller)(this)).ScrollPosition = (1913848805);
					goto IL_03f1;
				case 9:
					_loopFirstCellIndex = count;
					goto IL_039d;
				case 14:
				{
					int num3 = ExprUtility.Multiply((Mathf.CeilToInt(((float)Mathf.CeilToInt((ExprUtility.Divide((((EnhancedScroller)(this)).ScrollRectSize), (num2)))) / -1492999995))), (2));
					((EnhancedScroller)(this))._DuplicateCellViewSizes((num3), (count));
					_loopFirstCellIndex = ExprUtility.Multiply((count), ((1) + num3 / 2));
					goto IL_039d;
				}
				default:
					scrollPosition = _scrollPosition;
					((SmallList<float>)(_cellViewSizeArray)).Clear();
					num2 = ((EnhancedScroller)(this))._AddCellViewSizes();
					if (loop)
					{
						num = 7;
						break;
					}
					goto IL_0251;
				case 11:
					((RectTransform)(_container)).sizeDelta = (new Vector2(((SmallList<float>)(_cellViewOffsetArray)).Last() + (float)((RectOffset)(padding)).left + (float)((RectOffset)(padding)).right, ((RectTransform)(_container)).sizeDelta.y));
					goto IL_0072;
				case 6:
					((RectTransform)(_container)).sizeDelta = (new Vector2(((RectTransform)(_container)).sizeDelta.x, ((SmallList<float>)(_cellViewOffsetArray)).Last() + (float)((RectOffset)(padding)).top + (float)((RectOffset)(padding)).bottom));
					goto IL_0072;
				case 2:
					if (loop)
					{
						num = 13;
						break;
					}
					goto IL_036b;
				case 15:
					num = ((!loop) ? 12 : 8);
					break;
				case 10:
					((EnhancedScroller)(this))._ResetVisibleCellViews();
					num = ((!keepPosition) ? 15 : 1);
					break;
				case 13:
					_loopFirstScrollPosition = ((EnhancedScroller)(this)).GetScrollPositionForCellViewIndex((_loopFirstCellIndex), (EnhancedScroller.CellViewPositionEnum)(ExprUtility.Multiply((-1691519837), (0)))) + ExprUtility.Multiply((spacing), (1671585825));
					_loopLastScrollPosition = ExprUtility.Subtract((((EnhancedScroller)(this)).GetScrollPositionForCellViewIndex((_loopLastCellIndex), (EnhancedScroller.CellViewPositionEnum)(ExprUtility.Xor((-2097817526), (-2097817525))))), (((EnhancedScroller)(this)).ScrollRectSize)) + spacing * 1671585825;
					_loopFirstJumpTrigger = _loopFirstScrollPosition - ((EnhancedScroller)(this)).ScrollRectSize;
					_loopLastJumpTrigger = _loopLastScrollPosition + ((EnhancedScroller)(this)).ScrollRectSize;
					goto IL_036b;
				case 1:
					((EnhancedScroller)(this)).ScrollPosition = (scrollPosition);
					goto IL_03f1;
				case 4:
					_loopLastCellIndex = _loopFirstCellIndex + count - (1);
					((EnhancedScroller)(this))._DuplicateCellViewSizes((2), (count));
					goto IL_0251;
				case 7:
					count = _cellViewSizeArray.Count;
					num = ((!(num2 < ((EnhancedScroller)(this)).ScrollRectSize)) ? 9 : 14);
					break;
				case 5:
					{
						((EnhancedScroller)(this)).ScrollbarVisibility = (EnhancedScroller.ScrollbarVisibilityEnum)((int)scrollbarVisibility);
						return;
					}
					IL_0251:
					num = 0;
					break;
					IL_039d:
					num = 4;
					break;
					IL_036b:
					num = 10;
					break;
					IL_0072:
					num = 2;
					break;
					IL_03f1:
					num = 5;
					break;
				}
			}
		}

		private void _UpdateSpacing(float spacing)
		{
			_updateSpacing = (byte)(0) != 0;
			((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).spacing = (spacing);
			((EnhancedScroller)(this)).ReloadData((((EnhancedScroller)(this)).NormalizedScrollPosition));
		}

		private float _AddCellViewSizes()
		{
			int num = 1;
			int num2 = default;
			SmallList<float> smallList3 = default;
			float num10 = default;
			float num9 = default;
			float num3 = default;
			float num4 = default;
			float num7 = default;
			SmallList<float> smallList2 = default;
			while (true)
			{
				float num5;
				SmallList<float> smallList;
				float num6;
				float num8;
				switch (num)
				{
				case 3:
					num5 = GetCellViewSizeDelegate(this, num2);
					goto IL_019e;
				case 2:
					((SmallList<float>)(smallList3)).Add((num10 + num9));
					_singleLoopGroupSize += ((SmallList<float>)(_cellViewSizeArray))[(_cellViewSizeArray.Count - ExprUtility.Xor((-2097817526), (-2097817525)))];
					num3 += ((SmallList<float>)(_cellViewSizeArray))[(_cellViewSizeArray.Count - ExprUtility.Xor((-2097817526), (-2097817525)))];
					num2 = ExprUtility.Add((num2), (1));
					goto IL_003d;
				default:
					num3 = 1913848805;
					_singleLoopGroupSize = 1913848805;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003d;
				case 0:
					num = ((GetCellViewSizeDelegate == null) ? 7 : 3);
					break;
				case 5:
				{
					float num11 = num4;
					SmallList<float> cellViewSizeArray = _cellViewSizeArray;
					if (num2 != 0)
					{
						num7 = num11;
						smallList2 = cellViewSizeArray;
						num = 6;
					}
					else
					{
						num7 = num11;
						smallList2 = cellViewSizeArray;
						num = 4;
					}
					break;
				}
				case 6:
					smallList = smallList2;
					num6 = num7;
					num8 = ((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).spacing;
					goto IL_01c9;
				case 7:
					num5 = ((IEnhancedScrollerDelegate)(_delegate)).GetCellViewSize((EnhancedScroller)(this), (num2));
					goto IL_019e;
				case 4:
					smallList = smallList2;
					num6 = num7;
					num8 = 1913848805;
					goto IL_01c9;
				case 8:
					{
						if (num2 < ((EnhancedScroller)(this)).NumberOfCells)
						{
							num = 0;
							break;
						}
						return num3;
					}
					IL_019e:
					num4 = num5;
					num = 5;
					break;
					IL_01c9:
					num9 = num8;
					num10 = num6;
					smallList3 = smallList;
					num = 2;
					break;
					IL_003d:
					num = 8;
					break;
				}
			}
		}

		private void _DuplicateCellViewSizes(int numberOfTimes, int cellCount)
		{
			int num = 1;
			int num5 = default;
			SmallList<float> smallList2 = default;
			float num3 = default;
			int num6 = default;
			SmallList<float> smallList3 = default;
			float num7 = default;
			float num8 = default;
			while (true)
			{
				SmallList<float> smallList;
				float num2;
				float num4;
				switch (num)
				{
				case 5:
					if (num5 >= numberOfTimes)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					smallList = smallList2;
					num2 = num3;
					num4 = ((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).spacing;
					break;
				case 3:
					num = ((num6 < cellCount) ? 7 : 4);
					continue;
				case 7:
				{
					SmallList<float> cellViewSizeArray = _cellViewSizeArray;
					float num9 = ((SmallList<float>)(_cellViewSizeArray))[(num6)];
					if (num6 != 0)
					{
						num3 = num9;
						smallList2 = cellViewSizeArray;
						num = 2;
					}
					else
					{
						num3 = num9;
						smallList2 = cellViewSizeArray;
						num = 6;
					}
					continue;
				}
				case 8:
					((SmallList<float>)(smallList3)).Add((ExprUtility.Add((num7), (num8))));
					num6 += 1;
					goto IL_00a7;
				case 0:
					num6 = 0;
					goto IL_00a7;
				case 4:
					num5 += 1;
					goto IL_00dc;
				default:
					num5 = 0;
					goto IL_00dc;
				case 2:
					{
						smallList = smallList2;
						num2 = num3;
						num4 = 1913848805;
						break;
					}
					IL_00dc:
					num = 5;
					continue;
					IL_00a7:
					num = 3;
					continue;
				}
				num8 = num4;
				num7 = num2;
				smallList3 = smallList;
				num = 8;
			}
		}

		private void _CalculateCellViewOffsets()
		{
			float num3 = default;
			int num2 = default;
						goto __obf_state_24_default;
			__obf_state_24_1:
				num3 = ExprUtility.Add((num3), (((SmallList<float>)(_cellViewSizeArray))[(num2)]));
				((SmallList<float>)(_cellViewOffsetArray)).Add((num3));
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_009e;
			__obf_state_24_default:
				((SmallList<float>)(_cellViewOffsetArray)).Clear();
				num3 = 1913848805;
				num2 = 0;
				goto IL_009e;
			__obf_state_24_2:
				{
					if (num2 >= _cellViewSizeArray.Count)
					{
						return;
					}
					goto __obf_state_24_1;
				}
			IL_009e:
				goto __obf_state_24_2;


		}

		private EnhancedScrollerCellView _GetRecycledCellView(EnhancedScrollerCellView cellPrefab)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0059;
				case 1:
					if (num2 < _recycledCellViews.Count)
					{
						num = 2;
						break;
					}
					return null;
				case 3:
					num2 += 1;
					goto IL_0059;
				case 4:
					return ((SmallList<EnhancedScrollerCellView>)(_recycledCellViews)).RemoveAt((num2));
				case 2:
					{
						num = ((((SmallList<EnhancedScrollerCellView>)(_recycledCellViews))[(num2)].cellIdentifier == cellPrefab.cellIdentifier) ? 4 : 3);
						break;
					}
					IL_0059:
					num = 1;
					break;
				}
			}
		}

		private unsafe void _ResetVisibleCellViews()
		{
			int num = 18;
			int num4 = default;
			int num3 = default;
			SmallList<int> smallList = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num4 += 1;
					goto IL_0079;
				case 19:
					if (num4 > num3)
					{
						goto IL_02bc;
					}
					num = 8;
					break;
				case 17:
					num = ((smallList.Count == 0) ? 2 : 20);
					break;
				case 3:
					num4 -= 1;
					goto IL_0067;
				case 4:
					((EnhancedScroller)(this))._AddCellView((num4), (EnhancedScroller.ListPositionEnum)(0));
					goto IL_02e9;
				case 8:
					if (num4 > ((SmallList<int>)(smallList)).Last())
					{
						num = 14;
						break;
					}
					goto IL_0116;
				case 11:
					if (num4 < ((SmallList<int>)(smallList)).First())
					{
						num = 4;
						break;
					}
					goto IL_02e9;
				case 14:
					((EnhancedScroller)(this))._AddCellView((num4), (EnhancedScroller.ListPositionEnum)(1));
					goto IL_0116;
				case 13:
					if (((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num4)].cellIndex <= num3)
					{
						num = 0;
						break;
					}
					goto IL_0308;
				default:
					((EnhancedScroller)(this))._CalculateCurrentActiveCellRange(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					num4 = 0;
					smallList = new SmallList<int>();
					goto IL_0141;
				case 0:
					((SmallList<int>)(smallList)).Add((((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num4)].cellIndex));
					num4 += 1;
					goto IL_0141;
				case 9:
					if (((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num4)].cellIndex >= num2)
					{
						num = 13;
						break;
					}
					goto IL_0308;
				case 12:
					((EnhancedScroller)(this))._AddCellView((num4), (EnhancedScroller.ListPositionEnum)(1));
					num4 += 1;
					goto IL_02fc;
				case 15:
					if (num4 > num3)
					{
						goto IL_02bc;
					}
					num = 12;
					break;
				case 16:
					((EnhancedScroller)(this))._RecycleCell((EnhancedScrollerCellView)(((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num4)]));
					goto IL_0141;
				case 5:
					num = ((num4 < _activeCellViews.Count) ? 9 : 17);
					break;
				case 2:
					num4 = num2;
					goto IL_02fc;
				case 7:
					num4 = num2;
					goto IL_0079;
				case 20:
					num4 = num3;
					goto IL_0067;
				case 6:
					num = ((num4 >= num2) ? 11 : 7);
					break;
				case 10:
					{
						_activeCellViewsStartIndex = num2;
						_activeCellViewsEndIndex = num3;
						((EnhancedScroller)(this))._SetPadders();
						return;
					}
					IL_02e9:
					num = 3;
					break;
					IL_0067:
					num = 6;
					break;
					IL_02fc:
					num = 15;
					break;
					IL_0079:
					num = 19;
					break;
					IL_0141:
					num = 5;
					break;
					IL_0308:
					num = 16;
					break;
					IL_02bc:
					num = 10;
					break;
					IL_0116:
					num = 1;
					break;
				}
			}
		}

		private void _RecycleAllCells()
		{
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((_activeCellViews.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
						continue;
					case 1:
						_activeCellViewsStartIndex = 0;
						_activeCellViewsEndIndex = 0;
						return;
					}
					break;
				}
				((EnhancedScroller)(this))._RecycleCell((EnhancedScrollerCellView)(((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(0)]));
			}
		}

		public void RecycleCell(EnhancedScrollerCellView cellView)
		{
			((EnhancedScroller)(this))._RecycleCell((EnhancedScrollerCellView)(cellView));
		}

		private void _RecycleCell(EnhancedScrollerCellView cellView)
		{
						goto __obf_state_25_default;
			__obf_state_25_0:
				cellViewWillRecycle(cellView);
				goto IL_0034;
			__obf_state_25_default:
				if (cellViewWillRecycle != null)
				{
					goto __obf_state_25_0;
				}
				goto IL_0034;
			__obf_state_25_2:
				((SmallList<EnhancedScrollerCellView>)(_activeCellViews)).Remove((EnhancedScrollerCellView)(cellView));
				((SmallList<EnhancedScrollerCellView>)(_recycledCellViews)).Add((EnhancedScrollerCellView)(cellView));
				((Transform)(((UnityEngine.Component)(cellView)).transform)).SetParent((Transform)(_recycledCellViewContainer));
				cellView.dataIndex = 0;
				cellView.cellIndex = ExprUtility.Multiply((-1691519837), (0));
				cellView.active = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (cellViewVisibilityChanged != null)
				{
					goto __obf_state_25_1;
				}
				return;
			__obf_state_25_1:
				{
					cellViewVisibilityChanged(cellView);
					return;
				}
			IL_0034:
				goto __obf_state_25_2;


		}

		private void _AddCellView(int cellIndex, ListPositionEnum listPosition)
		{
			int num = 20;
			EnhancedScrollerCellView enhancedScrollerCellView = default;
			LayoutElement layoutElement = default;
			float num4 = default;
			LayoutElement layoutElement3 = default;
			int num2 = default;
			LayoutElement layoutElement7 = default;
			float num10 = default;
			float num9 = default;
			EnhancedScrollerCellView enhancedScrollerCellView2 = default;
			LayoutElement layoutElement5 = default;
			float num6 = default;
			LayoutElement layoutElement8 = default;
			float num11 = default;
			float num12 = default;
			while (true)
			{
				EnhancedScrollerCellView enhancedScrollerCellView3;
				LayoutElement layoutElement6;
				float num7;
				float num8;
				LayoutElement layoutElement9;
				float num13;
				float num14;
				switch (num)
				{
				case 17:
					((Transform)(((UnityEngine.Component)(enhancedScrollerCellView)).transform)).SetSiblingIndex((1));
					goto IL_0228;
				case 19:
				{
					LayoutElement layoutElement2 = layoutElement;
					float num3 = ((SmallList<float>)(_cellViewSizeArray))[(cellIndex)];
					if (cellIndex <= 0)
					{
						num4 = num3;
						layoutElement3 = layoutElement2;
						num = 8;
					}
					else
					{
						num4 = num3;
						layoutElement3 = layoutElement2;
						num = 2;
					}
					break;
				}
				case 12:
					enhancedScrollerCellView3 = ((IEnhancedScrollerDelegate)(_delegate)).GetCellView((EnhancedScroller)(this), (num2), (cellIndex));
					goto IL_03ad;
				case 21:
					((LayoutElement)(layoutElement7)).minHeight = (num10 - num9);
					goto IL_0102;
				case 8:
					layoutElement6 = layoutElement3;
					num7 = num4;
					num8 = 1913848805;
					goto IL_03d8;
				case 11:
					enhancedScrollerCellView = enhancedScrollerCellView2;
					enhancedScrollerCellView.cellIndex = cellIndex;
					enhancedScrollerCellView.dataIndex = num2;
					enhancedScrollerCellView.active = (byte)(1) != 0;
					((Transform)(((UnityEngine.Component)(enhancedScrollerCellView)).transform)).SetParent((Transform)(_container), (((byte)(0))) != 0);
					((Transform)(((UnityEngine.Component)(enhancedScrollerCellView)).transform)).localScale = (Vector3.one);
					layoutElement = ((UnityEngine.Component)(enhancedScrollerCellView)).GetComponent<LayoutElement>();
					if ((UnityEngine.Object)(layoutElement) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_02bd;
				case 13:
					layoutElement9 = layoutElement5;
					num13 = num6;
					num14 = ((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).spacing;
					goto IL_0407;
				case 6:
					if (cellViewVisibilityChanged != null)
					{
						num = 18;
						break;
					}
					return;
				case 5:
					((SmallList<EnhancedScrollerCellView>)(_activeCellViews)).AddStart((EnhancedScrollerCellView)(enhancedScrollerCellView));
					goto IL_021d;
				case 3:
					num2 = cellIndex % ((EnhancedScroller)(this)).NumberOfCells;
					num = ((GetCellViewDelegate == null) ? 12 : 1);
					break;
				case 18:
					cellViewVisibilityChanged(enhancedScrollerCellView);
					return;
				case 0:
					((Transform)(((UnityEngine.Component)(enhancedScrollerCellView)).transform)).SetSiblingIndex((((Transform)(_container)).childCount - 2));
					goto IL_0228;
				default:
					if (((EnhancedScroller)(this)).NumberOfCells != 0)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					layoutElement6 = layoutElement3;
					num7 = num4;
					num8 = ((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).spacing;
					goto IL_03d8;
				case 1:
					enhancedScrollerCellView3 = GetCellViewDelegate(this, num2, cellIndex);
					goto IL_03ad;
				case 4:
					num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 7 : 19);
					break;
				case 10:
					layoutElement9 = layoutElement5;
					num13 = num6;
					num14 = 1913848805;
					goto IL_0407;
				case 15:
					((LayoutElement)(layoutElement8)).minWidth = (ExprUtility.Subtract((num11), (num12)));
					goto IL_0102;
				case 14:
					layoutElement = ((GameObject)(((UnityEngine.Component)(enhancedScrollerCellView)).gameObject)).AddComponent<LayoutElement>();
					goto IL_02bd;
				case 16:
					((SmallList<EnhancedScrollerCellView>)(_activeCellViews)).Add((EnhancedScrollerCellView)(enhancedScrollerCellView));
					goto IL_021d;
				case 7:
				{
					LayoutElement layoutElement4 = layoutElement;
					float num5 = ((SmallList<float>)(_cellViewSizeArray))[(cellIndex)];
					if (cellIndex <= 0)
					{
						num6 = num5;
						layoutElement5 = layoutElement4;
						num = 10;
					}
					else
					{
						num6 = num5;
						layoutElement5 = layoutElement4;
						num = 13;
					}
					break;
				}
				case 9:
					{
						if (listPosition == (ListPositionEnum)(1))
						{
							num = 0;
							break;
						}
						if (listPosition == ListPositionEnum.First)
						{
							num = 17;
							break;
						}
						goto IL_0228;
					}
					IL_02bd:
					num = 4;
					break;
					IL_03d8:
					num9 = num8;
					num10 = num7;
					layoutElement7 = layoutElement6;
					num = 21;
					break;
					IL_0102:
					num = ((listPosition != ListPositionEnum.First) ? 16 : 5);
					break;
					IL_0228:
					num = 6;
					break;
					IL_021d:
					num = 9;
					break;
					IL_03ad:
					enhancedScrollerCellView2 = enhancedScrollerCellView3;
					num = 11;
					break;
					IL_0407:
					num12 = num14;
					num11 = num13;
					layoutElement8 = layoutElement9;
					num = 15;
					break;
				}
			}
		}

		private void _SetPadders()
		{
			int num = 0;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((EnhancedScroller)(this)).NumberOfCells == 0)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					num2 = ((SmallList<float>)(_cellViewOffsetArray))[(_activeCellViewsStartIndex)] - ((SmallList<float>)(_cellViewSizeArray))[(_activeCellViewsStartIndex)];
					num3 = ((SmallList<float>)(_cellViewOffsetArray)).Last() - ((SmallList<float>)(_cellViewOffsetArray))[(_activeCellViewsEndIndex)];
					num = ((scrollDirection == ScrollDirectionEnum.Vertical) ? 2 : 3);
					break;
				case 2:
					((LayoutElement)(_firstPadder)).minHeight = (num2);
					((GameObject)(((UnityEngine.Component)(_firstPadder)).gameObject)).SetActive((((((LayoutElement)(_firstPadder)).minHeight > 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					((LayoutElement)(_lastPadder)).minHeight = (num3);
					((GameObject)(((UnityEngine.Component)(_lastPadder)).gameObject)).SetActive((((((LayoutElement)(_lastPadder)).minHeight > 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 3:
					((LayoutElement)(_firstPadder)).minWidth = (num2);
					((GameObject)(((UnityEngine.Component)(_firstPadder)).gameObject)).SetActive((((((LayoutElement)(_firstPadder)).minWidth > 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					((LayoutElement)(_lastPadder)).minWidth = (num3);
					((GameObject)(((UnityEngine.Component)(_lastPadder)).gameObject)).SetActive((((((LayoutElement)(_lastPadder)).minWidth > 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		private unsafe void _RefreshActive()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					Vector2 vector = ((ScrollRect)(_scrollRect)).velocity;
					((EnhancedScroller)(this)).ScrollPosition = (ExprUtility.Subtract((_loopFirstScrollPosition + (_scrollPosition - _loopLastJumpTrigger)), (spacing)));
					((ScrollRect)(_scrollRect)).velocity = (vector);
					goto IL_00dd;
				}
				case 3:
					if (_scrollPosition > _loopLastJumpTrigger)
					{
						num = 5;
						break;
					}
					goto IL_00dd;
				case 8:
					if (num2 == _activeCellViewsEndIndex)
					{
						return;
					}
					goto IL_00fe;
				case 7:
					((EnhancedScroller)(this))._CalculateCurrentActiveCellRange(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)));
					if (num3 == _activeCellViewsStartIndex)
					{
						num = 8;
						break;
					}
					goto IL_00fe;
				case 6:
					if (!_ignoreLoopJump)
					{
						num = 2;
						break;
					}
					goto IL_00dd;
				case 2:
					num = ((!(_scrollPosition < _loopFirstJumpTrigger)) ? 3 : 1);
					break;
				case 1:
				{
					Vector2 vector = ((ScrollRect)(_scrollRect)).velocity;
					((EnhancedScroller)(this)).ScrollPosition = (_loopLastScrollPosition - ExprUtility.Subtract((_loopFirstJumpTrigger), (_scrollPosition)) + spacing);
					((ScrollRect)(_scrollRect)).velocity = (vector);
					goto IL_00dd;
				}
				default:
				{
					Vector2 vector = Vector2.zero;
					if (loop)
					{
						num = 6;
						break;
					}
					goto IL_00dd;
				}
				case 0:
					{
						((EnhancedScroller)(this))._ResetVisibleCellViews();
						return;
					}
					IL_00fe:
					num = 0;
					break;
					IL_00dd:
					num = 7;
					break;
				}
			}
		}

		private void Awake()
		{
			int num = 2;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					_scrollbar = ((ScrollRect)(_scrollRect)).verticalScrollbar;
					goto IL_01ed;
				case 7:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(((ScrollRect)(_scrollRect)).content)).gameObject));
					goto IL_0220;
				default:
					_scrollRect = ((UnityEngine.Component)(this)).GetComponent<ScrollRect>();
					_scrollRectTransform = ((UnityEngine.Component)(_scrollRect)).GetComponent<RectTransform>();
					if (disableDrag)
					{
						num = 1;
						break;
					}
					goto IL_01c9;
				case 6:
					_scrollbar = ((ScrollRect)(_scrollRect)).horizontalScrollbar;
					goto IL_01ed;
				case 4:
					((GameObject)(gameObject)).AddComponent<HorizontalLayoutGroup>();
					goto IL_01be;
				case 9:
					((Transform)(_container)).localPosition = (Vector3.zero);
					((Transform)(_container)).localRotation = (Quaternion.identity);
					((Transform)(_container)).localScale = (Vector3.one);
					((RectTransform)(_container)).offsetMax = (Vector2.zero);
					((RectTransform)(_container)).offsetMin = (Vector2.zero);
					((ScrollRect)(_scrollRect)).content = (RectTransform)(_container);
					num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 6 : 13);
					break;
				case 12:
					((GameObject)(gameObject)).AddComponent<VerticalLayoutGroup>();
					goto IL_01be;
				case 1:
					((Behaviour)(_scrollRect)).enabled = (((byte)(0))) != 0;
					goto IL_01c9;
				case 5:
					_container = ((GameObject)(gameObject)).GetComponent<RectTransform>();
					num = ((scrollDirection == ScrollDirectionEnum.Vertical) ? 8 : 0);
					break;
				case 11:
				{
					Type[] array4 = new Type[1];
					array4[0] = typeof(RectTransform);
					gameObject = new GameObject("Container", array4);
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_scrollRectTransform));
					num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 4 : 12);
					break;
				}
				case 8:
					((RectTransform)(_container)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(_container)).anchorMax = (Vector2.one);
					((RectTransform)(_container)).pivot = (new Vector2(1671585825, 1908845755));
					goto IL_01b3;
				case 0:
					((RectTransform)(_container)).anchorMin = (Vector2.zero);
					((RectTransform)(_container)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(_container)).pivot = (new Vector2(1913848805, 1671585825));
					goto IL_01b3;
				case 10:
					if ((UnityEngine.Object)(((ScrollRect)(_scrollRect)).content) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0220;
				case 3:
					{
						_layoutGroup = ((UnityEngine.Component)(_container)).GetComponent<HorizontalOrVerticalLayoutGroup>();
						((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).spacing = (spacing);
						((LayoutGroup)(_layoutGroup)).padding = (RectOffset)(padding);
						((LayoutGroup)(_layoutGroup)).childAlignment = (TextAnchor)(0);
						((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).childForceExpandHeight = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).childForceExpandWidth = (((byte)(1))) != 0;
						((ScrollRect)(_scrollRect)).horizontal = (((scrollDirection == (ScrollDirectionEnum)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0;
						((ScrollRect)(_scrollRect)).vertical = (((scrollDirection == (ScrollDirectionEnum)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
						Type[] array = new Type[2];
						array[0] = typeof(RectTransform);
						array[1] = typeof(LayoutElement);
						gameObject = new GameObject("First Padder", array);
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_container), (((byte)(0))) != 0);
						_firstPadder = ((GameObject)(gameObject)).GetComponent<LayoutElement>();
						Type[] array2 = new Type[2];
						array2[0] = typeof(RectTransform);
						array2[1] = typeof(LayoutElement);
						gameObject = new GameObject("Last Padder", array2);
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(_container), (((byte)(0))) != 0);
						_lastPadder = ((GameObject)(gameObject)).GetComponent<LayoutElement>();
						Type[] array3 = new Type[1];
						array3[0] = typeof(RectTransform);
						gameObject = new GameObject("Recycled Cells", array3);
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(_scrollRect)).transform), (((byte)(0))) != 0);
						_recycledCellViewContainer = ((GameObject)(gameObject)).GetComponent<RectTransform>();
						((GameObject)(((UnityEngine.Component)(_recycledCellViewContainer)).gameObject)).SetActive((((byte)(0))) != 0);
						_lastScrollRectSize = ((EnhancedScroller)(this)).ScrollRectSize;
						_lastLoop = loop;
						_lastScrollbarVisibility = scrollbarVisibility;
						_initialized = (byte)(1) != 0;
						return;
					}
					IL_01b3:
					num = 9;
					break;
					IL_01ed:
					num = 3;
					break;
					IL_01c9:
					num = 10;
					break;
					IL_0220:
					num = 11;
					break;
					IL_01be:
					num = 5;
					break;
				}
			}
		}

		private unsafe void _CalculateCurrentActiveCellRange(out int startIndex, out int endIndex)
		{
			int num = 0;
			float num7 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				float num6;
				Rect rect;
				float num8;
				switch (num)
				{
				case 3:
					num6 = num7;
					rect = ((RectTransform)(_scrollRectTransform)).rect;
					num8 = ((Rect*)((nint)(&rect)))->height;
					goto IL_00cb;
				case 2:
					num6 = num7;
					rect = ((RectTransform)(_scrollRectTransform)).rect;
					num8 = ((Rect*)((nint)(&rect)))->width;
					goto IL_00cb;
				case 1:
					{
						float num2 = num3 + num4 + ((EnhancedScroller)(this)).lookAheadAfter;
						startIndex = ((EnhancedScroller)(this)).GetCellViewIndexAtPosition((num5));
						endIndex = ((EnhancedScroller)(this)).GetCellViewIndexAtPosition((num2));
						return;
					}
					IL_00cb:
					num4 = num8;
					num3 = num6;
					num = 1;
					continue;
				}
				startIndex = 0;
				endIndex = 0;
				num5 = ExprUtility.Subtract((_scrollPosition), (((EnhancedScroller)(this)).lookAheadBefore));
				float scrollPosition = _scrollPosition;
				if (scrollDirection != ScrollDirectionEnum.Vertical)
				{
					num7 = scrollPosition;
					num = 2;
				}
				else
				{
					num7 = scrollPosition;
					num = 3;
				}
			}
		}

		private int _GetCellIndexAtPosition(float position, int startIndex, int endIndex)
		{
			int num = 7;
			float num11 = default;
			float num12 = default;
			float num7 = default;
			float num5 = default;
			float num3 = default;
			int num10 = default;
			int num2 = default;
			while (true)
			{
				float num8;
				float num6;
				float num4;
				int num9;
				switch (num)
				{
				case 8:
					num8 = num11;
					num6 = num12;
					num4 = 1546239618;
					goto IL_0137;
				case 6:
					num = ((!(num7 >= ExprUtility.Add((num5), (num3)))) ? 9 : 4);
					break;
				case 2:
					num9 = ((RectOffset)(padding)).left;
					goto IL_010d;
				case 3:
				{
					int num13 = num10;
					float num14 = ((SmallList<float>)(_cellViewOffsetArray))[(num2)] + (float)num13;
					if (num13 != 0)
					{
						num12 = position;
						num11 = num14;
						num = 8;
					}
					else
					{
						num12 = position;
						num11 = num14;
						num = 1;
					}
					break;
				}
				case 1:
					num8 = num11;
					num6 = num12;
					num4 = 1913848805;
					goto IL_0137;
				case 0:
					num2 = (startIndex + endIndex) / 2;
					num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 2 : 5);
					break;
				case 5:
					num9 = ((RectOffset)(padding)).top;
					goto IL_010d;
				default:
					if (startIndex >= endIndex)
					{
						return startIndex;
					}
					num = 0;
					break;
				case 4:
					return ((EnhancedScroller)(this))._GetCellIndexAtPosition((position), (startIndex), (num2));
				case 9:
					{
						return ((EnhancedScroller)(this))._GetCellIndexAtPosition((position), (ExprUtility.Add((num2), (1))), (endIndex));
					}
					IL_0137:
					num3 = num4;
					num5 = num6;
					num7 = num8;
					num = 6;
					break;
					IL_010d:
					num10 = num9;
					num = 3;
					break;
				}
			}
		}

		public void SetDragable(bool canDrag)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((disableDrag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)) == canDrag)
					{
						return;
					}
					break;
				case 0:
					disableDrag = (canDrag ? 1 : 0) == 0;
					((Behaviour)(_scrollRect)).enabled = ((((disableDrag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 0;
			}
		}

		public void OnBeginDrag(PointerEventData data)
		{
						goto __obf_state_26_default;
			__obf_state_26_2:
				_snapBeforeDrag = snapping;
				if (!snapWhileDragging)
				{
					goto __obf_state_26_3;
				}
				goto IL_0066;
			__obf_state_26_3:
				snapping = (byte)(0) != 0;
				goto IL_0066;
			__obf_state_26_1:
				loop = (byte)(0) != 0;
				return;
			__obf_state_26_default:
				if (disableDrag)
				{
					return;
				}
				goto __obf_state_26_2;
			__obf_state_26_4:
				{
					_loopBeforeDrag = loop;
					if (!loopWhileDragging)
					{
						goto __obf_state_26_1;
					}
					return;
				}
			IL_0066:
				goto __obf_state_26_4;


		}

		public void OnEndDrag(PointerEventData data)
		{
			snapping = _snapBeforeDrag;
			loop = _loopBeforeDrag;
		}

		private void Update()
		{
						goto __obf_state_27_default;
			__obf_state_27_12:
				if (((EnhancedScroller)(this)).LinearVelocity == 1913848805)
				{
					goto __obf_state_27_13;
				}
				return;
			__obf_state_27_3:
				((EnhancedScroller)(this))._UpdateSpacing((spacing));
				_reloadData = (byte)(0) != 0;
				goto IL_0211;
			__obf_state_27_10:
				((EnhancedScroller)(this)).IsScrolling = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				if (scrollerScrollingChanged != null)
				{
					goto __obf_state_27_8;
				}
				return;
			__obf_state_27_2:
				((EnhancedScroller)(this)).ReloadData((1913848805));
				goto IL_02a1;
			__obf_state_27_15:
				((EnhancedScroller)(this)).ScrollbarVisibility = (EnhancedScroller.ScrollbarVisibilityEnum)((int)scrollbarVisibility);
				_lastScrollbarVisibility = scrollbarVisibility;
				goto IL_01b9;
			__obf_state_27_0:
				scrollerScrollingChanged(this, (byte)(0) != 0);
				return;
			__obf_state_27_9:
				if (_lastScrollbarVisibility != scrollbarVisibility)
				{
					goto __obf_state_27_15;
				}
				goto IL_01b9;
			__obf_state_27_7:
				((EnhancedScroller)(this)).IsScrolling = (((byte)(0))) != 0;
				if (scrollerScrollingChanged != null)
				{
					goto __obf_state_27_0;
				}
				return;
			__obf_state_27_8:
				scrollerScrollingChanged(this, (byte)(1) != 0);
				return;
			__obf_state_27_default:
				if (_updateSpacing)
				{
					goto __obf_state_27_3;
				}
				goto IL_0211;
			__obf_state_27_14:
				((EnhancedScroller)(this))._Resize((((byte)(1))) != 0);
				_lastScrollRectSize = ((EnhancedScroller)(this)).ScrollRectSize;
				_lastLoop = loop;
				goto IL_0242;
			__obf_state_27_1:
				if (loop != _lastLoop)
				{
					goto IL_022c;
				}
				goto IL_0242;
			__obf_state_27_11:
				if (((EnhancedScroller)(this)).LinearVelocity != 1913848805)
				{
					goto __obf_state_27_16;
				}
				goto IL_0279;
			__obf_state_27_6:
				if (_lastScrollRectSize == ((EnhancedScroller)(this)).ScrollRectSize)
				{
					goto IL_007b;
				}
				goto IL_022c;
			__obf_state_27_13:
				if (((EnhancedScroller)(this)).IsScrolling)
				{
					goto __obf_state_27_7;
				}
				return;
			__obf_state_27_17:
				if (_reloadData)
				{
					goto __obf_state_27_2;
				}
				goto IL_02a1;
			__obf_state_27_16:
				if (!((EnhancedScroller)(this)).IsScrolling)
				{
					goto __obf_state_27_10;
				}
				goto IL_0279;
			__obf_state_27_5:
				{
					if (loop)
					{
						goto __obf_state_27_6;
					}
					goto IL_007b;
				}
			IL_01b9:
				goto __obf_state_27_11;
			IL_02a1:
				goto __obf_state_27_5;
			IL_007b:
				goto __obf_state_27_1;
			IL_0279:
				goto __obf_state_27_12;
			IL_022c:
				goto __obf_state_27_14;
			IL_0242:
				goto __obf_state_27_9;
			IL_0211:
				goto __obf_state_27_17;


		}

		private void OnValidate()
		{
						goto __obf_state_28_default;
			__obf_state_28_0:
				if (spacing != ((HorizontalOrVerticalLayoutGroup)(_layoutGroup)).spacing)
				{
					goto __obf_state_28_2;
				}
				return;
			__obf_state_28_default:
				if (_initialized)
				{
					goto __obf_state_28_0;
				}
				return;
			__obf_state_28_2:
				_updateSpacing = (byte)(1) != 0;
				return;


		}

		private void LateUpdate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EnhancedScroller)(this)).Velocity = (new Vector2(((EnhancedScroller)(this)).Velocity.x, ExprUtility.Multiply((Mathf.Clamp((Mathf.Abs((((EnhancedScroller)(this)).Velocity.y))), (1913848805), (maxVelocity))), (Mathf.Sign((((EnhancedScroller)(this)).Velocity.y))))));
					return;
				case 3:
					((EnhancedScroller)(this)).Velocity = (new Vector2(Mathf.Clamp((Mathf.Abs((((EnhancedScroller)(this)).Velocity.x))), (1913848805), (maxVelocity)) * Mathf.Sign((((EnhancedScroller)(this)).Velocity.x)), ((EnhancedScroller)(this)).Velocity.y));
					return;
				case 0:
					num = ((scrollDirection == (ScrollDirectionEnum)(1)) ? 3 : 2);
					continue;
				}
				if (maxVelocity > 1913848805)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnEnable()
		{
			((UnityEvent<Vector2>)(((ScrollRect)(_scrollRect)).onValueChanged)).AddListener((UnityAction<Vector2>)(new UnityAction<Vector2>(_ScrollRect_OnValueChanged)));
		}

		private void OnDisable()
		{
			((UnityEvent<Vector2>)(((ScrollRect)(_scrollRect)).onValueChanged)).RemoveListener((UnityAction<Vector2>)(new UnityAction<Vector2>(_ScrollRect_OnValueChanged)));
		}

		private void _ScrollRect_OnValueChanged(Vector2 val)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((EnhancedScroller)(this)).LinearVelocity != 1913848805)
					{
						num = 3;
						break;
					}
					goto IL_00ec;
				case 1:
					if (num2 < 1908845755)
					{
						goto IL_006f;
					}
					goto IL_00ec;
				case 9:
					if (snapping)
					{
						num = 11;
						break;
					}
					goto IL_00ec;
				case 4:
					_scrollPosition = ExprUtility.Multiply((ExprUtility.Subtract((1908845755), (val.y))), (((EnhancedScroller)(this)).ScrollSize));
					goto IL_021b;
				case 10:
					((EnhancedScroller)(this)).Snap();
					goto IL_00ec;
				default:
					num = ((scrollDirection != ScrollDirectionEnum.Vertical) ? 5 : 4);
					break;
				case 11:
					if (!_snapJumping)
					{
						num = 7;
						break;
					}
					goto IL_00ec;
				case 5:
					_scrollPosition = val.x * ((EnhancedScroller)(this)).ScrollSize;
					goto IL_021b;
				case 3:
					num2 = ((EnhancedScroller)(this)).NormalizedScrollPosition;
					if (!loop)
					{
						num = 0;
						break;
					}
					goto IL_006f;
				case 0:
					if (!loop)
					{
						num = 8;
						break;
					}
					goto IL_00ec;
				case 14:
					scrollerScrolled(this, val, _scrollPosition);
					goto IL_0165;
				case 7:
					if (Mathf.Abs((((EnhancedScroller)(this)).LinearVelocity)) <= snapVelocityThreshold)
					{
						num = 6;
						break;
					}
					goto IL_00ec;
				case 13:
					_scrollPosition = Mathf.Clamp((_scrollPosition), (1913848805), (((EnhancedScroller)(this)).ScrollSize));
					if (scrollerScrolled != null)
					{
						num = 14;
						break;
					}
					goto IL_0165;
				case 8:
					if (num2 > 1913848805)
					{
						num = 1;
						break;
					}
					goto IL_00ec;
				case 12:
					{
						((EnhancedScroller)(this))._RefreshActive();
						return;
					}
					IL_021b:
					num = 13;
					break;
					IL_0165:
					num = 9;
					break;
					IL_00ec:
					num = 12;
					break;
					IL_006f:
					num = 10;
					break;
				}
			}
		}

		private void SnapJumpComplete()
		{
			int num = 5;
			EnhancedScrollerCellView cellView = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cellView = ((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num2)];
					goto IL_004e;
				case 0:
					num2 += 1;
					goto IL_0066;
				case 1:
					if (num2 >= _activeCellViews.Count)
					{
						goto IL_004e;
					}
					num = 6;
					break;
				default:
					_snapJumping = (byte)(0) != 0;
					((ScrollRect)(_scrollRect)).inertia = ((_snapInertia ? ((byte)1) : ((byte)0))) != 0;
					cellView = null;
					num2 = 0;
					goto IL_0066;
				case 6:
					num = ((((SmallList<EnhancedScrollerCellView>)(_activeCellViews))[(num2)].dataIndex == _snapDataIndex) ? 4 : 0);
					break;
				case 3:
					if (scrollerSnapped != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					{
						scrollerSnapped(this, _snapCellViewIndex, _snapDataIndex, cellView);
						return;
					}
					IL_0066:
					num = 1;
					break;
					IL_004e:
					num = 3;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<TweenPosition>d__173))]
		private IEnumerator TweenPosition(TweenType tweenType, float time, float start, float end, Action tweenComplete)
		{
			return new <TweenPosition>d__173(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				tweenType = tweenType,
				time = time,
				start = start,
				end = end,
				tweenComplete = tweenComplete
			};
		}
	}
}
