namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class Item_Expcard_InheritDiscard : Item_Expcard_InheritDiscardBase, IReflectionInheritCardView
	{
		private CanvasGroup _canvasGroup;

		public string EntryID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Item_Expcard_InheritDiscardBase)(this)).u_UIItem_ExpCard_Record == null)
						{
							return null;
						}
						break;
					case 0:
						return ((Item_ExpCard_Record)(((Item_Expcard_InheritDiscardBase)(this)).u_UIItem_ExpCard_Record)).EntryID;
					}
					num = 0;
				}
			}
		}

		protected override void Initialize()
		{
			int num = 1;
			Item_Expcard_InheritDiscard item_Expcard_InheritDiscard = default;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				Item_Expcard_InheritDiscard item_Expcard_InheritDiscard2;
				CanvasGroup canvasGroup2;
				switch (num)
				{
				case 0:
					item_Expcard_InheritDiscard2 = item_Expcard_InheritDiscard;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).AddComponent<CanvasGroup>();
					goto IL_009d;
				default:
					((UIBase)(this)).Initialize();
					if (((Item_Expcard_InheritDiscardBase)(this)).u_UIItem_ExpCard_Record == null)
					{
						num = 4;
						break;
					}
					goto IL_0061;
				case 4:
					Log.Error((string)("[CultivationInherit][DiscardCard] 内层Item_ExpCard_Record未绑定，请检查prefab的CDE配置"));
					goto IL_0061;
				case 3:
					item_Expcard_InheritDiscard2 = this;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).GetComponent<CanvasGroup>();
					if ((object)canvasGroup2 == null)
					{
						canvasGroup = canvasGroup2;
						item_Expcard_InheritDiscard = item_Expcard_InheritDiscard2;
						num = 0;
						break;
					}
					goto IL_009d;
				case 2:
					{
						item_Expcard_InheritDiscard._canvasGroup = canvasGroup;
						return;
					}
					IL_009d:
					canvasGroup = canvasGroup2;
					item_Expcard_InheritDiscard = item_Expcard_InheritDiscard2;
					num = 2;
					break;
					IL_0061:
					num = 3;
					break;
				}
			}
		}

		public void Render(ReflectionInheritEntryData entry, ReflectionInheritCardTag tag, ReflectionInheritController controller, UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scroll)
		{
			int num = 2;
			Item_ExpCard_Record item_ExpCard_Record = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((Item_ExpCard_Record)(item_ExpCard_Record)).Render((ReflectionInheritEntryData)(entry), (ReflectionInheritCardTag)((int)tag), (ReflectionInheritController)(controller), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect)(scroll));
					return;
				}
				Item_ExpCard_Record item_ExpCard_Record2 = ((Item_Expcard_InheritDiscardBase)(this)).u_UIItem_ExpCard_Record;
				if (item_ExpCard_Record2 == null)
				{
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 0;
				}
				else
				{
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 1;
				}
			}
		}

		public void SetDragPresentation(bool dragging)
		{
			int num = 1;
			CanvasGroup canvasGroup3 = default;
			CanvasGroup canvasGroup = default;
			float num2 = default;
			while (true)
			{
				CanvasGroup canvasGroup2;
				float num3;
				switch (num)
				{
				case 3:
					canvasGroup2 = canvasGroup3;
					num3 = 1908845755;
					goto IL_0075;
				default:
					if ((UnityEngine.Object)(_canvasGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					CanvasGroup canvasGroup4 = _canvasGroup;
					if (!dragging)
					{
						canvasGroup3 = canvasGroup4;
						num = 3;
					}
					else
					{
						canvasGroup3 = canvasGroup4;
						num = 4;
					}
					break;
				}
				case 4:
					canvasGroup2 = canvasGroup3;
					num3 = 1671585825;
					goto IL_0075;
				case 0:
					{
						((CanvasGroup)(canvasGroup)).alpha = (num2);
						return;
					}
					IL_0075:
					num2 = num3;
					canvasGroup = canvasGroup2;
					num = 0;
					break;
				}
			}
		}

		public void SetInputEnabled(bool enabled)
		{
			int num = 1;
			Item_ExpCard_Record item_ExpCard_Record = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((Item_ExpCard_Record)(item_ExpCard_Record)).SetInputEnabled(((enabled ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				Item_ExpCard_Record item_ExpCard_Record2 = ((Item_Expcard_InheritDiscardBase)(this)).u_UIItem_ExpCard_Record;
				if (item_ExpCard_Record2 == null)
				{
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 2;
				}
				else
				{
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 0;
				}
			}
		}

		public void Release()
		{
			int num = 0;
			Item_ExpCard_Record item_ExpCard_Record = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					((Item_ExpCard_Record)(item_ExpCard_Record)).Release();
					goto case 1;
				case 3:
					((Item_Expcard_InheritDiscard)(this)).SetDragPresentation((((byte)(0))) != 0);
					return;
				}
				Item_ExpCard_Record item_ExpCard_Record2 = ((Item_Expcard_InheritDiscardBase)(this)).u_UIItem_ExpCard_Record;
				if (item_ExpCard_Record2 == null)
				{
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 1;
				}
				else
				{
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 2;
				}
			}
		}
	}
}
