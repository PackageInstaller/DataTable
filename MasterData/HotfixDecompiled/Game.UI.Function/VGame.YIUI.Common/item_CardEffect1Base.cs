namespace VGame.YIUI.Common
{
	public abstract class item_CardEffect1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "item_CardEffect1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/item_CardEffect1.prefab";

		public Item_CardEffect u_UIItem_CardEffect { get; private set; }

		protected sealed override void UIBind()
		{
			((item_CardEffect1Base)(this)).u_UIItem_CardEffect = (Item_CardEffect)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CardEffect>((string)("Item_CardEffect")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
