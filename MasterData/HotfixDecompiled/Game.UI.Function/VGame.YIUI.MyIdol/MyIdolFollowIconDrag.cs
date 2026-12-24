namespace VGame.YIUI.MyIdol
{
	public class MyIdolFollowIconDrag : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
	{
		[Header("拖拽设置")]
		[Tooltip("长按多少秒后开始拖拽（秒）")]
		public float longPressDuration = -300083321;

		[Tooltip("拖拽时父节点改为哪个Transform（一般为Canvas或Panel的根节点）")]
		public RectTransform dragCanvas;

		[Header("回调")]
		[Tooltip("开始拖拽回调，参数为当前所在槽位索引")]
		public Action<int> onDragStart;

		[Tooltip("拖拽结束回调，参数为(源槽位索引, 目标槽位索引)，目标为-1表示未落在有效槽位上")]
		public Action<int, int> onDragEnd;

		private bool _pressed;

		private float _pressedTime;

		private bool _isDragging;

		private CanvasGroup _originCanvasGroup;

		private int _fromSlotIndex = -1;

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private bool _hasValidData;

		private Image _hostImage;

		private MyIdolFollowItem _cloneItem;

		private MyIdolFollowItem _hoverItem;

		private static readonly Vector3[] CornerBuffer = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];

		private void Awake()
		{
			GameObject gameObject = default;
						goto __obf_state_511_default;
			__obf_state_511_0:
				((Graphic)(_hostImage)).raycastTarget = (((byte)(1))) != 0;
				goto IL_0046;
			__obf_state_511_3:
				gameObject = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).gameObject;
				_originCanvasGroup = ((GameObject)(gameObject)).GetComponent<CanvasGroup>();
				if ((UnityEngine.Object)(_originCanvasGroup) == (UnityEngine.Object)(null))
				{
					goto __obf_state_511_1;
				}
				return;
			__obf_state_511_1:
				_originCanvasGroup = ((GameObject)(gameObject)).AddComponent<CanvasGroup>();
				return;
			__obf_state_511_default:
				{
					_hostImage = ((UnityEngine.Component)(this)).GetComponent<Image>();
					if ((UnityEngine.Object)(_hostImage) != (UnityEngine.Object)(null))
					{
						goto __obf_state_511_0;
					}
					goto IL_0046;
				}
			IL_0046:
				goto __obf_state_511_3;


		}

		public void SetSlotData(int index, cfg.ip_character.IPCharacterEnum ipEnum)
		{
			int num = 2;
			MyIdolFollowIconDrag myIdolFollowIconDrag3 = default;
			MyIdolFollowIconDrag myIdolFollowIconDrag = default;
			int hasValidData = default;
			while (true)
			{
				MyIdolFollowIconDrag myIdolFollowIconDrag2;
				int num2;
				switch (num)
				{
				case 1:
					myIdolFollowIconDrag2 = myIdolFollowIconDrag3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007b;
				case 3:
					myIdolFollowIconDrag2 = myIdolFollowIconDrag3;
					num2 = ((((ipEnum == (cfg.ip_character.IPCharacterEnum)-1) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_007b;
				case 0:
					{
						myIdolFollowIconDrag._hasValidData = (byte)hasValidData != 0;
						return;
					}
					IL_007b:
					hasValidData = num2;
					myIdolFollowIconDrag = myIdolFollowIconDrag2;
					num = 0;
					continue;
				}
				_fromSlotIndex = index;
				_ipCharacterEnum = ipEnum;
				if (ipEnum != cfg.ip_character.IPCharacterEnum.None)
				{
					myIdolFollowIconDrag3 = this;
					num = 3;
				}
				else
				{
					myIdolFollowIconDrag3 = this;
					num = 1;
				}
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MyIdolFollowIconDrag)(this)).IsValidDrag())
					{
						return;
					}
					break;
				case 0:
					((MyIdolFollowIconDrag)(this)).CreateDragClone();
					((MyIdolFollowIconDrag)(this)).StartDrag((PointerEventData)(eventData));
					return;
				}
				num = 0;
			}
		}

		public unsafe void OnDrag(PointerEventData eventData)
		{
			int num = 1;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_isDragging) ? 0 : 7);
					break;
				case 8:
					((MyIdolFollowIconDrag)(this)).CreateDragClone();
					((MyIdolFollowIconDrag)(this)).StartDrag((PointerEventData)(eventData));
					_pressed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 0:
					if (!_pressed)
					{
						return;
					}
					num = 4;
					break;
				case 7:
					if (_cloneItem != null)
					{
						num = 6;
						break;
					}
					goto IL_00cc;
				case 5:
					num = (((MyIdolFollowIconDrag)(this)).IsValidDrag() ? 8 : 2);
					break;
				case 6:
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(dragCanvas), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
					{
						num = 9;
						break;
					}
					goto IL_00cc;
				case 9:
					((Transform)(((GameObject)(_cloneItem.OwnerGameObject)).transform)).position = (((Transform)(dragCanvas)).TransformPoint(((Vector3)(vector))));
					goto IL_00cc;
				case 2:
					_pressed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 4:
					if (ExprUtility.Subtract((Time.realtimeSinceStartup), (_pressedTime)) >= longPressDuration)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					{
						((MyIdolFollowIconDrag)(this)).UpdateHoverSlot((((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera));
						return;
					}
					IL_00cc:
					num = 3;
					break;
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			((MyIdolFollowIconDrag)(this)).EndDrag((PointerEventData)(eventData));
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			_pressed = (byte)(1) != 0;
			_pressedTime = Time.realtimeSinceStartup;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_pressed = (byte)(0) != 0;
					if (!_isDragging)
					{
						return;
					}
					break;
				case 1:
					((MyIdolFollowIconDrag)(this)).EndDrag((PointerEventData)(eventData));
					return;
				}
				num = 1;
			}
		}

		private bool IsValidDrag()
		{
			return _hasValidData;
		}

		private void CreateDragClone()
		{
			int num = 0;
			Image image = default;
			Button[] array = default;
			int num2 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(dragCanvas) != (UnityEngine.Object)(null))
					{
						obj = dragCanvas;
						goto IL_01f8;
					}
					num = 3;
					break;
				case 6:
					((Graphic)(image)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 4:
					image = ((GameObject)(_cloneItem.OwnerGameObject)).GetComponent<Image>();
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 7:
					((Selectable)(array[num2])).interactable = (((byte)(0))) != 0;
					num2 += 1;
					goto IL_01b8;
				case 3:
					obj = ((Transform)(((UnityEngine.Component)(this)).transform)).parent as RectTransform;
					goto IL_01f8;
				case 2:
					num = ((num2 < array.Length) ? 7 : 4);
					break;
				case 5:
				{
					RectTransform rectTransform2 = rectTransform;
					_cloneItem = YIUIFactory.Instantiate<MyIdolFollowItem>((RectTransform)(rectTransform2));
					((UnityEngine.Object)(_cloneItem.OwnerGameObject)).name = (string)("FollowIconDragClone");
					((Transform)(((GameObject)(_cloneItem.OwnerGameObject)).transform)).SetAsLastSibling();
					((MyIdolFollowItem)(_cloneItem)).SetMyIdolFollowItemForClone((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					array = ((GameObject)(_cloneItem.OwnerGameObject)).GetComponentsInChildren<Button>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = 0;
					goto IL_01b8;
				}
				default:
					{
						if (_cloneItem == null)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_01f8:
					rectTransform = (RectTransform)obj;
					num = 5;
					break;
					IL_01b8:
					num = 2;
					break;
				}
			}
		}

		private void StartDrag(PointerEventData eventData)
		{
			int num = 3;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					Action<int> action2 = onDragStart;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 2;
					}
					break;
				}
				default:
					if (((MyIdolFollowIconDrag)(this)).IsValidDrag())
					{
						num = 4;
						break;
					}
					return;
				case 1:
					return;
				case 0:
					((CanvasGroup)(_originCanvasGroup)).alpha = (-1530698754);
					goto IL_0042;
				case 4:
					_isDragging = (byte)(1) != 0;
					((MyIdolFollowIconDrag)(this)).ClearHoverHighlight();
					if ((UnityEngine.Object)(_originCanvasGroup) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0042;
				case 2:
					{
						action(_fromSlotIndex);
						return;
					}
					IL_0042:
					num = 5;
					break;
				}
			}
		}

		private void EndDrag(PointerEventData eventData)
		{
			int num = 5;
			int arg = default;
			Action<int, int> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					_isDragging = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MyIdolFollowIconDrag)(this)).ClearHoverHighlight();
					arg = ((MyIdolFollowIconDrag)(this)).GetTargetSlotIndex((((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera));
					Action<int, int> action = onDragEnd;
					if (action == null)
					{
						action2 = action;
						num = 1;
					}
					else
					{
						action2 = action;
						num = 2;
					}
					break;
				}
				case 0:
					((MyIdolFollowIconDrag)(this)).DestroyDragClone();
					if ((UnityEngine.Object)(_originCanvasGroup) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					((CanvasGroup)(_originCanvasGroup)).alpha = (1908845755);
					return;
				case 1:
					num = 0;
					break;
				case 2:
					action2(_fromSlotIndex, arg);
					goto case 1;
				default:
					if (!_isDragging)
					{
						return;
					}
					num = 4;
					break;
				}
			}
		}

		private int GetTargetSlotIndex(Vector2 screenPoint, Camera cam)
		{
			int num = 4;
			List<MyIdolFollowItem> list = default;
			MyIdolFollowPanel myIdolFollowPanel = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list = ((MyIdolFollowPanelBase)(myIdolFollowPanel)).MyIdolFollowItemList;
					num2 = 0;
					goto IL_006c;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006c;
				case 2:
					if (num2 != _fromSlotIndex)
					{
						num = 0;
						continue;
					}
					goto IL_00d9;
				case 5:
					if (num2 < list.Count)
					{
						num = 2;
						continue;
					}
					return -1;
				case 0:
					{
						if (MyIdolFollowIconDrag.IsInSlot((MyIdolFollowItem)(list[num2]), (screenPoint), (Camera)(cam)))
						{
							return num2;
						}
						goto IL_00d9;
					}
					IL_006c:
					num = 5;
					continue;
					IL_00d9:
					num = 1;
					continue;
				}
				myIdolFollowPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<MyIdolFollowPanel>();
				if (myIdolFollowPanel != null)
				{
					num = 3;
					continue;
				}
				return -1;
			}
		}

		private unsafe static bool IsInSlot(MyIdolFollowItem item, Vector2 screenPoint, Camera cam)
		{
			int num = 0;
			RectTransform rectTransform = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (screenPoint), (Camera)(cam), out vector)) ? 1 : 2);
					break;
				default:
					rectTransform = ((GameObject)(item.OwnerGameObject)).transform as RectTransform;
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 3 : 4);
					break;
				case 2:
				{
					Rect rect = MyIdolFollowIconDrag.GetVisualArea((RectTransform)(rectTransform));
					return ((Rect*)((nint)(&rect)))->Contains((vector));
				}
				}
			}
		}

		private unsafe static Rect GetVisualArea(RectTransform rootRect)
		{
			Rect result = ((RectTransform)(rootRect)).rect;
			MyIdolFollowIconDrag.CollectChildArea((RectTransform)(rootRect), (Transform)(rootRect), ref result);
			return result;
		}

		private unsafe static void CollectChildArea(RectTransform rootRect, Transform parent, ref Rect area)
		{
			RectTransform rectTransform = default;
			int num3 = default;
			Vector3 vector = default;
			Transform transform = default;
			int num2 = default;
			int num4 = default;
						goto __obf_state_512_default;
			__obf_state_512_10:
				((RectTransform)(rectTransform)).GetWorldCorners((CornerBuffer));
				num3 = 0;
				goto IL_00d4;
			__obf_state_512_16:
				vector = ((Transform)(rootRect)).InverseTransformPoint((CornerBuffer[num3]));
				if (vector.x < ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->xMin)
				{
					goto __obf_state_512_0;
				}
				goto IL_028c;
			__obf_state_512_15:
				transform = ((Transform)(parent)).GetChild((num2));
				if (((GameObject)(((UnityEngine.Component)(transform)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_512_9;
				}
				goto IL_0120;
			__obf_state_512_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_022a;
			__obf_state_512_0:
				((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->xMin = (vector.x);
				goto IL_028c;
			__obf_state_512_5:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00d4;
			__obf_state_512_default:
				num2 = 0;
				num4 = ((Transform)(parent)).childCount;
				goto IL_022a;
			__obf_state_512_8:
				if (vector.x > ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->xMax)
				{
					goto __obf_state_512_11;
				}
				goto IL_0298;
			__obf_state_512_12:
				if (vector.y > ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->yMax)
				{
					goto __obf_state_512_13;
				}
				goto IL_020c;
			__obf_state_512_11:
				((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->xMax = (vector.x);
				goto IL_0298;
			__obf_state_512_9:
				rectTransform = transform as RectTransform;
				if ((object)rectTransform != null)
				{
					goto __obf_state_512_10;
				}
				goto IL_00f8;
			__obf_state_512_3:
				MyIdolFollowIconDrag.CollectChildArea((RectTransform)(rootRect), (Transform)(transform), ref area);
				goto IL_0120;
			__obf_state_512_6:
				if (num2 >= num4)
				{
					return;
				}
				goto __obf_state_512_15;
			__obf_state_512_14:
				if (num3 < CornerBuffer.Length)
				{
					goto __obf_state_512_16;
				}
				goto IL_00f8;
			__obf_state_512_7:
				if (vector.y < ((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->yMin)
				{
					goto __obf_state_512_2;
				}
				goto IL_012c;
			__obf_state_512_13:
				((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->yMax = (vector.y);
				goto IL_020c;
			__obf_state_512_2:
				{
					((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref area)))->yMin = (vector.y);
					goto IL_012c;
				}
			IL_012c:
				goto __obf_state_512_12;
			IL_0120:
				goto __obf_state_512_1;
			IL_00f8:
				goto __obf_state_512_3;
			IL_00d4:
				goto __obf_state_512_14;
			IL_020c:
				goto __obf_state_512_5;
			IL_028c:
				goto __obf_state_512_8;
			IL_0298:
				goto __obf_state_512_7;
			IL_022a:
				goto __obf_state_512_6;


		}

		private void UpdateHoverSlot(Vector2 screenPoint, Camera cam)
		{
			int num = 7;
			MyIdolFollowItem myIdolFollowItem = default;
			object obj2 = default;
			MyIdolFollowPanel myIdolFollowPanel = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					myIdolFollowItem = (MyIdolFollowItem)obj2;
					if (myIdolFollowItem != _hoverItem)
					{
						num = 6;
						break;
					}
					return;
				default:
					myIdolFollowPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<MyIdolFollowPanel>();
					if (myIdolFollowPanel == null)
					{
						return;
					}
					num = 2;
					break;
				case 6:
					if (_hoverItem != null)
					{
						num = 5;
						break;
					}
					goto IL_0037;
				case 5:
					((MyIdolFollowItem)(_hoverItem)).StopDropHighlight();
					goto IL_0037;
				case 0:
					_hoverItem = myIdolFollowItem;
					if (_hoverItem != null)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					obj = ((MyIdolFollowPanelBase)(myIdolFollowPanel)).MyIdolFollowItemList[num2];
					goto IL_0118;
				case 1:
					((MyIdolFollowItem)(_hoverItem)).PlayDropHighlight();
					return;
				case 2:
					{
						num2 = ((MyIdolFollowIconDrag)(this)).GetTargetSlotIndex((screenPoint), (Camera)(cam));
						if (num2 >= 0)
						{
							num = 4;
							break;
						}
						obj = null;
						goto IL_0118;
					}
					IL_0037:
					num = 0;
					break;
					IL_0118:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private void ClearHoverHighlight()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_hoverItem == null)
					{
						return;
					}
					break;
				case 1:
					((MyIdolFollowItem)(_hoverItem)).StopDropHighlight();
					_hoverItem = null;
					return;
				}
				num = 1;
			}
		}

		private void DestroyDragClone()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_cloneItem.OwnerGameObject));
					_cloneItem = null;
					return;
				}
				if (_cloneItem != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
