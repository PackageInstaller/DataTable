namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_Vary_Slot : Item_ExpCard_Vary_SlotBase, IUIBasePoolable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public Action<ReflectionBagCardData> onClick;

			public ReflectionBagCardData data;

			public Action<ReflectionBagCardData, RectTransform> onPress;

			public Item_ExpCard_Vary_Slot <>4__this;

			internal void <SetData>b__0()
			{
				int num = 0;
				Action<ReflectionBagCardData> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						action(data);
						return;
					}
					Action<ReflectionBagCardData> action2 = onClick;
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
				}
			}

			internal void <SetData>b__1()
			{
				int num = 2;
				Action<ReflectionBagCardData, RectTransform> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						action(data, ((Item_ExpCard_Vary_SlotBase)(<>4__this)).u_UIItem_ExpCard_Vary.OwnerRectTransform);
						return;
					}
					Action<ReflectionBagCardData, RectTransform> action2 = onPress;
					if (action2 == null)
					{
						action = action2;
						num = 0;
					}
					else
					{
						action = action2;
						num = 1;
					}
				}
			}
		}

		public ReflectionBagCardData Data { get; private set; }

		public void OnRelease()
		{
			((Item_ExpCard_Vary_Slot)(this)).Data = (ReflectionBagCardData)(null);
			((Item_ExpCard_Vary)(((Item_ExpCard_Vary_SlotBase)(this)).u_UIItem_ExpCard_Vary)).SetAction((System.Action)(null), (System.Action)(null));
		}

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(ReflectionBagCardData data, bool selected, bool affordable, Action<ReflectionBagCardData> onClick, Action<ReflectionBagCardData, RectTransform> onPress)
		{
			int num = 9;
			<>c__DisplayClass10_0 obj2 = default;
			cfg.Board.CChess cChess = default;
			Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot8 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot4 = default;
			Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot2 = default;
			int num3 = default;
			bool flag = default;
			Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot6 = default;
			Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot7;
				int num5;
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot3;
				int num4;
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass10_0();
					obj2.onClick = onClick;
					obj2.data = data;
					obj2.onPress = onPress;
					obj2.<>4__this = this;
					((TMP_Text)(((Item_ExpCard_Vary_SlotBase)(this)).u_ComText_ExceedTextMeshProUGUI)).text = (string)(string.Empty);
					if (obj2.data != null)
					{
						num = 1;
						break;
					}
					goto IL_00c3;
				case 11:
					cChess = ItemHelper.GetChessCfgByItemID((obj2.data.ChessID));
					num = ((cChess == null) ? 8 : 5);
					break;
				case 16:
					item_ExpCard_Vary_Slot7 = item_ExpCard_Vary_Slot8;
					num5 = 0;
					goto IL_0368;
				case 12:
					((Item_ExpCard_Vary_Slot)(this)).Data = (ReflectionBagCardData)(null);
					((Item_ExpCard_Vary)(((Item_ExpCard_Vary_SlotBase)(this)).u_UIItem_ExpCard_Vary)).SetAction((System.Action)(null), (System.Action)(null));
					((Item_ExpCard_Vary_SlotBase)(this)).ApplyStateTypeStatus((Item_ExpCard_Vary_SlotBase.ETypeStatus)(3));
					((Item_ExpCard_Vary_SlotBase)(this)).ApplyStatePtStatue((Item_ExpCard_Vary_SlotBase.EPtStatue)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 10:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = obj2.data.Cost.ToString();
					goto IL_0391;
				case 14:
					item_ExpCard_Vary_Slot3 = item_ExpCard_Vary_Slot4;
					num4 = 0;
					goto IL_033f;
				case 7:
					((Item_ExpCard_Vary_SlotBase)(item_ExpCard_Vary_Slot2)).ApplyStateTypeStatus((Item_ExpCard_Vary_SlotBase.ETypeStatus)(num3));
					if (!flag)
					{
						item_ExpCard_Vary_Slot8 = this;
						num = 16;
					}
					else
					{
						item_ExpCard_Vary_Slot8 = this;
						num = 2;
					}
					break;
				case 6:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_0391;
				case 1:
					if (obj2.data.ChessID > 0)
					{
						num = 11;
						break;
					}
					goto IL_00c3;
				case 5:
					((Item_ExpCard_Vary_Slot)(this)).Data = (ReflectionBagCardData)(obj2.data);
					((Item_ExpCard_Vary)(((Item_ExpCard_Vary_SlotBase)(this)).u_UIItem_ExpCard_Vary)).SetData((ReflectionBagCardData)(obj2.data), (cfg.Board.CChess)(cChess));
					((Item_ExpCard_Vary)(((Item_ExpCard_Vary_SlotBase)(this)).u_UIItem_ExpCard_Vary)).SetAction((System.Action)(new System.Action(obj2.<SetData>b__0)), (System.Action)(new System.Action(obj2.<SetData>b__1)));
					affordable |= selected;
					flag = (affordable ? 1 : 0) == 0;
					if (!selected)
					{
						item_ExpCard_Vary_Slot6 = this;
						num = 0;
					}
					else
					{
						item_ExpCard_Vary_Slot6 = this;
						num = 15;
					}
					break;
				case 2:
					item_ExpCard_Vary_Slot7 = item_ExpCard_Vary_Slot8;
					num5 = 1;
					goto IL_0368;
				case 15:
					item_ExpCard_Vary_Slot3 = item_ExpCard_Vary_Slot6;
					num4 = 1;
					goto IL_033f;
				case 0:
				{
					Item_ExpCard_Vary_Slot item_ExpCard_Vary_Slot5 = item_ExpCard_Vary_Slot6;
					if (!affordable)
					{
						item_ExpCard_Vary_Slot4 = item_ExpCard_Vary_Slot5;
						num = 4;
					}
					else
					{
						item_ExpCard_Vary_Slot4 = item_ExpCard_Vary_Slot5;
						num = 14;
					}
					break;
				}
				case 8:
					Log.Error((string)($"[Item_ExpCard_Vary_Slot][SetData] 找不到心得卡配置 ChessID:{obj2.data.ChessID}"));
					((Item_ExpCard_Vary_Slot)(this)).Data = (ReflectionBagCardData)(null);
					((Item_ExpCard_Vary)(((Item_ExpCard_Vary_SlotBase)(this)).u_UIItem_ExpCard_Vary)).SetAction((System.Action)(null), (System.Action)(null));
					((Item_ExpCard_Vary_SlotBase)(this)).ApplyStateTypeStatus((Item_ExpCard_Vary_SlotBase.ETypeStatus)(3));
					((Item_ExpCard_Vary_SlotBase)(this)).ApplyStatePtStatue((Item_ExpCard_Vary_SlotBase.EPtStatue)(0));
					return;
				case 4:
					item_ExpCard_Vary_Slot3 = item_ExpCard_Vary_Slot4;
					num4 = 2;
					goto IL_033f;
				case 13:
				{
					((Item_ExpCard_Vary_SlotBase)(item_ExpCard_Vary_Slot)).ApplyStatePtStatue((Item_ExpCard_Vary_SlotBase.EPtStatue)(num2));
					TextMeshProUGUI textMeshProUGUI2 = ((Item_ExpCard_Vary_SlotBase)(this)).u_ComText_ExceedTextMeshProUGUI;
					if (!flag)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 6;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 10;
					}
					break;
				}
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((Item_ExpCard_Vary)(((Item_ExpCard_Vary_SlotBase)(this)).u_UIItem_ExpCard_Vary)).SetPointExceed(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_033f:
					num3 = num4;
					item_ExpCard_Vary_Slot2 = item_ExpCard_Vary_Slot3;
					num = 7;
					break;
					IL_0391:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 3;
					break;
					IL_0368:
					num2 = num5;
					item_ExpCard_Vary_Slot = item_ExpCard_Vary_Slot7;
					num = 13;
					break;
					IL_00c3:
					num = 12;
					break;
				}
			}
		}
	}
}
