namespace VGame.YIUI
{
	public static class Item_TacticSlotSystem
	{
		public class Item_TacticSlotAwakeSystem : AwakeSystem<Item_TacticSlot>
		{
			protected override void Awake(Item_TacticSlot self)
			{
				int num = 0;
				TraceRt.ViewEnter((ExprUtility.Xor((1619638039), (1642684451))));
				((Entity)(self)).AddComponent<Item_TacticSlotViewComponent>((((byte)num)) != 0);
				TraceRt.ViewExit();
			}
		}

		public class Item_TacticSlotDestroySystem : DestroySystem<Item_TacticSlot>
		{
			protected override void Destroy(Item_TacticSlot self)
			{
								goto __obf_state_93_default;
				__obf_state_93_0:
					{
						Item_TacticItem item = self.item;
						TraceRt.ViewEnter((487502576));
						((DisposeObject)(item)).Dispose();
						TraceRt.ViewExit();
						self.item = null;
						goto IL_006c;
					}
				__obf_state_93_default:
					if (self.item != null)
					{
						goto __obf_state_93_0;
					}
					goto IL_006c;
				__obf_state_93_1:
					{
						UIViewContainer<Item_TacticSlot, TacticSlotView>.Remove((Item_TacticSlot)(self));
						return;
					}
				IL_006c:
					goto __obf_state_93_1;


			}
		}

