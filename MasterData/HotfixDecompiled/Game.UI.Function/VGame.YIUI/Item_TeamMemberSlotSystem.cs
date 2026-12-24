namespace VGame.YIUI
{
	public static class Item_TeamMemberSlotSystem
	{
		public class Item_TeamMemberSlotAwakeSystem : AwakeSystem<Item_TeamMemberSlot>
		{
			protected override void Awake(Item_TeamMemberSlot self)
			{
				int num = 0;
				TraceRt.ViewEnter((279272761));
				((Entity)(self)).AddComponent<Item_TeamMemberSlotViewComponent>((((byte)num)) != 0);
				TraceRt.ViewExit();
			}
		}

		public class Item_TeamMemberSlotDestroySystem : DestroySystem<Item_TeamMemberSlot>
		{
			protected override void Destroy(Item_TeamMemberSlot self)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(((Item_TeamMemberSlot)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 0:
						((DragItemSlot)(self.slot)).ReleaseItem();
						GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((Item_TeamMemberSlot)(self)).GetView().OwnerGameObject), (((byte)(1))) != 0);
						UIViewContainer<Item_TeamMemberSlot, TeamMemberSlotItem>.Remove((Item_TeamMemberSlot)(self));
						return;
					}
					num = 0;
				}
			}
		}

		public static TeamMemberSlotItem GetView(this Item_TeamMemberSlot self)
		{
			return UIViewContainer<Item_TeamMemberSlot, TeamMemberSlotItem>.GetView((Item_TeamMemberSlot)(self));
		}

		public static DragItem SetData(this Item_TeamMemberSlot self, DragItemGroup group)
		{
			self.slot = ((TeamMemberSlotItemBase)(((Item_TeamMemberSlot)(self)).GetView())).u_ComTeamMemberSlotItemDragItemSlot;
			self.slot.Group = group;
			DragItem result = ((UnityEngine.Component)(((DragItemSlot)(self.slot)).CreateItem())).GetComponent<DragItem>();
			((GameObject)(((UnityEngine.Component)(((TeamMemberSlotItemBase)(((Item_TeamMemberSlot)(self)).GetView())).u_ComRT_BackUpRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			return result;
		}

		public static void CreateBackUp(this Item_TeamMemberSlot self, GameObject go)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(go), (Transform)(((TeamMemberSlotItemBase)(((Item_TeamMemberSlot)(self)).GetView())).u_ComRT_BackUpRectTransform));
			((Transform)(((TeamMemberSlotItemBase)(((Item_TeamMemberSlot)(self)).GetView())).u_ComRT_BackUpRectTransform)).localScale = (((Transform)(((Transform)(((GameObject)(go)).transform)).parent)).localScale);
			((RectTransform)(((GameObject)(gameObject)).transform as RectTransform)).pivot = (new Vector2(1671585825, 1671585825));
			((Transform)(((GameObject)(gameObject)).transform as RectTransform)).localPosition = (Vector3.zero);
		}

		public static void UpdateScale(this Item_TeamMemberSlot self, Vector3 newScale)
		{
			((Transform)(((TeamMemberSlotItemBase)(((Item_TeamMemberSlot)(self)).GetView())).u_ComRT_BackUpRectTransform)).localScale = (newScale);
		}
	}
}
