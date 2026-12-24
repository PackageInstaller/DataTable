namespace VGame.YIUI.ReflectionCardBagSelect
{
	public sealed class Item_PageItem : Item_PageItemBase
	{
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

		public void SetData(bool select)
		{
			int num = 1;
			Item_PageItem item_PageItem3 = default;
			Item_PageItem item_PageItem = default;
			int num2 = default;
			while (true)
			{
				Item_PageItem item_PageItem2;
				int num3;
				switch (num)
				{
				case 3:
					item_PageItem2 = item_PageItem3;
					num3 = 0;
					goto IL_005a;
				case 0:
					item_PageItem2 = item_PageItem3;
					num3 = 1;
					goto IL_005a;
				case 2:
					{
						((Item_PageItemBase)(item_PageItem)).ApplyStateState((Item_PageItemBase.EState)(num2));
						return;
					}
					IL_005a:
					num2 = num3;
					item_PageItem = item_PageItem2;
					num = 2;
					continue;
				}
				if (!select)
				{
					item_PageItem3 = this;
					num = 3;
				}
				else
				{
					item_PageItem3 = this;
					num = 0;
				}
			}
		}
	}
}
