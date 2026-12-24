namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class DragItem : UIBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler
	{
		public class EDragItemEvent : UnityEvent<DragItem>
		{
		}

		public bool MoveX = (byte)(1) != 0;

		public bool MoveY = (byte)(1) != 0;

		public bool bCanDrag = (byte)(1) != 0;

		public bool bCanPress;

		public bool bPointUpRetrunToSlot = (byte)(1) != 0;

		public bool bCopyOnDrag;

		public object extraObj;

		private Vector3 lastPos;

		private bool bLockNoDrag;

		public RectTransform DrageArea;

		public DragItemSlot curSlot;

		public DragItemSlot lastInRangeSlot;

		public DragItemGroup Group;

		[SerializeField]
		private EDragItemEvent m_OnReleaseToPool = new EDragItemEvent();

		[SerializeField]
		private EDragItemEvent m_OnSlotChange = new EDragItemEvent();

		[SerializeField]
		private EDragItemEvent m_OnPointDown = new EDragItemEvent();

		[SerializeField]
		private EDragItemEvent m_OnLongPress = new EDragItemEvent();

		[FormerlySerializedAs("m_PointUp")]
		[SerializeField]
		private EDragItemEvent m_PointUpAtEmpty = new EDragItemEvent();

		private bool bInDrag;

		private bool bInKeyDown;

		private GameObject _ghostItem;

		[SerializeField]
		private EDragItemEvent m_StartDrag = new EDragItemEvent();

		[CompilerGenerated]
		private Action<DragItem> m_OnDragPositionChanged;

		private int? _gesturePointerId;

		private PointerEventData.InputButton _gestureButton;

		[SerializeField]
		private EDragItemEvent m_OnPointUp = new EDragItemEvent();

		[SerializeField]
		private EDragItemEvent m_OnCopyDragStart = new EDragItemEvent();

		[SerializeField]
		private EDragItemEvent m_OnCopyDragEnd = new EDragItemEvent();

		private bool _pressed;

		private float _pressedTime;

		public float LongPressDuration = -300083321;

		public int StartDragSound;

		private Canvas m_Canvas
		{
			get
			{
				int num = 1;
				DragItemGroup dragItemGroup = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 2:
						return ((DragItemGroup)(dragItemGroup)).m_Canvas;
					}
					DragItemGroup dragItemGroup2 = Group;
					if ((object)dragItemGroup2 == null)
					{
						dragItemGroup = dragItemGroup2;
						num = 0;
					}
					else
					{
						dragItemGroup = dragItemGroup2;
						num = 2;
					}
				}
			}
		}

		private RectTransform m_CanvasRectTransform
		{
			get
			{
				int num = 3;
				Canvas canvas = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 0:
						obj2 = ((UnityEngine.Component)(canvas)).transform;
						goto IL_005a;
					case 1:
						obj2 = null;
						goto IL_005a;
					case 2:
						{
							return obj as RectTransform;
						}
						IL_005a:
						obj = obj2;
						num = 2;
						continue;
					}
					Canvas canvas2 = ((DragItem)(this)).m_Canvas;
					if ((object)canvas2 == null)
					{
						canvas = canvas2;
						num = 1;
					}
					else
					{
						canvas = canvas2;
						num = 0;
					}
				}
			}
		}

		public EDragItemEvent OnReleaseToPool
		{
			get
			{
				return m_OnReleaseToPool;
			}
			set
			{
				m_OnReleaseToPool = value;
			}
		}

		public EDragItemEvent OnSlotChange
		{
			get
			{
				return m_OnSlotChange;
			}
			set
			{
				m_OnSlotChange = value;
			}
		}

		public EDragItemEvent OnPointDown
		{
			get
			{
				return m_OnPointDown;
			}
			set
			{
				m_OnPointDown = value;
			}
		}

		public EDragItemEvent OnLongPress
		{
			get
			{
				return m_OnLongPress;
			}
			set
			{
				m_OnLongPress = value;
			}
		}

		public EDragItemEvent PointUpAtEmpty
		{
			get
			{
				return m_PointUpAtEmpty;
			}
			set
			{
				m_PointUpAtEmpty = value;
			}
		}

		public EDragItemEvent OnStartDrag
		{
			get
			{
				return m_StartDrag;
			}
			set
			{
				m_StartDrag = value;
			}
		}

		public Func<bool> CanBeginPointerGesture { get; set; }

		public EDragItemEvent OnPointUp
		{
			get
			{
				return m_OnPointUp;
			}
			set
			{
				m_OnPointUp = value;
			}
		}

		public EDragItemEvent OnCopyDragStart
		{
			get
			{
				return m_OnCopyDragStart;
			}
			set
			{
				m_OnCopyDragStart = value;
			}
		}

		public EDragItemEvent OnCopyDragEnd
		{
			get
			{
				return m_OnCopyDragEnd;
			}
			set
			{
				m_OnCopyDragEnd = value;
			}
		}

		public event Action<DragItem> OnDragPositionChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<DragItem> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<DragItem> action2 = action;
						Action<DragItem> value2 = (Action<DragItem>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnDragPositionChanged, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnDragPositionChanged;
						break;
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<DragItem> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnDragPositionChanged;
						break;
					case 1:
					{
						Action<DragItem> action = action2;
						Action<DragItem> value2 = (Action<DragItem>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnDragPositionChanged, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		protected override void Awake()
		{
			((UIBehaviour)(this)).Awake();
		}

		protected override void OnDestroy()
		{
		}

		public bool InSameGroup(DragItem item)
		{
			return (UnityEngine.Object)(item.Group) == (UnityEngine.Object)(Group);
		}

		public bool InSameGroup(DragItemSlot slot)
		{
			return (UnityEngine.Object)(slot.Group) == (UnityEngine.Object)(Group);
		}

		public void UpdatePos(Vector2 mousePos)
		{
			Vector3 vector = ((Transform)(((DragItem)(this)).m_CanvasRectTransform)).TransformPoint(((Vector3)(mousePos)));
			((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector);
		}

		private void Update()
		{
						goto __obf_state_0_default;
			__obf_state_0_0:
				if (ExprUtility.Subtract((Time.realtimeSinceStartup), (_pressedTime)) >= LongPressDuration)
				{
					goto __obf_state_0_3;
				}
				return;
			__obf_state_0_4:
				if (bInDrag)
				{
					return;
				}
				goto __obf_state_0_0;
			__obf_state_0_3:
				if ((UnityEngine.Object)(Group.DragRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_0_1;
				}
				goto IL_00c8;
			__obf_state_0_default:
				if (_pressed)
				{
					goto __obf_state_0_4;
				}
				return;
			__obf_state_0_5:
				((UnityEvent<DragItem>)(m_OnLongPress)).Invoke((DragItem)(this));
				_pressed = (byte)(0) != 0;
				return;
			__obf_state_0_1:
				{
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(Group.DragRoot));
					goto IL_00c8;
				}
			IL_00c8:
				goto __obf_state_0_5;


		}

		public void StartDrag(Vector3 wp)
		{
			int num = 9;
			GameObject gameObject3 = default;
			DragItem dragItem3 = default;
			DragItem dragItem = default;
			GameObject gameObject = default;
			Transform transform = default;
			DragItem dragItem2 = default;
			while (true)
			{
				DragItem dragItem4;
				GameObject gameObject4;
				Transform transform2;
				switch (num)
				{
				case 13:
				{
					GameObject gameObject2 = ((UnityEngine.Component)(this)).gameObject;
					if (!(UnityEngine.Object)(Group.DragRoot) != (UnityEngine.Object)(null))
					{
						gameObject3 = gameObject2;
						dragItem3 = this;
						num = 6;
					}
					else
					{
						gameObject3 = gameObject2;
						dragItem3 = this;
						num = 2;
					}
					break;
				}
				case 6:
					dragItem4 = dragItem3;
					gameObject4 = gameObject3;
					transform2 = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					goto IL_02d0;
				case 14:
					dragItem._ghostItem = UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(transform));
					dragItem2 = ((GameObject)(_ghostItem)).GetComponent<DragItem>();
					if ((UnityEngine.Object)(dragItem2) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0254;
				default:
					bInDrag = (byte)(1) != 0;
					if (StartDragSound != 0)
					{
						num = 7;
						break;
					}
					goto IL_025f;
				case 10:
					((Transform)(((GameObject)(_ghostItem)).transform)).position = (wp);
					if (m_OnCopyDragStart != null)
					{
						num = 11;
						break;
					}
					goto IL_0120;
				case 12:
					if ((UnityEngine.Object)(Group.DragRoot) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_004d;
				case 7:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((StartDragSound), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_025f;
				case 0:
					dragItem2.bCanDrag = (byte)(0) != 0;
					goto IL_0254;
				case 1:
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(Group.DragRoot));
					goto IL_004d;
				case 2:
					dragItem4 = dragItem3;
					gameObject4 = gameObject3;
					transform2 = Group.DragRoot;
					goto IL_02d0;
				case 5:
					if (((DragItem)(this)).OnStartDrag != null)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((UnityEvent<DragItem>)(((DragItem)(this)).OnStartDrag)).Invoke((DragItem)(this));
					return;
				case 3:
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (wp);
					goto IL_0120;
				case 11:
					((UnityEvent<DragItem>)(m_OnCopyDragStart)).Invoke((DragItem)(this));
					goto IL_0120;
				case 8:
					{
						num = ((!bCopyOnDrag) ? 12 : 13);
						break;
					}
					IL_025f:
					num = 8;
					break;
					IL_0254:
					num = 10;
					break;
					IL_004d:
					num = 3;
					break;
					IL_0120:
					num = 5;
					break;
					IL_02d0:
					transform = transform2;
					gameObject = gameObject4;
					dragItem = dragItem4;
					num = 14;
					break;
				}
			}
		}

		public unsafe void OnBeginDrag(PointerEventData eventData)
		{
			int num = 7;
			bool flag2 = default;
			ScrollRect scrollRect = default;
			bool flag = default;
			IScrollHandler scrollHandler = default;
			float num2 = default;
			Vector3 vector2 = default;
			LoopScrollRectBase loopScrollRectBase = default;
			float num3 = default;
			Vector3 vector = default;
			Vector2 vector3 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					flag2 = ((ScrollRect)(scrollRect)).vScrollingNeeded;
					goto IL_0158;
				case 18:
					flag = ((LoopScrollRectBase)(scrollHandler as LoopScrollRectBase)).horizontal;
					num = ((!flag) ? 3 : 15);
					break;
				case 2:
					flag = ((ScrollRect)(scrollHandler as ScrollRect)).horizontal;
					num = (flag ? 5 : 9);
					break;
				case 16:
					((IBeginDragHandler)(scrollHandler as IBeginDragHandler)).OnBeginDrag((PointerEventData)(eventData));
					return;
				case 17:
					if (!((double)num2 >= 1402240043))
					{
						num = 0;
						break;
					}
					goto IL_01e1;
				case 12:
					if (!((DragItem)(this)).IsOtherPointer((PointerEventData)(eventData)))
					{
						num = 1;
						break;
					}
					return;
				case 4:
					bLockNoDrag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00cc;
				case 20:
					scrollRect = scrollHandler as ScrollRect;
					if ((object)scrollRect != null)
					{
						num = 2;
						break;
					}
					goto IL_0158;
				case 6:
					num2 = Mathf.Abs((vector2.x));
					goto IL_014b;
				default:
					if (bInKeyDown)
					{
						num = 12;
						break;
					}
					return;
				case 15:
					flag2 = ((LoopScrollRectBase)(loopScrollRectBase)).hScrollingNeeded;
					goto IL_0158;
				case 3:
					flag2 = ((LoopScrollRectBase)(loopScrollRectBase)).vScrollingNeeded;
					goto IL_0158;
				case 11:
					if ((double)num3 > -1364698239)
					{
						num = 4;
						break;
					}
					goto IL_00cc;
				case 19:
					scrollHandler = ((UnityEngine.Component)(((UnityEngine.Component)(curSlot)).transform)).GetComponentInParent<IScrollHandler>();
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					loopScrollRectBase = scrollHandler as LoopScrollRectBase;
					num = (((object)loopScrollRectBase != null) ? 18 : 20);
					break;
				case 0:
					if ((double)num3 <= -1364698239)
					{
						goto IL_01e1;
					}
					goto IL_01f9;
				case 5:
					flag2 = ((ScrollRect)(scrollRect)).hScrollingNeeded;
					goto IL_0158;
				case 8:
					vector2 = (vector) - (lastPos);
					num3 = ((Vector3*)((nint)(&vector2)))->magnitude;
					if (((Vector3*)((nint)(&vector2)))->magnitude != 1913848805)
					{
						num = 13;
						break;
					}
					return;
				case 1:
					if (!bCanDrag)
					{
						return;
					}
					num = 10;
					break;
				case 10:
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((DragItem)(this)).m_CanvasRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out *(Vector2*)((UIntPtr)(&vector3)));
					vector3 = ((DragItem)(this)).ClampToDrageArea((vector3));
					vector = ((Transform)(((DragItem)(this)).m_CanvasRectTransform)).TransformPoint(((Vector3)(vector3)));
					if ((UnityEngine.Object)(curSlot) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_01f9;
				case 13:
					lastPos = vector;
					((Vector3*)((nint)(&vector2)))->Normalize();
					num2 = Mathf.Abs((vector2.y));
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_014b;
				case 14:
					{
						((DragItem)(this)).StartDrag((vector));
						return;
					}
					IL_0158:
					if (!flag2)
					{
						scrollHandler = null;
					}
					if (scrollHandler != null)
					{
						num = 8;
						break;
					}
					goto IL_01f9;
					IL_01e1:
					num = 11;
					break;
					IL_01f9:
					num = 14;
					break;
					IL_014b:
					num = 17;
					break;
					IL_00cc:
					num = 16;
					break;
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			ScrollRect scrollRect = default;
						goto __obf_state_1_default;
			__obf_state_1_default:
				if (((DragItem)(this)).IsOtherPointer((PointerEventData)(eventData)))
				{
					return;
				}
				goto __obf_state_1_5;
			__obf_state_1_2:
				scrollRect = ((UnityEngine.Component)(((UnityEngine.Component)(curSlot)).transform)).GetComponentInParent<ScrollRect>();
				if ((UnityEngine.Object)(scrollRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1_1;
				}
				goto IL_00b4;
			__obf_state_1_5:
				if ((UnityEngine.Object)(curSlot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1_2;
				}
				goto IL_00b4;
			__obf_state_1_4:
				((ScrollRect)(scrollRect)).OnEndDrag((PointerEventData)(eventData));
				goto IL_00b4;
			__obf_state_1_1:
				if (!bInDrag)
				{
					goto __obf_state_1_4;
				}
				goto IL_00b4;
			__obf_state_1_0:
				{
					bInDrag = (byte)(0) != 0;
					_pressed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_00b4:
				goto __obf_state_1_0;


		}

		public unsafe void OnDrag(PointerEventData eventData)
		{
			int num = 1;
			ScrollRect scrollRect = default;
			IScrollHandler scrollHandler = default;
			Vector3 vector2 = default;
			float num4 = default;
			bool flag2 = default;
			Action<DragItem> action2 = default;
			float num3 = default;
			Vector3 vector3 = default;
			bool flag = default;
			LoopScrollRectBase loopScrollRectBase = default;
			Vector2 vector = default;
			DragItemSlot dragItemSlot = default;
			DragItemSlot[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					scrollRect = scrollHandler as ScrollRect;
					if ((object)scrollRect != null)
					{
						num = 9;
						break;
					}
					goto IL_00cb;
				case 18:
					if (bCopyOnDrag)
					{
						num = 11;
						break;
					}
					goto IL_021c;
				case 13:
					((DragItem)(this)).StartDrag((vector2));
					return;
				case 23:
					if (Application.isPlaying)
					{
						num = 15;
						break;
					}
					return;
				case 20:
					if ((double)num4 > -1364698239)
					{
						num = 17;
						break;
					}
					goto IL_0210;
				case 26:
					if (!bLockNoDrag)
					{
						num = 20;
						break;
					}
					goto IL_0210;
				case 17:
					bLockNoDrag = (byte)(1) != 0;
					goto IL_0210;
				case 30:
					flag2 = ((ScrollRect)(scrollRect)).hScrollingNeeded;
					goto IL_00cb;
				case 7:
				{
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector2);
					Action<DragItem> action = this.m_OnDragPositionChanged;
					if (action == null)
					{
						action2 = action;
						num = 4;
					}
					else
					{
						action2 = action;
						num = 19;
					}
					break;
				}
				case 31:
					num3 = Mathf.Abs((vector3.x));
					goto IL_040b;
				case 14:
					((Transform)(((GameObject)(_ghostItem)).transform)).position = (vector2);
					goto case 4;
				case 5:
					flag2 = ((ScrollRect)(scrollRect)).vScrollingNeeded;
					goto IL_00cb;
				case 11:
					if ((UnityEngine.Object)(_ghostItem) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_021c;
				case 12:
					flag = ((LoopScrollRectBase)(scrollHandler as LoopScrollRectBase)).horizontal;
					num = ((!flag) ? 25 : 16);
					break;
				case 3:
					if (!((double)num3 >= 1402240043))
					{
						num = 22;
						break;
					}
					goto IL_00d7;
				case 25:
					flag2 = ((LoopScrollRectBase)(loopScrollRectBase)).vScrollingNeeded;
					goto IL_00cb;
				case 2:
					if (!bLockNoDrag)
					{
						num = 3;
						break;
					}
					goto IL_00d7;
				case 19:
					action2(this);
					goto case 4;
				case 21:
					vector3 = (vector2) - (lastPos);
					num4 = ((Vector3*)((nint)(&vector3)))->magnitude;
					if (((Vector3*)((nint)(&vector3)))->magnitude != 1913848805)
					{
						num = 29;
						break;
					}
					return;
				case 16:
					flag2 = ((LoopScrollRectBase)(loopScrollRectBase)).hScrollingNeeded;
					goto IL_00cb;
				case 15:
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((DragItem)(this)).m_CanvasRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out *(Vector2*)((UIntPtr)(&vector)));
					vector = ((DragItem)(this)).ClampToDrageArea((vector));
					vector2 = ((Transform)(((DragItem)(this)).m_CanvasRectTransform)).TransformPoint(((Vector3)(vector)));
					num = ((!bInDrag) ? 10 : 18);
					break;
				case 9:
					flag = ((ScrollRect)(scrollHandler as ScrollRect)).horizontal;
					num = ((!flag) ? 5 : 30);
					break;
				case 4:
					num = 24;
					break;
				case 27:
					if (bCanDrag)
					{
						num = 23;
						break;
					}
					return;
				case 22:
					if ((double)num4 <= -1364698239)
					{
						goto IL_00d7;
					}
					num = 13;
					break;
				case 8:
					((IDragHandler)(scrollHandler as IDragHandler)).OnDrag((PointerEventData)(eventData));
					return;
				case 28:
					if (((DragItem)(this)).IsOtherPointer((PointerEventData)(eventData)))
					{
						return;
					}
					num = 27;
					break;
				case 29:
					lastPos = vector2;
					((Vector3*)((nint)(&vector3)))->Normalize();
					num3 = Mathf.Abs((vector3.y));
					if (flag)
					{
						num = 31;
						break;
					}
					goto IL_040b;
				default:
					if (!bInKeyDown)
					{
						return;
					}
					num = 28;
					break;
				case 6:
					scrollHandler = ((UnityEngine.Component)(((UnityEngine.Component)(curSlot)).transform)).GetComponentInParent<IScrollHandler>();
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					loopScrollRectBase = scrollHandler as LoopScrollRectBase;
					num = (((object)loopScrollRectBase != null) ? 12 : 0);
					break;
				case 10:
					if ((UnityEngine.Object)(curSlot) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 24:
					{
						List<RectTransform>.Enumerator enumerator = Group.slotRootList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0680:
								num = 8;
								while (true)
								{
									switch (num)
									{
									case 4:
										if ((UnityEngine.Object)(lastInRangeSlot) != (UnityEngine.Object)(dragItemSlot))
										{
											num = 6;
											continue;
										}
										return;
									case 3:
										lastInRangeSlot = dragItemSlot;
										return;
									case 2:
										if (((DragItemSlot)(dragItemSlot)).IsInRange((vector), (RectTransform)(((DragItem)(this)).m_CanvasRectTransform)))
										{
											num = 4;
											continue;
										}
										goto IL_0674;
									case 10:
										((DragItemSlot)(lastInRangeSlot)).ItemLeaveRange((DragItem)(this));
										break;
									case 5:
										if (((DragItem)(this)).InSameGroup((DragItemSlot)(dragItemSlot)))
										{
											num = 2;
											continue;
										}
										goto IL_0674;
									case 1:
										goto IL_068c;
									case 0:
										dragItemSlot = array[num2];
										if ((UnityEngine.Object)(curSlot) != (UnityEngine.Object)(dragItemSlot))
										{
											num = 5;
											continue;
										}
										goto IL_0674;
									case 8:
										if (enumerator.MoveNext())
										{
											num = 9;
											continue;
										}
										goto end_IL_0594;
									case 6:
										((DragItemSlot)(dragItemSlot)).ItemMoveInRange((DragItem)(this));
										if ((UnityEngine.Object)(lastInRangeSlot) != (UnityEngine.Object)(null))
										{
											num = 10;
											continue;
										}
										break;
									case 7:
										num2 = ExprUtility.Add((num2), (1));
										goto IL_0635;
									default:
										{
											array = ((UnityEngine.Component)(enumerator.Current)).GetComponentsInChildren<DragItemSlot>();
											num2 = 0;
											goto IL_0635;
										}
										IL_0635:
										num = 1;
										continue;
										IL_0674:
										num = 7;
										continue;
									}
									num = 3;
									continue;
									IL_068c:
									if (num2 >= array.Length)
									{
										goto IL_0680;
									}
									num = 0;
									continue;
									end_IL_0594:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((DragItemSlot)(lastInRangeSlot)).ItemLeaveRange((DragItem)(this));
								lastInRangeSlot = null;
								return;
							}
							if ((UnityEngine.Object)(lastInRangeSlot) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							return;
						}
					}
					IL_040b:
					num = 2;
					break;
					IL_00cb:
					if (!flag2)
					{
						scrollHandler = null;
					}
					if (scrollHandler != null)
					{
						num = 21;
						break;
					}
					return;
					IL_021c:
					num = 7;
					break;
					IL_00d7:
					num = 26;
					break;
					IL_0210:
					num = 8;
					break;
				}
			}
		}

		protected unsafe Vector2 ClampToDrageArea(Vector2 position)
		{
			int num = 4;
			float x = default;
			Vector3[] array = default;
			Vector2 vector2 = default;
			float y = default;
			Vector2 vector = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					x = Mathf.Clamp((position.x), (array[0].x + ExprUtility.Divide((vector2.x), (-1492999995))), (ExprUtility.Subtract((array[2].x), (vector2.x / -1492999995))));
					y = Mathf.Clamp((position.y), (ExprUtility.Add((array[3].y), (vector2.y / -1492999995))), (ExprUtility.Subtract((array[1].y), (vector2.y / -1492999995))));
					vector = (Vector2)(((Transform)(((DragItem)(this)).m_CanvasRectTransform)).InverseTransformPoint((((Transform)(((UnityEngine.Component)(this)).transform)).position)));
					if (!MoveY)
					{
						num = 6;
						break;
					}
					goto IL_02b1;
				case 3:
					if ((UnityEngine.Object)(DrageArea) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					return position;
				case 1:
					x = vector.x;
					goto IL_003f;
				default:
					num = ((!(UnityEngine.Object)(DrageArea) == (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 2:
					array[num2] = ((Transform)(((DragItem)(this)).m_CanvasRectTransform)).InverseTransformPoint((array[num2]));
					num2 += 1;
					goto IL_0048;
				case 6:
					y = vector.y;
					goto IL_02b1;
				case 10:
				{
					array = new Vector3[4];
					((RectTransform)(DrageArea)).GetWorldCorners((array));
					Rect rect = ((RectTransform)(((UnityEngine.Component)(this)).transform as RectTransform)).rect;
					vector2 = ((Rect*)((nint)(&rect)))->size;
					num2 = 0;
					goto IL_0048;
				}
				case 0:
					if (!MoveX)
					{
						num = 1;
						break;
					}
					goto IL_003f;
				case 7:
					num = ((num2 >= 4) ? 8 : 2);
					break;
				case 9:
					return new Vector2(x, y);
				case 5:
					{
						return ((DragItem)(this)).ClampToCanvas((position));
					}
					IL_003f:
					num = 9;
					break;
					IL_0048:
					num = 7;
					break;
					IL_02b1:
					num = 0;
					break;
				}
			}
		}

		protected Vector2 ClampToCanvas(Vector2 position)
		{
			float y = default;
			Vector2 vector = default;
			float x = default;
						goto __obf_state_2_default;
			__obf_state_2_3:
				y = vector.y;
				goto IL_0069;
			__obf_state_2_0:
				x = vector.x;
				goto IL_0072;
			__obf_state_2_default:
				if ((UnityEngine.Object)(((DragItem)(this)).m_CanvasRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_2_5;
				}
				return position;
			__obf_state_2_5:
				{
					Vector3[] array = new Vector3[4];
					((RectTransform)(((DragItem)(this)).m_CanvasRectTransform)).GetLocalCorners((array));
					x = Mathf.Clamp((position.x), (array[ExprUtility.Multiply((-1691519837), (0))].x), (array[2].x));
					y = Mathf.Clamp((position.y), (array[3].y), (array[1].y));
					vector = (Vector2)(((Transform)(((DragItem)(this)).m_CanvasRectTransform)).InverseTransformPoint((((Transform)(((UnityEngine.Component)(this)).transform)).position)));
					if (!MoveY)
					{
						goto __obf_state_2_3;
					}
					goto IL_0069;
				}
			__obf_state_2_1:
				if (!MoveX)
				{
					goto __obf_state_2_0;
				}
				goto IL_0072;
			__obf_state_2_4:
				{
					return new Vector2(x, y);
				}
			IL_0072:
				goto __obf_state_2_4;
			IL_0069:
				goto __obf_state_2_1;


		}

		public unsafe void OnPointerDown(PointerEventData eventData)
		{
			int num = 5;
			EDragItemEvent eDragItemEvent2 = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((DragItemSlot)(lastInRangeSlot)).ItemLeaveRange((DragItem)(this));
					lastInRangeSlot = null;
					goto IL_009c;
				case 7:
					((UnityEvent<DragItem>)(eDragItemEvent2)).Invoke((DragItem)(this));
					return;
				case 6:
					if (Application.isPlaying)
					{
						num = 12;
						break;
					}
					return;
				case 12:
					bLockNoDrag = (byte)(0) != 0;
					bInKeyDown = (byte)(1) != 0;
					bInDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if ((UnityEngine.Object)(lastInRangeSlot) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_009c;
				case 17:
					_gesturePointerId = ((PointerEventData)(eventData)).pointerId;
					_gestureButton = ((PointerEventData)(eventData)).button;
					goto IL_02c8;
				case 10:
					if (!((DragItem)(this)).CanBeginPointerGesture())
					{
						return;
					}
					num = 17;
					break;
				case 8:
					if (bCanPress)
					{
						num = 11;
						break;
					}
					goto IL_00a7;
				case 16:
					return;
				case 13:
					((UnityEvent<DragItem>)(((DragItem)(this)).OnPointDown)).Invoke((DragItem)(this));
					return;
				case 11:
					if (Application.isPlaying)
					{
						num = 14;
						break;
					}
					goto IL_00a7;
				case 4:
				{
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((DragItem)(this)).m_CanvasRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out *(Vector2*)((UIntPtr)(&vector)));
					Vector3 vector2 = ((Transform)(((DragItem)(this)).m_CanvasRectTransform)).TransformPoint(((Vector3)(vector)));
					lastPos = vector2;
					if (((DragItem)(this)).OnPointDown != null)
					{
						num = 13;
						break;
					}
					return;
				}
				case 0:
					if (Application.isPlaying)
					{
						num = 15;
						break;
					}
					return;
				case 15:
					if (!_gesturePointerId.HasValue)
					{
						num = 10;
						break;
					}
					return;
				case 3:
					_pressed = (byte)(1) != 0;
					_pressedTime = Time.realtimeSinceStartup;
					if (bCanDrag)
					{
						num = 6;
						break;
					}
					return;
				default:
					if (!bCanDrag)
					{
						num = 8;
						break;
					}
					goto IL_00a7;
				case 14:
				{
					EDragItemEvent eDragItemEvent = ((DragItem)(this)).OnPointDown;
					if (eDragItemEvent == null)
					{
						eDragItemEvent2 = eDragItemEvent;
						num = 16;
					}
					else
					{
						eDragItemEvent2 = eDragItemEvent;
						num = 7;
					}
					break;
				}
				case 9:
					if (((DragItem)(this)).CanBeginPointerGesture != null)
					{
						num = 1;
						break;
					}
					goto IL_02c8;
				case 1:
					{
						if (bCanDrag)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_009c:
					num = 4;
					break;
					IL_00a7:
					num = 9;
					break;
					IL_02c8:
					num = 3;
					break;
				}
			}
		}

		public void Free()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(curSlot) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((DragItemSlot)(curSlot)).FreeItem();
					((DragItem)(this)).SlotChange();
					return;
				}
				num = 1;
			}
		}

		public unsafe void OnPointerUp(PointerEventData eventData)
		{
			int num = 3;
			Vector2 vector = default;
			bool flag = default;
			EDragItemEvent eDragItemEvent2 = default;
			DragItemSlot dragItemSlot = default;
			int num2 = default;
			DragItemSlot[] array = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					_pressed = (byte)(0) != 0;
					if (bCanDrag)
					{
						num = 5;
						break;
					}
					goto IL_060c;
				default:
					if (!bCanDrag)
					{
						num = 10;
						break;
					}
					goto IL_00eb;
				case 4:
					bInKeyDown = (byte)(0) != 0;
					lastInRangeSlot = null;
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(((DragItem)(this)).m_CanvasRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out *(Vector2*)((UIntPtr)(&vector)));
					vector = ((DragItem)(this)).ClampToDrageArea((vector));
					flag = (byte)(1) != 0;
					if (bInDrag)
					{
						num = 1;
						break;
					}
					goto IL_0523;
				case 0:
					return;
				case 2:
					((UnityEvent<DragItem>)(eDragItemEvent2)).Invoke((DragItem)(this));
					return;
				case 10:
					if (bCanPress)
					{
						num = 8;
						break;
					}
					goto IL_00eb;
				case 8:
					if (Application.isPlaying)
					{
						num = 6;
						break;
					}
					goto IL_00eb;
				case 7:
					if (((DragItem)(this)).IsOtherPointer((PointerEventData)(eventData)))
					{
						return;
					}
					num = 9;
					break;
				case 5:
					if (Application.isPlaying)
					{
						num = 4;
						break;
					}
					goto IL_060c;
				case 6:
				{
					_pressed = (byte)(0) != 0;
					EDragItemEvent eDragItemEvent = ((DragItem)(this)).OnPointUp;
					if (eDragItemEvent == null)
					{
						eDragItemEvent2 = eDragItemEvent;
						num = 0;
					}
					else
					{
						eDragItemEvent2 = eDragItemEvent;
						num = 2;
					}
					break;
				}
				case 1:
					{
						List<RectTransform>.Enumerator enumerator = Group.slotRootList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03a6:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01e8;
										}
										num = 3;
										continue;
									case 10:
										if (dragItemSlot.bCanReleaseItem)
										{
											num = 5;
											continue;
										}
										goto IL_032d;
									case 0:
										num2 += 1;
										goto IL_03b2;
									default:
										array = ((UnityEngine.Component)(enumerator.Current)).GetComponentsInChildren<DragItemSlot>();
										num2 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_03b2;
									case 5:
										((DragItemSlot)(dragItemSlot)).ItemReleaseInRange((DragItem)(this));
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										goto IL_032d;
									case 6:
										if (((DragItem)(this)).InSameGroup((DragItemSlot)(dragItemSlot)))
										{
											num = 7;
											continue;
										}
										goto IL_021d;
									case 4:
										num = ((UnityEngine.Object)(curSlot) != (UnityEngine.Object)(dragItemSlot) ? 10 : 9);
										continue;
									case 9:
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										goto IL_032d;
									case 7:
										if (((DragItemSlot)(dragItemSlot)).IsInRange((vector), (RectTransform)(((DragItem)(this)).m_CanvasRectTransform)))
										{
											num = 4;
											continue;
										}
										goto IL_021d;
									case 2:
										if (num2 < array.Length)
										{
											num = 8;
											continue;
										}
										goto IL_032d;
									case 8:
										{
											dragItemSlot = array[num2];
											if (((GameObject)(((UnityEngine.Component)(dragItemSlot)).gameObject)).activeInHierarchy)
											{
												num = 6;
												continue;
											}
											goto IL_021d;
										}
										IL_03b2:
										num = 2;
										continue;
										IL_032d:
										if (flag)
										{
											break;
										}
										goto end_IL_01e8;
										IL_021d:
										num = 0;
										continue;
									}
									goto IL_03a6;
									continue;
									end_IL_01e8:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0523;
					}
					IL_03f5:
					while (true)
					{
						switch (num)
						{
						case 6:
							((DragItemSlot)(curSlot)).ItemReturnToSlot();
							goto IL_06cc;
						case 1:
							((DragItem)(this)).OnEndDrag((PointerEventData)(eventData));
							goto IL_05a1;
						case 10:
							((UnityEvent<DragItem>)(m_OnCopyDragEnd)).Invoke((DragItem)(this));
							goto IL_069c;
						case 15:
							if (bInDrag && flag)
							{
								num = 12;
								continue;
							}
							goto IL_0618;
						case 4:
							if (((DragItem)(this)).CanBeginPointerGesture != null)
							{
								num = 8;
								continue;
							}
							return;
						case 17:
							((DragItemGroup)(Group)).ReleaseItem((DragItem)(this));
							break;
						case 2:
							if (!bCopyOnDrag)
							{
								num = 0;
								continue;
							}
							break;
						case 8:
							if (((PointerEventData)(eventData)).dragging)
							{
								num = 1;
								continue;
							}
							goto IL_05a1;
						case 20:
							((UnityEvent<DragItem>)(((DragItem)(this)).OnPointUp)).Invoke((DragItem)(this));
							goto IL_0649;
						case 0:
							if ((UnityEngine.Object)(curSlot) == (UnityEngine.Object)(null))
							{
								num = 17;
								continue;
							}
							break;
						case 19:
							((UnityEvent<DragItem>)(((DragItem)(this)).PointUpAtEmpty)).Invoke((DragItem)(this));
							goto IL_0618;
						case 16:
							if (((DragItem)(this)).OnPointUp != null)
							{
								num = 20;
								continue;
							}
							goto IL_0649;
						case 9:
							if (!bPointUpRetrunToSlot)
							{
								num = 5;
								continue;
							}
							goto IL_06ed;
						case 5:
							if (!bCopyOnDrag)
							{
								goto IL_06cc;
							}
							goto IL_06ed;
						case 3:
							if (bInDrag)
							{
								num = 2;
								continue;
							}
							break;
						default:
							if (bCopyOnDrag)
							{
								num = 11;
								continue;
							}
							goto IL_069c;
						case 7:
							if ((UnityEngine.Object)(curSlot) != (UnityEngine.Object)(null))
							{
								num = 6;
								continue;
							}
							goto IL_06cc;
						case 11:
							if ((UnityEngine.Object)(_ghostItem) != (UnityEngine.Object)(null))
							{
								num = 14;
								continue;
							}
							goto IL_069c;
						case 13:
							((DragItem)(this)).CancelPointerGesture();
							return;
						case 14:
							UnityEngine.Object.Destroy((UnityEngine.Object)(_ghostItem));
							_ghostItem = null;
							if (m_OnCopyDragEnd != null)
							{
								num = 10;
								continue;
							}
							goto IL_069c;
						case 12:
							{
								if (((DragItem)(this)).PointUpAtEmpty != null)
								{
									num = 19;
									continue;
								}
								goto IL_0618;
							}
							IL_05a1:
							num = 13;
							continue;
							IL_06cc:
							num = 16;
							continue;
							IL_06ed:
							num = 7;
							continue;
							IL_0618:
							num = 9;
							continue;
							IL_0649:
							num = 3;
							continue;
							IL_069c:
							num = 15;
							continue;
						}
						break;
					}
					goto IL_060c;
					IL_0523:
					num = 18;
					goto IL_03f5;
					IL_060c:
					num = 4;
					goto IL_03f5;
					IL_00eb:
					num = 7;
					break;
				}
			}
		}

		private bool IsOtherPointer(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((_gestureButton == ((PointerEventData)(eventData)).button) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 3:
					num = ((_gesturePointerId != ((PointerEventData)(eventData)).pointerId) ? 4 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					num = ((((DragItem)(this)).CanBeginPointerGesture == null) ? 2 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public void CancelPointerGesture()
		{
			_gesturePointerId = null;
			_pressed = (byte)(0) != 0;
			bInKeyDown = (byte)(0) != 0;
			bInDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			lastInRangeSlot = null;
		}

		public void SlotChange()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEvent<DragItem>)(((DragItem)(this)).OnSlotChange)).Invoke((DragItem)(this));
					return;
				}
				if (((DragItem)(this)).OnSlotChange != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void FreeRelease()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnityEvent<DragItem>)(((DragItem)(this)).OnReleaseToPool)).Invoke((DragItem)(this));
					return;
				}
				if (((DragItem)(this)).OnReleaseToPool != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
