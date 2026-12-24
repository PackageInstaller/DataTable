namespace VGame.YIUI.Common
{
	public abstract class Item_Role_Small_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Role_Small_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item_Role_Small_1.prefab";

		public UIAnimationAdapter u_ComItem_Role_Small_1UIAnimationAdapter { get; private set; }

		public Tips_dialogue u_UITips_dialogue { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Role_Small_1Base)(this)).u_ComItem_Role_Small_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Role_Small_1UIAnimationAdapter")));
			((Item_Role_Small_1Base)(this)).u_UITips_dialogue = (Tips_dialogue)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Tips_dialogue>((string)("Tips_dialogue")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
