namespace VGame.YIUI.EmailMain
{
	public abstract class EmailFavoriteItemBase : BaseComponent
	{
		public const string PkgName = "EmailMain";

		public const string ResName = "EmailFavoriteItem";

		public const string ResLoadPath = "VGameUI/EmailMain/Prefabs/EmailFavoriteItem.prefab";

		public UIStateBinder u_ComSelectstateswitching { get; private set; }

		public UIStateBinder u_ComIcontypeswitching { get; private set; }

		protected sealed override void UIBind()
		{
			((EmailFavoriteItemBase)(this)).u_ComSelectstateswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectstateswitching")));
			((EmailFavoriteItemBase)(this)).u_ComIcontypeswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIcontypeswitching")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
