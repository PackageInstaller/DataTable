namespace VGame.YIUI.Mall
{
	public abstract class Item_PurchaseContentBase : BaseComponent
	{
		public const string PkgName = "Mall";

		public const string ResName = "Item_PurchaseContent";

		public const string ResLoadPath = "VGameUI/Mall/Prefabs/DependentRes/Item_PurchaseContent.prefab";

		public TextMeshProUGUI u_ComTxt_CostValueTextMeshProUGUI { get; private set; }

		public Animator u_ComItem_PurchaseContentAnimator { get; private set; }

		public UIStateBinder u_ComCurrency { get; private set; }

		public Item_CommonItem_2 u_UIItem_CommonItem_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PurchaseContentBase)(this)).u_ComTxt_CostValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CostValueTextMeshProUGUI")));
			((Item_PurchaseContentBase)(this)).u_ComItem_PurchaseContentAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_PurchaseContentAnimator")));
			((Item_PurchaseContentBase)(this)).u_ComCurrency = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCurrency")));
			((Item_PurchaseContentBase)(this)).u_UIItem_CommonItem_2 = (Item_CommonItem_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_2>((string)("Item_CommonItem_2")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
