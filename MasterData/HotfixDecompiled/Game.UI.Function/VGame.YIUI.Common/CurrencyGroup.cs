namespace VGame.YIUI.Common
{
	public sealed class CurrencyGroup : CurrencyGroupBase
	{
		private void OnBackpackVirtualItemCountChanged(int itemCount, long oldCount, long newCount)
		{
			BackpackComponent backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
			((Item_Currency)(((CurrencyGroupBase)(this)).u_UIItem_Currency_1)).UpdateCount((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1001000002))));
			((Item_Currency)(((CurrencyGroupBase)(this)).u_UIItem_Currency_2)).UpdateCount((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1001000001))));
		}

		protected override void Initialize()
		{
			BackpackComponent backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
			((BackpackComponent)(backpackComponent)).RegisterVirtualItemCountChanged((Action<int, long, long>)(new Action<int, long, long>(OnBackpackVirtualItemCountChanged)));
			((Item_Currency)(((CurrencyGroupBase)(this)).u_UIItem_Currency_1)).SetInfo((1001000002), (((byte)(1))) != 0, (Action<int>)(null));
			((Item_Currency)(((CurrencyGroupBase)(this)).u_UIItem_Currency_1)).UpdateCount((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1001000002))));
			((Item_Currency)(((CurrencyGroupBase)(this)).u_UIItem_Currency_2)).SetInfo((1001000001), (((byte)(1))) != 0, (Action<int>)(null));
			((Item_Currency)(((CurrencyGroupBase)(this)).u_UIItem_Currency_2)).UpdateCount((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((1001000001))));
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
			((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).UnregisterVirtualItemCountChanged((Action<int, long, long>)(new Action<int, long, long>(OnBackpackVirtualItemCountChanged)));
		}
	}
}
