namespace VGame.YIUI.GMEntry
{
	[RequireComponent(typeof(Button), typeof(RectTransform), typeof(Graphic))]
	public class GMFloatButtonRight : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		[CompilerGenerated]
		private sealed class <StickToEdgeCoroutine>d__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public GMFloatButtonRight <>4__this;

			private Vector2 <targetAnchoredPos>5__2;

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
			public <StickToEdgeCoroutine>d__24(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private unsafe bool MoveNext()
			{
				int num = 3;
				GMFloatButtonRight gMFloatButtonRight = default;
				int num2 = default;
				Vector2 vector = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						((RectTransform)(gMFloatButtonRight._rectTrans)).anchoredPosition = (Vector2.Lerp((((RectTransform)(gMFloatButtonRight._rectTrans)).anchoredPosition), (<targetAnchoredPos>5__2), (gMFloatButtonRight.stickSmoothSpeed * Time.deltaTime)));
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 7:
						<>1__state = -1;
						goto IL_023b;
					case 8:
						return (byte)(0) != 0;
					default:
						num2 = <>1__state;
						gMFloatButtonRight = <>4__this;
						num = ((num2 == 0) ? 4 : 0);
						break;
					case 0:
						num = ((num2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 7);
						break;
					case 1:
						<targetAnchoredPos>5__2 = new Vector2(vector.x, ((GMFloatButtonRight)(gMFloatButtonRight)).LocalPosToTopAnchorY((vector.y)));
						goto IL_023b;
					case 4:
					{
						<>1__state = -1;
						float x = ((RectTransform)(gMFloatButtonRight._rectTrans)).anchoredPosition.x;
						float y = ((GMFloatButtonRight)(gMFloatButtonRight)).TopAnchorToLocalPosY((((RectTransform)(gMFloatButtonRight._rectTrans)).anchoredPosition.y));
						vector = new Vector2(x, y);
						if (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref gMFloatButtonRight._safeArea)))->yMax - gMFloatButtonRight._halfBtnSize.y - vector.y < gMFloatButtonRight.stickThreshold)
						{
							num = 2;
							break;
						}
						goto IL_010b;
					}
					case 2:
						vector.y = ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref gMFloatButtonRight._safeArea)))->yMax - gMFloatButtonRight._halfBtnSize.y;
						goto IL_010b;
					case 9:
						num = ((Vector2.Distance((((RectTransform)(gMFloatButtonRight._rectTrans)).anchoredPosition), (<targetAnchoredPos>5__2)) > -1719887780) ? 6 : 5);
						break;
					case 5:
						{
							((RectTransform)(gMFloatButtonRight._rectTrans)).anchoredPosition = (<targetAnchoredPos>5__2);
							return (byte)(0) != 0;
						}
						IL_023b:
						num = 9;
						break;
						IL_010b:
						num = 1;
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

		[Header("拖动配置")]
		public bool canDrag = (byte)(1) != 0;

		public float stickThreshold = 1228675885;

		public float stickSmoothSpeed = -21897952;

		[Header("动画配置")]
		public Vector3 dragScale = new Vector3(-1032117084, -1032117084, 1908845755);

		[Header("触摸适配")]
		public float touchExpandRadius = -649406715;

		[SerializeField]
		private Canvas _canvas;

		private RectTransform _canvasRectTrans;

		private RectTransform _rectTrans;

		private Button _btn;

		public bool IsDragging;

		private Vector2 _offset;

		private Vector2 _halfBtnSize;

		private Vector2 _dragStartPos;

		private const float _dragJudgeThreshold = 5f;

		private float centerTopLeftPad = 1847522377;

		private Rect _safeArea;

		private float _canvasWidth;

		private float _canvasHeight;

		private unsafe void Awake()
		{
			int num = 0;
			Graphic graphic = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogError(("[GMFloatButtonRight] 未找到 Canvas，请确保按钮在 Canvas 下或在 Inspector 中赋值 _canvas"));
					return;
				default:
					_rectTrans = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
					_btn = ((UnityEngine.Component)(this)).GetComponent<Button>();
					graphic = ((UnityEngine.Component)(this)).GetComponent<Graphic>();
					if ((UnityEngine.Object)(_canvas) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_004f;
				case 3:
					num = ((!(UnityEngine.Object)(_canvas) == (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 4:
					_canvas = ((UnityEngine.Component)(this)).GetComponentInParent<Canvas>();
					goto IL_004f;
				case 1:
					{
						_canvasRectTrans = ((UnityEngine.Component)(_canvas)).GetComponent<RectTransform>();
						Rect rect = ((RectTransform)(_canvasRectTrans)).rect;
						_canvasWidth = ((Rect*)((nint)(&rect)))->width;
						rect = ((RectTransform)(_canvasRectTrans)).rect;
						_canvasHeight = ((Rect*)((nint)(&rect)))->height;
						_safeArea = ResolutionConvertTool.RealToDesignRect((Canvas)(_canvas), (Screen.safeArea));
						((Selectable)(_btn)).transition = (Selectable.Transition)(0);
						((Selectable)(_btn)).interactable = (((byte)(1))) != 0;
						((Graphic)(graphic)).raycastTarget = (((byte)(1))) != 0;
						_halfBtnSize = (((RectTransform)(_rectTrans)).sizeDelta) / (-1492999995);
						float x = _canvasWidth / -1492999995 - centerTopLeftPad;
						float y = ((GMFloatButtonRight)(this)).LocalPosToTopAnchorY((ExprUtility.Subtract((((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _safeArea)))->yMax), (_halfBtnSize.y))));
						((RectTransform)(_rectTrans)).anchoredPosition = (new Vector2(x, y));
						return;
					}
					IL_004f:
					num = 3;
					break;
				}
			}
		}

		private float LocalPosToTopAnchorY(float localY)
		{
			return localY - _canvasHeight;
		}

		private float TopAnchorToLocalPosY(float anchoredY)
		{
			return anchoredY + _canvasHeight;
		}

		public unsafe void OnBeginDrag(PointerEventData eventData)
		{
			Vector2 vector = default;
						goto __obf_state_583_default;
			__obf_state_583_3:
				if ((UnityEngine.Object)(_canvasRectTrans) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_583_2;
			__obf_state_583_4:
				{
					float x = ((RectTransform)(_rectTrans)).anchoredPosition.x;
					float num2 = ((GMFloatButtonRight)(this)).TopAnchorToLocalPosY((((RectTransform)(_rectTrans)).anchoredPosition.y));
					_offset = new Vector2(ExprUtility.Subtract((x), (vector.x)), num2 - vector.y);
					goto IL_0040;
				}
			__obf_state_583_2:
				((MonoBehaviour)(this)).StopAllCoroutines();
				IsDragging = (byte)(1) != 0;
				_dragStartPos = ((PointerEventData)(eventData)).position;
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(_canvasRectTrans), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
				{
					goto __obf_state_583_4;
				}
				goto IL_0040;
			__obf_state_583_default:
				if (!canDrag)
				{
					return;
				}
				goto __obf_state_583_3;
			__obf_state_583_1:
				{
					((Transform)(_rectTrans)).localScale = (dragScale);
					UnityEngine.Debug.Log(("[GMFloatButtonRight] Begin drag"));
					return;
				}
			IL_0040:
				goto __obf_state_583_1;


		}

		public unsafe void OnDrag(PointerEventData eventData)
		{
			Vector2 vector = default;
						goto __obf_state_584_default;
			__obf_state_584_0:
				{
					float num2 = vector.x + _offset.x;
					float num3 = ExprUtility.Add((vector.y), (_offset.y));
					float num4 = Mathf.Clamp((num2), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _safeArea)))->xMin + _halfBtnSize.x), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _safeArea)))->xMax - _halfBtnSize.x));
					num3 = Mathf.Clamp((num3), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _safeArea)))->yMin + _halfBtnSize.y), (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _safeArea)))->yMax - _halfBtnSize.y));
					float x = num4;
					float y = ((GMFloatButtonRight)(this)).LocalPosToTopAnchorY((num3));
					((RectTransform)(_rectTrans)).anchoredPosition = (new Vector2(x, y));
					return;
				}
			__obf_state_584_default:
				if (!canDrag)
				{
					return;
				}
				goto __obf_state_584_3;
			__obf_state_584_2:
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(_canvasRectTrans), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
				{
					goto __obf_state_584_0;
				}
				return;
			__obf_state_584_4:
				if ((UnityEngine.Object)(_canvasRectTrans) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_584_2;
			__obf_state_584_3:
				if (!IsDragging)
				{
					return;
				}
				goto __obf_state_584_4;


		}

		public void OnEndDrag(PointerEventData eventData)
		{
						goto __obf_state_585_default;
			__obf_state_585_0:
				((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((GMFloatButtonRight)(this)).StickToEdgeCoroutine()));
				goto IL_0052;
			__obf_state_585_default:
				if (!IsDragging)
				{
					return;
				}
				goto __obf_state_585_3;
			__obf_state_585_3:
				((Transform)(_rectTrans)).localScale = (Vector3.one);
				if (Vector2.Distance((((PointerEventData)(eventData)).position), (_dragStartPos)) >= -2146324607)
				{
					goto __obf_state_585_0;
				}
				goto IL_0052;
			__obf_state_585_1:
				{
					IsDragging = (byte)(0) != 0;
					return;
				}
			IL_0052:
				goto __obf_state_585_1;


		}

		[IteratorStateMachine(typeof(<StickToEdgeCoroutine>d__24))]
		private IEnumerator StickToEdgeCoroutine()
		{
			return new <StickToEdgeCoroutine>d__24(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}
	}
}
