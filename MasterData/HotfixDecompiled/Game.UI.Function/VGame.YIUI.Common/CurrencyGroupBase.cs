namespace VGame.YIUI.Common
{
	public abstract class CurrencyGroupBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "CurrencyGroup";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/CurrencyGroup.prefab";

		public Item_Currency u_UIItem_Currency_2 { get; private set; }

		public Item_Currency u_UIItem_Currency_1 { get; private set; }

		public List<Item_Currency> Item_CurrencyList { get; private set; }

		protected sealed override void UIBind()
		{
			((CurrencyGroupBase)(this)).u_UIItem_Currency_2 = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("Item_Currency_2")));
			((CurrencyGroupBase)(this)).u_UIItem_Currency_1 = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("Item_Currency_1")));
			((CurrencyGroupBase)(this)).Item_CurrencyList = (List<Item_Currency>)(new List<Item_Currency>(2)
			{
				((CurrencyGroupBase)(this)).u_UIItem_Currency_2,
				((CurrencyGroupBase)(this)).u_UIItem_Currency_1
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
