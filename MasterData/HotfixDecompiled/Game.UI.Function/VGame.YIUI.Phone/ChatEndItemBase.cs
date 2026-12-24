namespace VGame.YIUI.Phone
{
	public abstract class ChatEndItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatEndItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/Item/ChatEndItem.prefab";

		public Image u_ComImageLineImage { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatEndItemBase)(this)).u_ComImageLineImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageLineImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
