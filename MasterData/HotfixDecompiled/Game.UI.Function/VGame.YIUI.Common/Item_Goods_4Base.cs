namespace VGame.YIUI.Common
{
	public abstract class Item_Goods_4Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Goods_4";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Goods_4.prefab";

		public RectTransform u_ComExpCardRectTransform { get; private set; }

		public RectTransform u_ComItemRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Goods_4Base)(this)).u_ComExpCardRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComExpCardRectTransform")));
			((Item_Goods_4Base)(this)).u_ComItemRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
