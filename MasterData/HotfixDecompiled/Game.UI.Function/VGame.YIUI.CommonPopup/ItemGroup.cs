namespace VGame.YIUI.CommonPopup
{
	public sealed class ItemGroup : ItemGroupBase, IUIBasePoolable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public int itemId;

			public ItemGroup <>4__this;

			internal void <OnInit>b__0()
			{
				((ItemGroup)(<>4__this)).OnRefreshItemCouponList((itemId));
			}
		}

		private int _selectItemId;

		private Action<int> _action;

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

		public void OnInit(List<CommonItemData> itemList, Action<int> action)
		{
			switch (0)
			{
			}
			_action = action;
			_selectItemId = ExprUtility.Multiply((-1691519837), (0));
			List<CommonItemData>.Enumerator enumerator = itemList.GetEnumerator();
			try
			{
				<>c__DisplayClass7_0 obj = default;
				while (true)
				{
					IL_0100:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_004a;
							}
							num = 1;
							continue;
						default:
						{
							CommonItemData current = enumerator.Current;
							obj = new <>c__DisplayClass7_0();
							obj.<>4__this = this;
							Item_CommonItem_1_Big item_CommonItem_1_Big = ((ItemGroup)(this)).CreateItem<Item_CommonItem_1_Big>((Transform)(((ItemGroupBase)(this)).u_ComItemGroupRectTransform), (string)("VGameUI/Common/Prefabs/Item/Item_CommonItem_1_Big.prefab"));
							((Item_CommonItem_1_Big)(item_CommonItem_1_Big)).UpdateRewardData((current.ItemId), (current.Value));
							obj.itemId = current.ItemId;
							((UIEventP0)(((Item_CommonItem_1_BigBase)(item_CommonItem_1_Big)).u_EventImg_ItemBtn)).Add((UIEventDelegate)(new UIEventDelegate(obj.<OnInit>b__0)));
							if (_selectItemId == 0)
							{
								num = 0;
								continue;
							}
							break;
						}
						case 0:
							_selectItemId = obj.itemId;
							break;
						}
						goto IL_0100;
						continue;
						end_IL_004a:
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
			if (action != null)
			{
				switch (0)
				{
				}
				action(_selectItemId);
			}
		}

		private void OnRefreshItemCouponList(int itemId)
		{
			int num = 0;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(_selectItemId);
					return;
				}
				_selectItemId = itemId;
				Action<int> action2 = _action;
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

		private T CreateItem<T>(Transform parent, string assPath) where T : UIBase
		{
			T val = YIUIFactory.CreateCommon<T>(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(assPath)));
			((Transform)(val.OwnerRectTransform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
			return val;
		}

		public void OnRelease()
		{
			_action = null;
			_selectItemId = 0;
		}
	}
}
