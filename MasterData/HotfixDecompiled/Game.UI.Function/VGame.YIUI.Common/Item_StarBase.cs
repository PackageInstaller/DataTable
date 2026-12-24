namespace VGame.YIUI.Common
{
	public abstract class Item_StarBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Star";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Star.prefab";

		public UIStateBinder u_ComImg_StarUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StarBase)(this)).u_ComImg_StarUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComImg_StarUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
