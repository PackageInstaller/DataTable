namespace VGame.YIUI.Achievement
{
	public abstract class Item_GoodsNewBase : BaseComponent
	{
		public const string PkgName = "Achievement";

		public const string ResName = "Item_GoodsNew";

		public const string ResLoadPath = "VGameUI/Achievement/Prefabs/DependentRes/Item/Item_GoodsNew.prefab";

		public RectTransform u_ComBg_MaskRectTransform { get; private set; }

		public Item_CommonItem_1 u_UIItem_CommonItem_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_GoodsNewBase)(this)).u_ComBg_MaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_MaskRectTransform")));
			((Item_GoodsNewBase)(this)).u_UIItem_CommonItem_1 = (Item_CommonItem_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1>((string)("Item_CommonItem_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
