namespace VGame.YIUI.Settings
{
	public abstract class DecoBottomItemBase : BaseComponent
	{
		public const string PkgName = "Settings";

		public const string ResName = "DecoBottomItem";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/Item/DecoBottomItem.prefab";

		public UIStateBinder u_ComDecoBottomItemUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((DecoBottomItemBase)(this)).u_ComDecoBottomItemUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDecoBottomItemUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