		public static void OnTacticDragStart(this Item_TacticSlot self, DragItem item)
		{
			int num = 1;
			Action<DragItem, Item_TacticItem> action = default;
			Item_TacticItem item2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(item, item2);
					return;
				}
				((UnityEventBase)(((DragItem)(item)).OnStartDrag)).RemoveAllListeners();
				item2 = self.item;
				self.item = null;
				Action<DragItem, Item_TacticItem> onTacticDragStartAcion = (((Entity)(self)).Parent as YIUI_TeamEditorComponent).OnTacticDragStartAcion;
				if (onTacticDragStartAcion == null)
				{
					action = onTacticDragStartAcion;
					num = 2;
				}
				else
				{
					action = onTacticDragStartAcion;
					num = 0;
				}
			}
		}

		public static TacticSlotView GetView(this Item_TacticSlot self)
		{
			return UIViewContainer<Item_TacticSlot, TacticSlotView>.GetView((Item_TacticSlot)(self));
		}

		public static DragItem SetData(this Item_TacticSlot self, EAgainstTag tactic, Transform ViewTrans, DragItemGroup group, RectTransform viewport, DragItem item1, DragItem item2)
		{
			int num = 0;
			DragItem dragItem = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.item == null)
					{
						num = 5;
						break;
					}
					goto IL_0193;
				case 4:
					((DragItemSlot)(self.slot)).ReinitItem();
					goto IL_019e;
				case 6:
					((CanvasGroup)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_RootCanvasGroup)).alpha = (1908845755);
					goto IL_01f1;
				case 7:
					self.slot = ((UnityEngine.Component)(ViewTrans)).GetComponent<DragItemSlot>();
					self.slot.Group = group;
					self.slot.ViewPort = viewport;
					self.slot.bCanReleaseItem = (byte)(0) != 0;
					((Transform)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_SizeRectTransform)).localScale = (Vector3.zero);
					dragItem = self.slot.curItem;
					num = ((!(UnityEngine.Object)(dragItem) == (UnityEngine.Object)(null)) ? 4 : 9);
					break;
				case 5:
				{
					int num2 = 1;
					TraceRt.ViewEnter((ExprUtility.Xor((1727573749), (1925552919))));
					Item_TacticItem item3 = ((Entity)(self)).AddChild<Item_TacticItem>((((byte)num2)) != 0);
					TraceRt.ViewExit();
					self.item = item3;
					goto IL_0193;
				}
				case 8:
					if ((UnityEngine.Object)(dragItem) != (UnityEngine.Object)(item2))
					{
						num = 1;
						break;
					}
					goto IL_003e;
				case 9:
					dragItem = ((UnityEngine.Component)(((DragItemSlot)(self.slot)).CreateItem())).GetComponent<DragItem>();
					goto IL_019e;
				case 3:
					if ((UnityEngine.Object)(dragItem) != (UnityEngine.Object)(item1))
					{
						num = 8;
						break;
					}
					goto IL_003e;
				case 1:
					((CanvasGroup)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_RootCanvasGroup)).alpha = (1671585825);
					goto IL_01f1;
				case 2:
					{
						UIViewContainer<Item_TacticItem, TacticItemView>.SetView((Item_TacticItem)(self.item), (TacticItemView)(YIUIFactory.GetOrCreateCommon<TacticItemView>((GameObject)(((UnityEngine.Component)(dragItem)).gameObject))));
						((GameObject)(((UnityEngine.Component)(dragItem)).gameObject)).SetActive((((byte)(1))) != 0);
						((Item_TacticItem)(self.item)).SetData((EAgainstTag)((int)tactic), (((byte)(0))) != 0);
						dragItem.bCanDrag = (byte)(1) != 0;
						((UnityEventBase)(((DragItem)(dragItem)).OnReleaseToPool)).RemoveAllListeners();
						((UnityEventBase)(((DragItem)(dragItem)).OnStartDrag)).RemoveAllListeners();
						((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnStartDrag)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnTacticDragStart)));
						return dragItem;
					}
					IL_019e:
					num = 3;
					break;
					IL_003e:
					num = 6;
					break;
					IL_0193:
					num = 7;
					break;
					IL_01f1:
					num = 2;
					break;
				}
			}
		}

		public unsafe static bool ShowAnime(this Item_TacticSlot self, int cnt, int idx, UnityAction callBack, RectTransform rightlimit)
		{
			int num = 2;
			UnityEngine.Vector2Int vector2Int = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((Item_TacticSlot)(self)).NeedExitAnime() ? 0 : 3);
					break;
				case 1:
					((UnityEngine.Vector2Int*)((nint)(&vector2Int)))->y = (cnt - ExprUtility.Xor((-2097817526), (-2097817525)));
					goto IL_002d;
				case 4:
				{
					UnityEngine.Vector2Int vector2Int2 = new UnityEngine.Vector2Int(ExprUtility.Divide((idx), (3)), idx % 3);
					float num2 = ExprUtility.Multiply((1555229842), (ExprUtility.Add((Math.Abs(((UnityEngine.Vector2Int*)((nint)(&vector2Int2)))->x - ((UnityEngine.Vector2Int*)((nint)(&vector2Int)))->x)), (Math.Abs(((UnityEngine.Vector2Int*)((nint)(&vector2Int2)))->y - ((UnityEngine.Vector2Int*)((nint)(&vector2Int)))->y)))));
					Vector3 vector = ((Transform)(rightlimit)).TransformPoint((Vector3.zero));
					Vector3 vector2 = ((Transform)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_RootRectTransform)).InverseTransformPoint((vector));
					RectTransform rectTransform = ((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_SizeRectTransform;
					float num3 = Math.Abs(vector2.x);
					Rect rect = ((RectTransform)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_RootRectTransform)).rect;
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(num3 + ((Rect*)((nint)(&rect)))->width / -1492999995, -649406715));
					((Transform)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_SizeRectTransform)).localScale = (Vector3.one);
					UIDOTweenEx uIDOTweenEx = ((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComTacticSlotViewUIDOTweenEx;
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("OnShow"), (UnityAction)(callBack), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("OnShow"), (943836882), (num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				case 0:
					vector2Int = new UnityEngine.Vector2Int(0, 2);
					if (cnt < 3)
					{
						num = 1;
						break;
					}
					goto IL_002d;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_002d:
					num = 4;
					break;
				}
			}
		}

		public static bool NeedExitAnime(this Item_TacticSlot self)
		{
						goto __obf_state_94_default;
			__obf_state_94_4:
				if ((UnityEngine.Object)(((Item_TacticSlot)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_94_3;
				}
				goto IL_0022;
			__obf_state_94_0:
				return (byte)(1) != 0;
			__obf_state_94_default:
				if (((Item_TacticSlot)(self)).GetView() != null)
				{
					goto __obf_state_94_4;
				}
				goto IL_0022;
			__obf_state_94_3:
				if (((DragItemSlot)(self.slot)).IsInViewPort((RectTransform)(((Item_TacticSlot)(self)).GetView().OwnerRectTransform)))
				{
					goto __obf_state_94_0;
				}
				goto IL_0022;
			__obf_state_94_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0022:
				goto __obf_state_94_1;


		}

		public unsafe static bool ExitAnime(this Item_TacticSlot self, int cnt, int idx, int minIdx, UnityAction callBack, RectTransform rightlimit)
		{
			int num = 2;
			UnityEngine.Vector2Int vector2Int2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					vector2Int2 = new UnityEngine.Vector2Int(minIdx / 3, 2);
					if (cnt < ExprUtility.Multiply((minIdx / 3), (3)) + 3)
					{
						num = 1;
						break;
					}
					goto IL_009a;
				case 1:
					((UnityEngine.Vector2Int*)((nint)(&vector2Int2)))->y = ((cnt - ExprUtility.Xor((-2097817526), (-2097817525))) % 3);
					goto IL_009a;
				default:
					num = ((!((Item_TacticSlot)(self)).NeedExitAnime()) ? 0 : 4);
					break;
				case 3:
				{
					UnityEngine.Vector2Int vector2Int = new UnityEngine.Vector2Int(ExprUtility.Divide((idx), (3)), idx % 3);
					float num2 = 1555229842 * (float)(Math.Abs(((UnityEngine.Vector2Int*)((nint)(&vector2Int)))->x - ((UnityEngine.Vector2Int*)((nint)(&vector2Int2)))->x) + Math.Abs(ExprUtility.Subtract((((UnityEngine.Vector2Int*)((nint)(&vector2Int)))->y), (((UnityEngine.Vector2Int*)((nint)(&vector2Int2)))->y))));
					Vector3 vector = ((Transform)(rightlimit)).TransformPoint((Vector3.zero));
					Vector3 vector2 = ((Transform)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_RootRectTransform)).InverseTransformPoint((vector));
					RectTransform rectTransform = ((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_SizeRectTransform;
					float num3 = Math.Abs(vector2.x);
					Rect rect = ((RectTransform)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_RootRectTransform)).rect;
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(num3 + ((Rect*)((nint)(&rect)))->width / -1492999995, -649406715));
					((Transform)(((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComRT_SizeRectTransform)).localScale = (Vector3.zero);
					UIDOTweenEx uIDOTweenEx = ((TacticSlotViewBase)(((Item_TacticSlot)(self)).GetView())).u_ComTacticSlotViewUIDOTweenEx;
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("OnExit"), (UnityAction)(callBack), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("OnExit"), (943836882), (num2));
					return (byte)(1) != 0;
				}
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_009a:
					num = 3;
					break;
				}
			}
		}
	}
}
