namespace VGame.YIUI.EnergyRecover
{
	public sealed class Item_PropAwardItem : Item_PropAwardItemBase
	{
		private Action<Item_PropAwardItem> _onSelected;

		public CommonItemData ItemData { get; private set; }

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_PropAwardItemBase)(this)).u_ComImageUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnSelected)));
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_PropAwardItemBase)(this)).u_ComImageUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnSelected)));
		}

		private void OnSelected()
		{
			int num = 0;
			Action<Item_PropAwardItem> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(this);
					return;
				}
				Action<Item_PropAwardItem> onSelected = _onSelected;
				if (onSelected == null)
				{
					action = onSelected;
					num = 2;
				}
				else
				{
					action = onSelected;
					num = 1;
				}
			}
		}

		public void Update(CommonItemData itemData, Action<Item_PropAwardItem> onSelected)
		{
			((Item_PropAwardItem)(this)).ItemData = (itemData);
			_onSelected = onSelected;
			((Item_CommonItem_2_Big)(((Item_PropAwardItemBase)(this)).u_UIItem_Award)).UpdateInfoAndDesc((itemData.ItemId), (string)(itemData.Name), (string)(itemData.Icon), (itemData.Value), (string)(itemData.Desc), (((byte)(1))) != 0, (Action<int>)(itemData.Action));
		}

		public void UpdateSelected(bool isSelected)
		{
			int num = 1;
			Item_CommonItem_2_Big item_CommonItem_2_Big3 = default;
			Item_CommonItem_2_Big item_CommonItem_2_Big = default;
			int num2 = default;
			while (true)
			{
				Item_CommonItem_2_Big item_CommonItem_2_Big2;
				int num3;
				switch (num)
				{
				case 3:
					item_CommonItem_2_Big2 = item_CommonItem_2_Big3;
					num3 = -1;
					goto IL_0063;
				case 0:
					item_CommonItem_2_Big2 = item_CommonItem_2_Big3;
					num3 = ((Item_PropAwardItem)(this)).ItemData.ItemId;
					goto IL_0063;
				case 2:
					{
						((Item_CommonItem_2_Big)(item_CommonItem_2_Big)).UpdateSelect((num2));
						return;
					}
					IL_0063:
					num2 = num3;
					item_CommonItem_2_Big = item_CommonItem_2_Big2;
					num = 2;
					continue;
				}
				Item_CommonItem_2_Big item_CommonItem_2_Big4 = ((Item_PropAwardItemBase)(this)).u_UIItem_Award;
				if (!isSelected)
				{
					item_CommonItem_2_Big3 = item_CommonItem_2_Big4;
					num = 3;
				}
				else
				{
					item_CommonItem_2_Big3 = item_CommonItem_2_Big4;
					num = 0;
				}
			}
		}
	}
}
