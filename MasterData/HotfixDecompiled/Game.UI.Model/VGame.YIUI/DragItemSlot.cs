namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class DragItemSlot : UIBehaviour
	{
		public class EDragSlotNoArgvEvent : UnityEvent
		{
		}

		public class EDragSlotEvent : UnityEvent<DragItem>
		{
		}

		public DragItemGroup Group;

		public RectTransform SlotArea;

		public RectTransform ItemSlot;

		public RectTransform ViewPort;

		public DragItem curItem;

		public bool bCanReleaseItem = (byte)(1) != 0;

		[SerializeField]
		private EDragSlotNoArgvEvent m_OnSlotFresh = new EDragSlotNoArgvEvent();

		[SerializeField]
		private EDragSlotEvent m_OnItemReleaseInRange = new EDragSlotEvent();

		[SerializeField]
		private EDragSlotNoArgvEvent m_OnItemReturnToSlot = new EDragSlotNoArgvEvent();

		[SerializeField]
		private EDragSlotEvent m_OnItemMoveInRange = new EDragSlotEvent();

		[SerializeField]
		private EDragSlotEvent m_OnItemLeaveRange = new EDragSlotEvent();

		public EDragSlotNoArgvEvent OnSlotFresh
		{
			get
			{
				return m_OnSlotFresh;
			}
			set
			{
				m_OnSlotFresh = value;
			}
		}

		public EDragSlotEvent OnItemReleaseInRange
		{
			get
			{
				return m_OnItemReleaseInRange;
			}
			set
			{
				m_OnItemReleaseInRange = value;
			}
		}

		public EDragSlotNoArgvEvent OnItemReturnToSlot
		{
			get
			{
				return m_OnItemReturnToSlot;
			}
			set
			{
				m_OnItemReturnToSlot = value;
			}
		}

		public EDragSlotEvent OnItemMoveInRange
		{
			get
			{
				return m_OnItemMoveInRange;
			}
			set
			{
				m_OnItemMoveInRange = value;
			}
		}

		public EDragSlotEvent OnItemLeaveRange
		{
			get
			{
				return m_OnItemLeaveRange;
			}
			set
			{
				m_OnItemLeaveRange = value;
			}
		}

		protected override void Awake()
		{
			((UIBehaviour)(this)).Awake();
		}

		protected override void OnDestroy()
		{
			((DragItemSlot)(this)).ReleaseItem();
		}

		public bool InSameGroup(DragItem item)
		{
			return (UnityEngine.Object)(item.Group) == (UnityEngine.Object)(Group);
		}

		public bool InSameGroup(DragItemSlot slot)
		{
			return (UnityEngine.Object)(slot.Group) == (UnityEngine.Object)(Group);
		}

		public Transform CreateItem()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(Group) != (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 1:
					return ((UnityEngine.Component)(((DragItemGroup)(Group)).CreateItem((DragItemSlot)(this)))).transform;
				case 2:
					Log.Error((string)("Slot Without Group"));
					return null;
				}
			}
		}

		public void ReinitItem()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(Group) != (UnityEngine.Object)(null) ? 0 : 2);
					break;
				case 0:
					((DragItemGroup)(Group)).ReinitItem((DragItemSlot)(this));
					return;
				case 2:
					Log.Error((string)("Slot Without Group"));
					return;
				}
			}
		}

		public void ReleaseItem()
		{
						goto __obf_state_4_default;
			__obf_state_4_2:
				if ((UnityEngine.Object)(Group) != (UnityEngine.Object)(null))
				{
					goto __obf_state_4_0;
				}
				return;
			__obf_state_4_default:
				if ((UnityEngine.Object)(curItem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_4_2;
				}
				return;
			__obf_state_4_0:
				((DragItemGroup)(Group)).ReleaseItem((DragItemSlot)(this));
				return;


		}

		public void ClearSlot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(curItem) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((DragItemSlot)(this)).ReleaseItem();
					((DragItemSlot)(this)).Fresh();
					return;
				}
				num = 0;
			}
		}

		public void SetItemInSlot(DragItem item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((DragItemSlot)(this)).SwapSlotItem((DragItemSlot)(item.curSlot));
					goto IL_006e;
				case 0:
					curItem = item;
					item.curSlot = this;
					((DragItem)(curItem)).SlotChange();
					goto IL_006e;
				default:
					num = ((UnityEngine.Object)(item.curSlot) != (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 3:
					{
						((DragItemSlot)(this)).Fresh();
						return;
					}
					IL_006e:
					num = 3;
					break;
				}
			}
		}

		public void Fresh()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEvent)(((DragItemSlot)(this)).OnSlotFresh)).Invoke();
					return;
				}
				((DragItemSlot)(this)).SetDefaultPos();
				if (((DragItemSlot)(this)).OnSlotFresh != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SwapSlotItem(DragItemSlot slot)
		{
			DragItem dragItem = default;
						goto __obf_state_5_default;
			__obf_state_5_4:
				if ((UnityEngine.Object)(curItem.curSlot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_5_7;
				}
				goto IL_0066;
			__obf_state_5_7:
				curItem.curSlot = this;
				((DragItem)(curItem)).SlotChange();
				goto IL_0066;
			__obf_state_5_1:
				dragItem.curSlot = slot;
				goto IL_0077;
			__obf_state_5_default:
				if ((UnityEngine.Object)(slot) == (UnityEngine.Object)(this))
				{
					return;
				}
				goto __obf_state_5_0;
			__obf_state_5_5:
				if ((UnityEngine.Object)(dragItem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_5_6;
				}
				goto IL_00f8;
			__obf_state_5_6:
				((DragItem)(dragItem)).SlotChange();
				goto IL_00f8;
			__obf_state_5_0:
				dragItem = curItem;
				curItem = slot.curItem;
				slot.curItem = dragItem;
				if ((UnityEngine.Object)(dragItem) != (UnityEngine.Object)(null))
				{
					goto __obf_state_5_1;
				}
				goto IL_0077;
			__obf_state_5_2:
				{
					((DragItemSlot)(this)).Fresh();
					((DragItemSlot)(slot)).Fresh();
					return;
				}
			IL_00f8:
				goto __obf_state_5_2;
			IL_0066:
				goto __obf_state_5_5;
			IL_0077:
				goto __obf_state_5_4;


		}

		public unsafe bool IsPointInViewPort(Vector2 pos, RectTransform m_CanvasRectTransform)
		{
			int num = 1;
			Vector2 vector2 = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(ViewPort) != (UnityEngine.Object)(null) ? 2 : 6);
					break;
				case 2:
				{
					Vector2 vector3 = (Vector2)(((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(ViewPort)).position)));
					Rect rect = ((RectTransform)(ViewPort)).rect;
					Vector2 vector4 = ((Rect*)((nint)(&rect)))->size;
					vector2 = (vector3) - (new Vector2(vector4.x * ((RectTransform)(ViewPort)).pivot.x, vector4.y * ((RectTransform)(ViewPort)).pivot.y));
					vector = (vector3) + (new Vector2(vector4.x * (1908845755 - ((RectTransform)(ViewPort)).pivot.x), vector4.y * (1908845755 - ((RectTransform)(ViewPort)).pivot.y)));
					if (vector2.x <= pos.x)
					{
						num = 0;
						break;
					}
					goto IL_002c;
				}
				case 3:
					if (vector.x >= pos.x)
					{
						num = 4;
						break;
					}
					goto IL_002c;
				case 0:
					if (vector2.y <= pos.y)
					{
						num = 3;
						break;
					}
					goto IL_002c;
				case 4:
					return ((!(vector.y >= pos.y)) ? 1 : 0) == 0;
				case 5:
					return (byte)(0) != 0;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_002c:
					num = 5;
					break;
				}
			}
		}

		public unsafe bool IsInViewPort(RectTransform area)
		{
			int num = 2;
			Vector2 vector4 = default;
			RectTransform rectTransform = default;
			Canvas canvas = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((DragItemSlot)(this)).IsPointInViewPort((vector4), (RectTransform)(rectTransform));
				default:
					if ((UnityEngine.Object)(ViewPort) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0055;
				case 0:
				{
					rectTransform = ((UnityEngine.Component)(canvas)).transform as RectTransform;
					Vector2 vector = (Vector2)(((Transform)(rectTransform)).InverseTransformPoint((((Transform)(area)).position)));
					Rect rect = ((RectTransform)(area)).rect;
					Vector2 vector2 = ((Rect*)((nint)(&rect)))->size;
					Vector2 vector3 = (vector) - (new Vector2(ExprUtility.Multiply((vector2.x), (((RectTransform)(area)).pivot.x)), vector2.y * ((RectTransform)(area)).pivot.y));
					vector4 = (vector) + (new Vector2(vector2.x * (1908845755 - ((RectTransform)(area)).pivot.x), vector2.y * (1908845755 - ((RectTransform)(area)).pivot.y)));
					num = (((DragItemSlot)(this)).IsPointInViewPort((vector3), (RectTransform)(rectTransform)) ? 1 : 4);
					break;
				}
				case 3:
					canvas = ((DragItemGroup)(Group)).m_Canvas;
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0055;
				case 1:
					return (byte)(1) != 0;
				case 5:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0055:
					num = 5;
					break;
				}
			}
		}

		public unsafe bool IsInRange(Vector2 pos, RectTransform m_CanvasRectTransform)
		{
			int num = 7;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(ViewPort) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_01e0;
				case 8:
					if (vector.x >= pos.x)
					{
						num = 2;
						break;
					}
					goto IL_01ab;
				case 9:
				{
					Vector2 vector3 = (Vector2)(((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(SlotArea)).position)));
					Rect rect = ((RectTransform)(SlotArea)).rect;
					Vector2 vector4 = ((Rect*)((nint)(&rect)))->size;
					vector2 = (vector3) - (new Vector2(ExprUtility.Multiply((vector4.x), (((RectTransform)(SlotArea)).pivot.x)), vector4.y * ((RectTransform)(SlotArea)).pivot.y));
					vector = (vector3) + (new Vector2(vector4.x * (1908845755 - ((RectTransform)(SlotArea)).pivot.x), vector4.y * ExprUtility.Subtract((1908845755), (((RectTransform)(SlotArea)).pivot.y))));
					if (vector2.x <= pos.x)
					{
						num = 6;
						break;
					}
					goto IL_01ab;
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					if (vector2.y <= pos.y)
					{
						num = 8;
						break;
					}
					goto IL_01ab;
				case 5:
					if (!((DragItemSlot)(this)).IsPointInViewPort((pos), (RectTransform)(m_CanvasRectTransform)))
					{
						num = 3;
						break;
					}
					goto IL_01e0;
				default:
					num = ((UnityEngine.Object)(SlotArea) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((!(vector.y >= pos.y)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01e0:
					num = 9;
					break;
					IL_01ab:
					num = 4;
					break;
				}
			}
		}

		public void FreeItem()
		{
			DragItem dragItem = curItem;
			curItem = null;
			dragItem.curSlot = null;
			((DragItemSlot)(this)).Fresh();
		}

		public void ItemMoveInRange(DragItem item)
		{
						goto __obf_state_6_default;
			__obf_state_6_1:
				if ((UnityEngine.Object)(item) != (UnityEngine.Object)(curItem))
				{
					goto __obf_state_6_0;
				}
				return;
			__obf_state_6_0:
				((UnityEvent<DragItem>)(((DragItemSlot)(this)).OnItemMoveInRange)).Invoke((DragItem)(item));
				return;
			__obf_state_6_default:
				if (((DragItemSlot)(this)).OnItemMoveInRange != null)
				{
					goto __obf_state_6_1;
				}
				return;


		}

		public void ItemLeaveRange(DragItem item)
		{
						goto __obf_state_7_default;
			__obf_state_7_2:
				if ((UnityEngine.Object)(item) != (UnityEngine.Object)(curItem))
				{
					goto __obf_state_7_0;
				}
				return;
			__obf_state_7_0:
				((UnityEvent<DragItem>)(((DragItemSlot)(this)).OnItemLeaveRange)).Invoke((DragItem)(item));
				return;
			__obf_state_7_default:
				if (((DragItemSlot)(this)).OnItemLeaveRange != null)
				{
					goto __obf_state_7_2;
				}
				return;


		}

		public void ItemReleaseInRange(DragItem item)
		{
						goto __obf_state_8_default;
			__obf_state_8_default:
				if (((DragItemSlot)(this)).OnItemReleaseInRange != null)
				{
					goto __obf_state_8_2;
				}
				return;
			__obf_state_8_1:
				((UnityEvent<DragItem>)(((DragItemSlot)(this)).OnItemReleaseInRange)).Invoke((DragItem)(item));
				return;
			__obf_state_8_2:
				if ((UnityEngine.Object)(item) != (UnityEngine.Object)(curItem))
				{
					goto __obf_state_8_1;
				}
				return;


		}

		public void SetDefaultPos()
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = ((UnityEngine.Component)(curItem)).gameObject;
					num = ((!(UnityEngine.Object)(ItemSlot) != (UnityEngine.Object)(null)) ? 0 : 3);
					break;
				case 3:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(ItemSlot), (((byte)(0))) != 0);
					goto IL_001e;
				case 0:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(0))) != 0);
					goto IL_001e;
				case 2:
					{
						((RectTransform)(((GameObject)(gameObject)).transform as RectTransform)).anchoredPosition3D = (Vector3.zero);
						((Transform)(((GameObject)(gameObject)).transform)).SetAsLastSibling();
						return;
					}
					IL_001e:
					num = 2;
					break;
				}
			}
		}

		public void ItemReturnToSlot()
		{
			((DragItemSlot)(this)).SetDefaultPos();
			((UnityEvent)(((DragItemSlot)(this)).OnItemReturnToSlot)).Invoke();
		}
	}
}
